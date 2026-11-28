using AutoMapper;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using TaskManagerAPI.Data;
using TaskManagerAPI.DTOs;
using TaskManagerAPI.Exceptions;
using TaskManagerAPI.Mappings;
using TaskManagerAPI.Models;
using TaskManagerAPI.Services;

public class TaskServiceTests
{
    private readonly TaskService _service;
    private readonly AppDbContext _context;

    public TaskServiceTests()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        _context = new AppDbContext(options);

        var mapperConfig = new MapperConfiguration(
            cfg => cfg.AddProfile<MappingProfile>(),
            NullLoggerFactory.Instance);

        _service = new TaskService(_context, mapperConfig.CreateMapper());
    }

    [Fact]
    public async Task GetById_Existing_ReturnsTask()
    {
        _context.Tasks.Add(new TaskItem
        {
            Id = 1,
            Title = "Test Task",
            Description = "Test Description",
            Priority = "High",
            UserId = 1
        });
        await _context.SaveChangesAsync();

        var result = await _service.GetTaskByIdAsync(1, 1);

        Assert.NotNull(result);
        Assert.Equal(1, result.Id);
        Assert.Equal("Test Task", result.Title);
    }

    [Fact]
    public async Task GetById_Missing_ThrowsNotFound()
    {
        await Assert.ThrowsAsync<NotFoundException>(() => _service.GetTaskByIdAsync(99, 1));
    }

    [Fact]
    public async Task GetById_OtherUsersTask_ThrowsNotFound()
    {
        _context.Tasks.Add(new TaskItem
        {
            Id = 1,
            Title = "Test Task",
            Description = "Test Description",
            Priority = "High",
            UserId = 1
        });
        await _context.SaveChangesAsync();

        await Assert.ThrowsAsync<NotFoundException>(
            () => _service.GetTaskByIdAsync(1, 99));
    }

    [Fact]
    public async Task GetAll_ReturnsOnlyMyTasks()
    {
        _context.Tasks.AddRange(
            new TaskItem { Title = "Mine 1", Description = "d", Priority = "High", UserId = 1 },
            new TaskItem { Title = "Mine 2", Description = "d", Priority = "Low", UserId = 1 },
            new TaskItem { Title = "Not mine", Description = "d", Priority = "High", UserId = 2 });
        await _context.SaveChangesAsync();

        var result = await _service.GetAllTasksAsync(null, null, 1, 10, 1);

        Assert.Equal(2, result.TotalCount);
        Assert.Equal(new[] { "Mine 1", "Mine 2" }, result.Data.Select(t => t.Title));
    }

    [Fact]
    public async Task GetAll_SecondPage_ReturnsT3AndT4()
    {
        for (int i = 1; i <= 5; i++)
            _context.Tasks.Add(new TaskItem { Title = $"T{i}", Description = "desc", Priority = "High", UserId = 1 });
        await _context.SaveChangesAsync();

        var result = await _service.GetAllTasksAsync(null, null, 2, 2, 1);

        Assert.Equal(new[] { "T3", "T4" }, result.Data.Select(t => t.Title));
        Assert.Equal(5, result.TotalCount);
        Assert.Equal(3, result.TotalPages);
    }

    [Fact]
    public async Task Create_SetsUserIdFromCaller()
    {
        var dto = new CreateTaskDto { Title = "Buy milk", Description = "2 liters", Priority = "High" };

        await _service.CreateTaskAsync(dto, 7);

        var saved = await _context.Tasks.SingleAsync();
        Assert.Equal(7, saved.UserId);
        Assert.Equal("Buy milk", saved.Title);
    }

    [Fact]
    public async Task Update_OtherUsersTask_ThrowsNotFoundAndKeepsTitle()
    {
        _context.Tasks.Add(new TaskItem { Id = 1, Title = "Original", Description = "desc", Priority = "High", UserId = 1 });
        await _context.SaveChangesAsync();
        var dto = new UpdateTaskDto { Title = "Hacked", Description = "desc", Priority = "Low" };

        await Assert.ThrowsAsync<NotFoundException>(() => _service.UpdateTaskAsync(1, dto, 2));

        var saved = await _context.Tasks.SingleAsync();
        Assert.Equal("Original", saved.Title);
    }

    [Fact]
    public async Task Delete_OtherUsersTask_ThrowsNotFoundAndKeepsTask()
    {
        _context.Tasks.Add(new TaskItem { Id = 1, Title = "Buy milk", Description = "desc", Priority = "High", UserId = 1 });
        await _context.SaveChangesAsync();

        await Assert.ThrowsAsync<NotFoundException>(() => _service.DeleteTaskAsync(1, 2));

        Assert.Equal(1, await _context.Tasks.CountAsync());
    }

}