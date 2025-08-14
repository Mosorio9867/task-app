using TaskApi.Repositories.Interfaces;

namespace TaskApi.Services
{
    public class TaskService
    {
        private readonly ITaskRepository _productRepository;

        public TaskService(ITaskRepository productRepository)
        {
            _productRepository = productRepository;
        }

        public async Task<IEnumerable<Models.Task>> GetAllTasksAsync()
        {
            return await _productRepository.GetAllTasksAsync();
        }

        public async Task<Models.Task> AddTaskAsync(Models.Task task)
        {
            return await _productRepository.AddTaskAsync(task);
        }
    }
}
