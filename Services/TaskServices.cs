using System;
using System.Collections.Generic;
using TaskManager.Models;
using TaskManager.Data;
using TaskManager.DTOs;
using TaskManager.Mappers;
using TaskManager.Exceptions;

namespace TaskManager.Services

{
    public class TaskServices: ITaskServices
    {
        public Task<List<TaskResponseDTO>> GetAllTasksAsync()
        {
            var tasks = InMemoryStore.Task_type ?? new List<Task_type>();
            if (tasks.Count == 0)
            {
                throw new NoTasksFound();
            }
            var res = tasks.Select(TaskMapper.ToDTO).ToList();
            return Task.FromResult(res);
        }

        public Task<TaskResponseDTO> GetTaskByIdAsync(int id)
        {
            var Tasks=InMemoryStore.Task_type.Find(Task_type => Task_type.Id == id);
            if (Tasks == null)
            {
                throw new TaskNotFound(id);
            }
            return Task.FromResult(TaskMapper.ToDTO(Tasks));
        }

        public Task<TaskResponseDTO> CreateTaskAsync(CreateTaskRequestDTO dto)
        {
            var task = TaskMapper.ToEntityCreate(dto);
            var maxId = InMemoryStore.Task_type.Any() ? InMemoryStore.Task_type.Max(t => t.Id) : 0;
            task.Id = maxId + 1;
            InMemoryStore.Task_type.Add(task);

            return Task.FromResult(TaskMapper.ToDTO(task));
        }
        

        public Task UpdateTaskAsync(int id, UpdateTaskRequestDTO updatedTask)
        {
            var existingTask = InMemoryStore.Task_type.Find(t => t.Id == id);
            if (existingTask == null)
            {
                throw new TaskNotFound(id);
            }

            if (updatedTask.Title != null && updatedTask.Title != "")
            {
                existingTask.Title = updatedTask.Title;
            }
            if (updatedTask.Description != null && updatedTask.Description != "")
            {
                existingTask.Description = updatedTask.Description;
            }
            existingTask.Priority = updatedTask.Priority;
            return Task.CompletedTask;
        }

        public Task ToggleTaskAsync(int id)
        {
            var task = InMemoryStore.Task_type.Find(t => t.Id == id);
            if (task == null)
            {
                throw new TaskNotFound(id);
            }
            task.Completed = !task.Completed;
            return Task.CompletedTask;
        }

        public Task DeleteTaskAsync(int id)
        {
            var taskToDelete = InMemoryStore.Task_type.Find(t => t.Id == id);
            if (taskToDelete == null)
            {
                throw new TaskNotFound(id);
            }
            InMemoryStore.Task_type.Remove(taskToDelete);
            return Task.CompletedTask;
        }
    }
}