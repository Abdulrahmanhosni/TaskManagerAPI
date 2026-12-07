// API base URL - Relative path so it works everywhere automatically
const API_BASE = "/api";

const state = {
  token: localStorage.getItem("tm_token"),
  editingTaskId: null,
  pageNumber: 1,
  pageSize: 10,
  totalPages: 1,
  filterTitle: "",
  filterPriority: ""
};

const $ = (id) => document.getElementById(id);

/**
 * Universal API helper
 * Handles: Auth headers, JSON parsing, 401 Session Expired, and Error flattening
 */
async function api(path, options = {}) {
  const headers = { "Content-Type": "application/json", ...(options.headers || {}) };
  if (state.token) headers["Authorization"] = `Bearer ${state.token}`;

  let res;
  try {
    res = await fetch(`${API_BASE}${path}`, { ...options, headers });
  } catch (err) {
    throw new Error("Cannot reach API. Ensure it is running at " + API_BASE);
  }

    if (res.status === 401 && !path.startsWith("/auth")) {
    logout("Session expired");
    throw new Error("Session expired");
  }

  const body = res.status === 204 ? null : await res.json().catch(() => null);

  if (!res.ok) {
    let msg = "Request failed";
    if (body) {
      if (body.message) msg = body.message;
      else if (body.errors) {
          // Flatten ProblemDetails errors: { "Field": ["Error1", "Error2"] } -> "Error1 • Error2"
          msg = Object.values(body.errors).flat().join(" • ");
      }
    }
    throw new Error(msg);
  }
  return body;
}

// ===== Auth UI =====
function switchTab(which) {
  $("tab-login").classList.toggle("active", which === "login");
  $("tab-register").classList.toggle("active", which === "register");
  $("login-form").classList.toggle("hidden", which !== "login");
  $("register-form").classList.toggle("hidden", which !== "register");
  hideError("auth-error");
}

$("tab-login").onclick = () => switchTab("login");
$("tab-register").onclick = () => switchTab("register");

function showError(id, msg) {
  const box = $(id);
  box.textContent = msg;
  box.classList.remove("hidden");
}

function hideError(id) {
  $(id).classList.add("hidden");
}

function setBtnLoading(btnId, isLoading) {
    const btn = $(btnId);
    if (!btn) return;
    btn.disabled = isLoading;
    if (isLoading) {
        btn.dataset.original = btn.textContent;
        btn.textContent = "Processing...";
    } else {
        btn.textContent = btn.dataset.original || btn.textContent;
    }
}

// ===== Auth Logic =====
$("login-form").onsubmit = async (e) => {
  e.preventDefault();
  hideError("auth-error");
  setBtnLoading("login-submit", true);
  try {
    const body = await api("/auth/login", {
      method: "POST",
      body: JSON.stringify({
        email: $("login-email").value.trim(),
        password: $("login-password").value
      })
    });
    state.token = body.token;
    localStorage.setItem("tm_token", body.token);
    enterApp();
  } catch (err) {
    showError("auth-error", err.message);
  } finally {
    setBtnLoading("login-submit", false);
  }
};

$("register-form").onsubmit = async (e) => {
  e.preventDefault();
  hideError("auth-error");
  setBtnLoading("register-submit", true);
  try {
    await api("/auth/register", {
      method: "POST",
      body: JSON.stringify({
        name: $("reg-name").value.trim(),
        email: $("reg-email").value.trim(),
        password: $("reg-password").value
      })
    });
    alert("Registered successfully! Please login.");
    switchTab("login");
  } catch (err) {
    showError("auth-error", err.message);
  } finally {
    setBtnLoading("register-submit", false);
  }
};

function logout(msg) {
  state.token = null;
  localStorage.removeItem("tm_token");
  $("app-screen").classList.add("hidden");
  $("auth-screen").classList.remove("hidden");
  if (msg) {
      $("auth-subtitle").textContent = msg;
      $("auth-subtitle").style.color = "var(--danger)";
  } else {
      $("auth-subtitle").textContent = "Please sign in to continue";
      $("auth-subtitle").style.color = "";
  }
}
$("logout-btn").onclick = () => logout();

// ===== Task CRUD Logic =====
async function loadTasks() {
  hideError("list-error");
  const params = new URLSearchParams({
    pageNumber: state.pageNumber,
    pageSize: state.pageSize,
    title: state.filterTitle,
    priority: state.filterPriority
  });

  try {
    const res = await api(`/tasks?${params}`);
    state.totalPages = res.totalPages || 1;
    updateStats(res);
    renderTasks(res.data || []);
    renderPagination();
  } catch (err) {
    showError("list-error", err.message);
  }
}

function updateStats(res) {
  const tasks = res.data || [];
  $("stat-total").textContent = res.totalCount || 0;
  // Calculate these from the current page items
  $("stat-completed").textContent = tasks.filter(t => t.isCompleted).length;
  $("stat-pending").textContent = tasks.filter(t => !t.isCompleted).length;
  $("stat-high").textContent = tasks.filter(t => t.priority === 'High').length;
}

function renderTasks(tasks) {
  const list = $("tasks-list");
  list.innerHTML = "";

  if (!tasks.length) {
    const empty = document.createElement("div");
    empty.className = "empty-state";
    empty.textContent = "📭 No tasks found.";
    list.appendChild(empty);
    return;
  }

  tasks.forEach(task => {
    const card = document.createElement("div");
    card.className = `task-card priority-${task.priority.toLowerCase()} ${task.isCompleted ? "is-done" : ""}`;

    const content = document.createElement("div");
    content.className = "task-content";

    const titleRow = document.createElement("div");
    titleRow.className = "task-title-row";
    const title = document.createElement("span");
    title.className = "task-title";
    title.textContent = task.title;
    titleRow.appendChild(title);

    const badges = document.createElement("div");
    badges.className = "task-badges";
    const pBadge = document.createElement("span");
    pBadge.className = `badge badge-${task.priority.toLowerCase()}`;
    const icon = task.priority === 'High' ? '🔥' : task.priority === 'Medium' ? '⚡' : '🌱';
    pBadge.textContent = `${icon} ${task.priority}`;
    const sBadge = document.createElement("span");
    sBadge.className = `badge ${task.isCompleted ? 'badge-status-done' : 'badge-status-prog'}`;
    sBadge.textContent = task.isCompleted ? '✔️ Completed' : '⏳ Pending';
    badges.append(pBadge, sBadge);
    titleRow.appendChild(badges);

    const desc = document.createElement("div");
    desc.className = "task-desc";
    desc.textContent = task.description || "";

    content.append(titleRow, desc);

    const btnGroup = document.createElement("div");
    btnGroup.className = "task-buttons";

    const completeBtn = document.createElement("button");
    completeBtn.className = "btn btn-action btn-complete";
    completeBtn.textContent = task.isCompleted ? "↩️ Reopen" : "✔️ Complete";
    completeBtn.onclick = () => toggleTask(task);

    const editBtn = document.createElement("button");
    editBtn.className = "btn btn-action btn-edit";
    editBtn.textContent = "✏️ Edit";
    editBtn.onclick = () => openEditForm(task);

    const delBtn = document.createElement("button");
    delBtn.className = "btn btn-action btn-delete";
    delBtn.textContent = "🗑️ Delete";
    delBtn.onclick = () => deleteTask(task.id, task.title);

    btnGroup.append(completeBtn, editBtn, delBtn);
    card.append(content, btnGroup);
    list.appendChild(card);
  });
}

async function toggleTask(task) {
    try {
        await api(`/tasks/${task.id}`, {
            method: "PUT",
            body: JSON.stringify({ ...task, isCompleted: !task.isCompleted })
        });
        loadTasks();
    } catch (err) { alert(err.message); }
}

async function deleteTask(id, title) {
    if (!confirm(`Delete "${title}"?`)) return;
    try {
        await api(`/tasks/${id}`, { method: "DELETE" });
        loadTasks();
    } catch (err) { alert(err.message); }
}

// ===== Form Handling =====
function openAddForm() {
  state.editingTaskId = null;
  $("task-form-title").textContent = "➕ Create New Task";
  $("task-form-submit").textContent = "💾 Save Task";
  $("task-form").reset();
  $("completed-label").classList.add("hidden");
  $("task-form-card").classList.remove("hidden");
  $("task-title").focus();
}

function openEditForm(task) {
  state.editingTaskId = task.id;
  $("task-form-title").textContent = `✏️ Edit Task #${task.id}`;
  $("task-form-submit").textContent = "💾 Save Changes";
  $("task-title").value = task.title;
  $("task-description").value = task.description || "";
  $("task-priority").value = task.priority;
  $("task-completed").checked = task.isCompleted;
  $("completed-label").classList.remove("hidden");
  $("task-form-card").classList.remove("hidden");
}

$("open-add").onclick = openAddForm;
$("task-form-cancel").onclick = $("task-form-close").onclick = () => $("task-form-card").classList.add("hidden");

$("task-form").onsubmit = async (e) => {
  e.preventDefault();
  const payload = {
    title: $("task-title").value.trim(),
    description: $("task-description").value.trim(),
    priority: $("task-priority").value,
    isCompleted: state.editingTaskId ? $("task-completed").checked : false
  };

  try {
    if (state.editingTaskId) {
      await api(`/tasks/${state.editingTaskId}`, { method: "PUT", body: JSON.stringify(payload) });
    } else {
      await api("/tasks", { method: "POST", body: JSON.stringify(payload) });
    }
    $("task-form-card").classList.add("hidden");
    loadTasks();
  } catch (err) { alert(err.message); }
};

// ===== Filters & Pagination =====
let searchTimeout;
$("filter-title").oninput = () => {
    clearTimeout(searchTimeout);
    searchTimeout = setTimeout(() => {
        state.filterTitle = $("filter-title").value.trim();
        state.pageNumber = 1;
        loadTasks();
    }, 300);
};

$("filter-priority").onchange = () => {
    state.filterPriority = $("filter-priority").value;
    state.pageNumber = 1;
    loadTasks();
};

function renderPagination() {
    const pag = $("pagination");
    pag.innerHTML = "";
    if (state.totalPages <= 1) return;

    for (let i = 1; i <= state.totalPages; i++) {
        const btn = document.createElement("button");
        btn.className = `page-btn ${i === state.pageNumber ? 'active' : ''}`;
        btn.textContent = i;
        btn.onclick = () => { state.pageNumber = i; loadTasks(); };
        pag.appendChild(btn);
    }
}

function enterApp() {
  $("auth-screen").classList.add("hidden");
  $("app-screen").classList.remove("hidden");
  loadTasks();
}

// Initial state
if (state.token) enterApp();
