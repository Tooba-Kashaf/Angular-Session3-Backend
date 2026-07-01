using System;
using System.Collections.Generic;

namespace TaskManager.Models
{
    public enum PriorityTypes
    {
        Low,
        Medium,
        High
    }
    public class Task_type
    {
        public int Id { get; set; }
        public string Title { get; set; }

        public string Description { get; set; }
        public bool Completed { get; set; }

        public PriorityTypes  Priority { get; set; }

        public DateTime DueDate { get; set; }

        public DateTime CreatedAt { get; set; }
    }
}