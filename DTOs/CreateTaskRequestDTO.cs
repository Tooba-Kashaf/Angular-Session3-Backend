using System;
using System.Collections.Generic;
using TaskManager.Models;
using System.ComponentModel.DataAnnotations;

namespace TaskManager.DTOs
{
    public class CreateTaskRequestDTO
    {   
        [Required]
        public string Title { get; set; }
        public string? Description { get; set; }
        public bool Completed { get; set; } =false;//default value is false
        
        [EnumDataType(typeof(PriorityTypes))]
        public PriorityTypes Priority { get; set; }= PriorityTypes.Medium; //default value is Medium
        public DateTime DueDate { get; set; } = DateTime.Now.AddDays(7); //default value is 7 days from now
       }
}