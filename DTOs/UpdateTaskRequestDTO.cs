using System;
using System.Collections.Generic;
using TaskManager.Models;
using System.ComponentModel.DataAnnotations;


namespace TaskManager.DTOs
{
    public class UpdateTaskRequestDTO
    {
        public string? Title { get; set; }
        public string? Description { get; set; }

        [EnumDataType(typeof(PriorityTypes))]
        public PriorityTypes Priority { get; set; }
    }
}