using System;
using System.Collections.Generic;

namespace TaskManager.Exceptions
{
    public class TaskNotFound : Exception{
        public TaskNotFound(int id) : 
        base($"Task with ID {id} not found."){}
    }

    public class NoTasksFound : Exception{
        public NoTasksFound() : 
        base("No tasks found."){}
    }

    



}   