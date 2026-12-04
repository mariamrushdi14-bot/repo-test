using System;
using System.Collections.Generic;
using System.Text;

namespace To_doitem
{
    internal class TodoItem
    {
        public string Title {  get; set; }=string.Empty;
        public bool IsDone { get; set; }
        public int Priority {  get; set; }
        public  TodoItem(string title, int priority = 1)
        {
            Title = title;
            Priority = priority;
        }
        public void IsCompleted()
        {
            IsDone = true;
        }
    }
}
