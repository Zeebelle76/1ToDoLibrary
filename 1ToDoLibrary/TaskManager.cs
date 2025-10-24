using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _1ToDoLibrary
{
    internal class TaskManager
    {
        private readonly List<TaskItem> tasks=new List<TaskItem>();
        private int nextId =1;

        public void AddTask(TaskItem task)
        {
            if(task==null) throw new ArgumentNullException(nameof(task));
            tasks.Add(task);
        }
        public bool UpdateTask(int id,TaskItem updated)
        {
            var existing = tasks.FirstOrDefault(t => t.TaskId == id);
            if (existing == null)
                return false;
            existing.Title = updated.Title;
            existing.Description = updated.Description;
            existing.DueDate = updated.DueDate;
            existing.IsCompleted = updated.IsCompleted;
            return true;
        }
        public bool DeleteTask(int id) 
        {
            var existing = tasks.FirstOrDefault(t => t.TaskId == id);
            if (existing == null)
                return false;
            return tasks.Remove(existing);
        }
        public List<TaskItem> GetAllTask(int id)
        {
            return tasks.ToList();
        }
        public bool MarkAsCompleted(int id)
        {
            var existing = tasks.FirstOrDefault(t => t.TaskId == id);
            if(existing==null)
                return false;
            existing.IsCompleted = true;
            return true;
        }
    }
}
