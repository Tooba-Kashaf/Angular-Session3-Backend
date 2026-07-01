using System;
using System.Collections.Generic;
using TaskManager.Models;

namespace TaskManager.DTOs
{
    public class TaskResponseDTO
    {
        public int Id { get; init; }
        public string Title { get; init; }
        public string Description { get; init; }
        public bool Completed { get; init; }
        public int Priority { get; init; }
        public DateTime DueDate { get; init; }
        public DateTime CreatedAt { get; init; }
    }
}