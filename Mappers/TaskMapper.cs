using System;
using System.Collections.Generic;
using TaskManager.Models;
using TaskManager.DTOs;

namespace TaskManager.Mappers
{
    public static class TaskMapper
    {
        public static TaskResponseDTO ToDTO(Task_type task)
        {
            return new TaskResponseDTO
            {
                Id = task.Id,
                Title = task.Title,
                Description = task.Description,
                Completed = task.Completed,
                Priority = (int)task.Priority,
                DueDate = task.DueDate,
                CreatedAt = task.CreatedAt
            };
        }

        public static Task_type ToEntityUpdate(UpdateTaskRequestDTO dto)
        {
            return new Task_type
            {
                Title = dto.Title,
                Description = dto.Description,
                Priority = dto.Priority
            };
        }

        public static Task_type ToEntityCreate(CreateTaskRequestDTO dto)
        {
            return new Task_type
            {
                Title = dto.Title,
                Description = dto.Description,
                Completed = dto.Completed,
                Priority = dto.Priority,
                DueDate = dto.DueDate,
                CreatedAt = DateTime.Now
            };
        }
    }
}