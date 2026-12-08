# TaskManager Project Documentation & Status Report

**Date:** 2026-11-26  
**Project Directory:** `C:\Users\Abdulrahman\TaskManagerDemo`  
**API Directory:** `C:\Users\Abdulrahman\TaskManagerAPI\TaskManagerAPI`  

---

## 1. Executive Summary & Current Status
The TaskManager project consists of a backend ASP.NET Core Web API and a lightweight Vanilla JavaScript Frontend Demo.

### **Current Progress & Where We Stopped:**
- **Backend (API):** Completed and verified. Running locally on `https://localhost:7248`. Includes JWT Authentication, Task CRUD operations, Pagination, Filtering, and Custom Middleware for Exception Handling.
- **Frontend (Demo):** Completely updated and synced with the API logic. Hardcoded/Demo data has been removed. UI matches the dark dashboard layout requested.
- **Integration Status:** Ready for final integration and testing between frontend and backend.

---

## 2. Backend Overview (ASP.NET Core 10 Web API)

### **Key Components:**
1. **AuthController (`Controllers/AuthController.cs`):**
   - `POST /api/auth/register`: Accepts `{ name, email, password }`. Returns `201 Created` or `400/409` on error.
   - `POST /api/auth/login`: Accepts `{ email, password }`. Returns `{ token }` on success.
2. **TasksController (`Controllers/TasksController.cs`):**
   - Requires `Authorization: Bearer <token>`.
   - `GET /api/tasks?title=&priority=&pageNumber=1&pageSize=10`: Returns paginated task result (`PagedResult<TaskResponseDto>`).
   - `GET /api/tasks/{id}`: Fetch single task details.
   - `POST /api/tasks`: Create task `{ title, description, priority }`.
   - `PUT /api/tasks/{id}`: Update task `{ title, description, priority, isCompleted }`.
   - `DELETE /api/tasks/{id}`: Delete task (returns `204 No Content`).
3. **Data Models & DTOs:**
   - **Validation Rules:** Title required (max 100 chars), Description (max 500 chars), Priority (`Low`, `Medium`, `High`), Password (8–72 chars).
   - **Pagination Result:** `{ data: [...], totalCount, pageNumber, pageSize, totalPages }`.

---

## 3. Frontend Overview (Vanilla JS + CSS3 + HTML5)

Located at `C:\Users\Abdulrahman\TaskManagerDemo`.

### **`index.html`**
```html
<!DOCTYPE html>
<html lang="en" dir="ltr">
<head>
<meta charset="UTF-8">
<meta name="viewport" content="width=device-width, initial-scale=1.0">
<title>Task Manager Pro</title>
<link rel="stylesheet" href="styles.css">
</head>
<body>

<!-- ===== Auth Screen ===== -->
<div id="auth-screen" class="screen">
  <div class="auth-card">
    <div class="brand-header">
      <div class="logo-icon">📋</div>
      <h1>Task Manager</h1>
      <p class="subtitle" id="auth-subtitle">Please sign in to continue</p>
    </div>

    <div class="tabs">
      <button class="tab active" id="tab-login">Login</button>
      <button class="tab" id="tab-register">Register</button>
    </div>

    <form id="login-form" class="auth-form">
      <label>Email
        <input type="email" id="login-email" placeholder="you@example.com" required>
      </label>
      <label>Password
        <input type="password" id="login-password" placeholder="••••••••" required>
      </label>
      <button type="submit" id="login-submit" class="btn btn-primary btn-block">Login</button>
    </form>

    <form id="register-form" class="auth-form hidden">
      <label>Name
        <input type="text" id="reg-name" placeholder="Your name" maxlength="30" required>
      </label>
      <label>Email
        <input type="email" id="reg-email" placeholder="you@example.com" maxlength="256" required>
      </label>
      <label>Password
        <input type="password" id="reg-password" placeholder="8-72 characters" minlength="8" maxlength="72" required>
      </label>
      <button type="submit" id="register-submit" class="btn btn-primary btn-block">Create Account</button>
    </form>

    <div id="auth-error" class="error-box hidden"></div>
  </div>
</div>

<!-- ===== App Screen ===== -->
<div id="app-screen" class="screen hidden">
  <header class="topbar">
    <div class="brand">
      <span class="logo">📋</span>
      <h2>Task Manager</h2>
    </div>
    <div class="user-area">
      <button id="logout-btn" class="btn btn-logout">🚪 Logout</button>
    </div>
  </header>

  <main class="container">
    <!-- Stats Banner -->
    <section class="stats-grid">
      <div class="stat-card">
        <div class="stat-icon icon-blue">📊</div>
        <div class="stat-info">
          <span class="stat-value" id="stat-total">0</span>
          <span class="stat-label">Total Tasks</span>
        </div>
      </div>
      <div class="stat-card">
        <div class="stat-icon icon-green">✅</div>
        <div class="stat-info">
          <span class="stat-value" id="stat-completed">0</span>
          <span class="stat-label">Completed</span>
        </div>
      </div>
      <div class="stat-card">
        <div class="stat-icon icon-yellow">⏳</div>
        <div class="stat-info">
          <span class="stat-value" id="stat-pending">0</span>
          <span class="stat-label">Pending</span>
        </div>
      </div>
      <div class="stat-card">
        <div class="stat-icon icon-red">🔥</div>
        <div class="stat-info">
          <span class="stat-value" id="stat-high">0</span>
          <span class="stat-label">High Priority</span>
        </div>
      </div>
    </section>

    <!-- Toolbar & Filter -->
    <section class="toolbar-card">
      <div class="toolbar-wrapper">
        <div class="search-box">
          <span class="search-icon">🔍</span>
          <input type="text" id="filter-title" placeholder="Search tasks by title...">
        </div>
        <div class="filter-box">
          <select id="filter-priority">
            <option value="">🎯 All Priorities</option>
            <option value="High">🔥 High Priority</option>
            <option value="Medium">⚡ Medium Priority</option>
            <option value="Low">🌱 Low Priority</option>
          </select>
        </div>
        <button id="open-add" class="btn btn-add">➕ Add New Task</button>
      </div>
    </section>

    <!-- Task Create/Edit Modal / Card -->
    <section id="task-form-card" class="form-card hidden">
      <div class="form-header">
        <h3 id="task-form-title">➕ Create New Task</h3>
        <button type="button" id="task-form-close" class="btn-icon-close">✖</button>
      </div>
      <form id="task-form">
        <div class="input-group">
          <label>Task Title *</label>
          <input type="text" id="task-title" placeholder="e.g., Update database schema" maxlength="100" required>
        </div>
        <div class="input-group">
          <label>Description</label>
          <textarea id="task-description" placeholder="Add optional details or notes..." maxlength="500" rows="3"></textarea>
        </div>
        <div class="form-row">
          <div class="input-group">
            <label>Priority Level *</label>
            <select id="task-priority" required>
              <option value="Low">🌱 Low Priority</option>
              <option value="Medium" selected>⚡ Medium Priority</option>
              <option value="High">🔥 High Priority</option>
            </select>
          </div>
          <div id="completed-label" class="input-group checkbox-group hidden">
            <label class="checkbox-container">
              <input type="checkbox" id="task-completed">
              <span class="checkmark"></span>
              Mark Task as Completed
            </label>
          </div>
        </div>
        <div class="form-actions">
          <button type="submit" class="btn btn-save" id="task-form-submit">💾 Save Task</button>
          <button type="button" class="btn btn-cancel" id="task-form-cancel">🚫 Cancel</button>
        </div>
      </form>
    </section>

    <div id="list-error" class="error-box hidden"></div>

    <!-- Tasks List -->
    <section id="tasks-list" class="tasks-container"></section>

    <!-- Pagination -->
    <section class="pagination-bar" id="pagination"></section>
  </main>
</div>

<script src="app.js"></script>
</body>
</html>
```

---

### **`app.js`**
```javascript
// API base URL - Fixed for current project environment
const API_BASE = "https://localhost:7248/api";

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

  if (res.status === 401) {
    logout("Session expired");
    throw new Error("Session expired");
  }

  const body = res.status === 204 ? null : await res.json().catch(() => null);

  if (!res.ok) {
    let msg = "Request failed";
    if (body) {
      if (body.message) msg = body.message;
      else if (body.errors) {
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
```

---

## 4. How to Run the Frontend
To view and run the frontend on port 5500:
```bash
python -m http.server 5500 --directory "C:\Users\Abdulrahman\TaskManagerDemo"
```
Or use VS Code's **Live Server** extension on `index.html`.
