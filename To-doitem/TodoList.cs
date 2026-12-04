using System;
using System.Collections.Generic;
using System.Text;

namespace To_doitem
{
    internal class TodoList
    {
        private List<TodoItem> items = new List<TodoItem>();
        //Add new Task
        public void Add(string title,int Priority)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(title))
                {
                    throw new ArgumentException("Task title cannot be empty.");
                }
                if(int.TryParse(title,out _))
                {
                    throw new ArgumentException("Task title cannot be number.");

                }
                if (Priority<1 || Priority > 3)
                {
                    throw new ArgumentException("Priority must be  between 1 and 3 .");
                }
                items.Add(new TodoItem(title, Priority));
                Console.WriteLine("Task added successfully");
            }
            catch(ArgumentException  e)
            {
                Console.WriteLine("Error:" + e.Message);
            }
        }
        //Show all tasks
        public void Show()
        {
            if (items.Count == 0)
            {
                Console.WriteLine("No Tasks Found");
                return;
            }

            int index = 1;

            foreach (var item in items)
            {
                string status = item.IsDone ? "X" : " ";

                Console.WriteLine($"{index}. [{status}] {item.Title} - Priority: {item.Priority}");

                index++;
            }
        }
        // Complete a task
        public void Complete(int index)
        {
            try
            {
                if (index < 1 || index > items.Count)
                {
                    throw new ArgumentException("Invalid task number.");
                }

                items[index - 1].IsCompleted();

                Console.WriteLine("Task completed successfully!");
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine("Error: " + ex.Message);
            }
        }

        // Delete a task
        public void Delete(int index)
        {
            try
            {
                if (index < 1 || index > items.Count)
                {
                    throw new ArgumentException("Invalid task number.");
                }

                items.RemoveAt(index - 1);

                Console.WriteLine("Task deleted successfully!");
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine("Error: " + ex.Message);
            }
        }
    }
}
