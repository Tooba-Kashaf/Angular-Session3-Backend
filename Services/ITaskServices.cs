using System;
using System.Collections.Generic;
using TaskManager.DTOs;
namespace TaskManager.Services
{
    public interface ITaskServices
    {
        Task<List<TaskResponseDTO>> GetAllTasksAsync();
        Task<TaskResponseDTO> GetTaskByIdAsync(int id);
        Task<TaskResponseDTO> CreateTaskAsync(CreateTaskRequestDTO dto);
        Task UpdateTaskAsync(int id, UpdateTaskRequestDTO updatedTask);

        Task ToggleTaskAsync(int id);
        Task DeleteTaskAsync(int id);
    }
}