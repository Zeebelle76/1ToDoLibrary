using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _1ToDoLibrary
{
    internal class TaskItem
    {
        private int taskId;
        private string title;
        private string description;
        private DateTime dueDate;
        private bool isCompleted;

        public int TaskId
        {
            get => TaskId;
            set => TaskId = value;
        }
        public string Title
        {
            get => title;
            set => title = value ?? string.Empty;
        }
        public string Description
        {
            get => description;
            set => description = value ?? string.Empty;
        }
        public DateTime DueDate
        {
            get => dueDate;
            set => dueDate = value;
        }
        public bool IsCompleted
        {
            get => isCompleted;
            set => isCompleted = value;
        }
        public TaskItem() { }
        public TaskItem(int taskId, string title, string description, DateTime dueDate, bool isCompleted)
        {
            TaskId = taskId;
            Title = title;
            Description = description;
            DueDate = dueDate;
            IsCompleted = isCompleted;
        }
        public override string ToString()
        {
            return $"{TaskId}.{Title} {(isCompleted ? "[Done]" : " ")} - {DueDate:d}";
        }
    }
}
