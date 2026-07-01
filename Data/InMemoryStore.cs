using System;
using System.Collections.Generic;
using TaskManager.Models;

namespace TaskManager.Data
{
    public static class InMemoryStore{

        public static List<Task_type> Task_type=new List<Task_type>
        {
            new Task_type{
                Id=1,
                Title="Perform Reading",
                Description="",
                Completed=true,
                Priority=PriorityTypes.High,
                DueDate=DateTime.Now.AddDays(1),
                CreatedAt=DateTime.Now,
            },
            new Task_type{
                Id=2,
                Title="Perform Writing",
                Description="",
                Completed=false,
                Priority=PriorityTypes.Medium,
                DueDate=DateTime.Now.AddDays(2),
                CreatedAt=DateTime.Now,
            },
            new Task_type{
                Id=3,
                Title="Perform Coding",
                Description="",
                Completed=false,
                Priority=PriorityTypes.Low,
                DueDate=DateTime.Now.AddDays(3),
                CreatedAt=DateTime.Now,
            },
            new Task_type{
                Id=4,
                Title="Perform Testing",
                Description="",
                Completed=false,
                Priority=PriorityTypes.High,
                DueDate=DateTime.Now.AddDays(4),
                CreatedAt=DateTime.Now,
            }
        };
    }
}