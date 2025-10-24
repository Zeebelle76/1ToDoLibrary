using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ToDoApp
{
    public partial class Form1 : Form
    {
        private TaskManager myTaskManager;
        private int selectedTaskId = -1;
        public Form1()
        {
            InitializeComponent();
            myTaskManager = new TaskManager();
            SetupListBox();
            LoadAllTasks();
        }
        private void SetupListBox()
        {
            listBox1.DisplayMember = "Title";
        }


        private void button1_Click(object sender, EventArgs e)
        {
            
        }

        private void button2_Click(object sender, EventArgs e)
        {
            
        }

        private void button3_Click(object sender, EventArgs e)
        {
            
        }

        private void button4_Click(object sender, EventArgs e)
        {
            
        }

        // WHEN TASK IS SELECTED IN LIST
        private void listBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (listBox1.SelectedItem != null)
            {
                TaskItem selectedTask = (TaskItem)listBox1.SelectedItem;
                selectedTaskId = selectedTask.TaskId;

                // Fill input fields
                textBox1.Text = selectedTask.Title;
                textBox2.Text = selectedTask.Description;
                dateTimePicker1.Value = selectedTask.DueDate;
            }
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadAllTasks();
        }
        private void LoadAllTasks()
        {
            string filter = comboBox1.Text;
            var tasks = myTaskManager.GetAllTasks();

            if (filter == "Completed Tasks")
            {
                tasks = myTaskManager.GetTasksByStatus(true);
            }
            else if (filter == "Pending Tasks")
            {
                tasks = myTaskManager.GetTasksByStatus(false);
            }

            listBox1.DataSource = null; // Clear first
            listBox1.DataSource = tasks;
            listBox1.DisplayMember = "Title";
        }

        private void ClearInputs()
        {
            textBox1.Text = "";
            textBox2.Text = "";
            dateTimePicker1.Value = DateTime.Now;
            selectedTaskId = -1;
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            comboBox1.SelectedIndex = 0;
        }


        private void textBox2_TextChanged(object sender, EventArgs e) { }
        private void dateTimePicker1_ValueChanged(object sender, EventArgs e) { }
        private void label1_Click(object sender, EventArgs e) { }
        private void textBox1_TextChanged(object sender, EventArgs e) { }

        private void Form1_Load_1(object sender, EventArgs e)
        {

        }

        private void button1_Click_1(object sender, EventArgs e)
        {
            if (textBox1.Text.Trim() == "")
            {
                MessageBox.Show("Please enter a task Title ...");
                return;
            }

            TaskItem newTask = new TaskItem();
            newTask.Title = textBox1.Text;
            newTask.Description = textBox2.Text;
            newTask.DueDate = dateTimePicker1.Value;

            myTaskManager.AddTask(newTask);
            ClearInputs();
            LoadAllTasks();
            MessageBox.Show("Task added successfully!");
        }

        private void button2_Click_1(object sender, EventArgs e)
        {
            if (selectedTaskId == -1)
            {
                MessageBox.Show("Please select a task to update first!");
                return;
            }

            TaskItem updatedTask = new TaskItem();
            updatedTask.Title = textBox1.Text;
            updatedTask.Description = textBox2.Text;
            updatedTask.DueDate = dateTimePicker1.Value;

            bool success = myTaskManager.UpdateTask(selectedTaskId, updatedTask);

            if (success)
            {
                ClearInputs();
                LoadAllTasks();
                MessageBox.Show("Task updated successfully!");
            }
            else
            {
                MessageBox.Show("Error updating task!");
            }
        }

        private void button3_Click_1(object sender, EventArgs e)
        {
            if (selectedTaskId == -1)
            {
                MessageBox.Show("Please select a task to delete first!");
                return;
            }

            bool success = myTaskManager.DeleteTask(selectedTaskId);

            if (success)
            {
                ClearInputs();
                LoadAllTasks();
                MessageBox.Show("Task deleted successfully!");
            }
            else
            {
                MessageBox.Show("Error deleting task!");
            }
        }

        private void button4_Click_1(object sender, EventArgs e)
        {
            if (selectedTaskId == -1)
            {
                MessageBox.Show("Please select a task to mark as completed!");
                return;
            }

            bool success = myTaskManager.MarkAsCompleted(selectedTaskId);

            if (success)
            {
                LoadAllTasks();
                MessageBox.Show("Task marked as completed!");
            }
            else
            {
                MessageBox.Show("Error marking task as completed!");
            }
        }
    }

    public class TaskItem
    {
        public int TaskId { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public DateTime DueDate { get; set; }
        public bool IsCompleted { get; set; }

        public TaskItem()
        {
            IsCompleted = false;
        }
    }

    public class TaskManager
    {
        private List<TaskItem> tasks = new List<TaskItem>();
        private int nextId = 1;

        public void AddTask(TaskItem task)
        {
            task.TaskId = nextId;
            nextId++;
            tasks.Add(task);
        }

        public bool UpdateTask(int id, TaskItem updatedTask)
        {
            foreach (TaskItem task in tasks)
            {
                if (task.TaskId == id)
                {
                    task.Title = updatedTask.Title;
                    task.Description = updatedTask.Description;
                    task.DueDate = updatedTask.DueDate;
                    return true;
                }
            }
            return false;
        }

        public bool DeleteTask(int id)
        {
            for (int i = 0; i < tasks.Count; i++)
            {
                if (tasks[i].TaskId == id)
                {
                    tasks.RemoveAt(i);
                    return true;
                }
            }
            return false;
        }

        public List<TaskItem> GetAllTasks()
        {
            return tasks;
        }

        public bool MarkAsCompleted(int id)
        {
            foreach (TaskItem task in tasks)
            {
                if (task.TaskId == id)
                {
                    task.IsCompleted = true;
                    return true;
                }
            }
            return false;
        }
        public List<TaskItem> GetTasksByStatus(bool completed)
        {
            List<TaskItem> filteredTasks = new List<TaskItem>();

            foreach (TaskItem task in tasks)
            {
                if (task.IsCompleted == completed)
                {
                    filteredTasks.Add(task);
                }
            }
            return filteredTasks;
        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
