namespace TaskApi.Repositories.Interfaces
{
    public interface ITaskRepository
    {
        Task<IEnumerable<TaskApi.Models.Task>> GetAllTasksAsync();
        Task<TaskApi.Models.Task> AddTaskAsync(Models.Task task);
    }
}
