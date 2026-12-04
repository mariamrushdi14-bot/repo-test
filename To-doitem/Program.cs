namespace To_doitem
{
    internal class Program
    {
        static void Main(string[] args)
        {
      
                TodoList todoList = new TodoList();

                bool running = true;

                while (running)
                {
                    Console.WriteLine("\n===== TODO LIST =====");
                    Console.WriteLine("1. Add Task");
                    Console.WriteLine("2. Show Tasks");
                    Console.WriteLine("3. Complete Task");
                    Console.WriteLine("4. Delete Task");
                    Console.WriteLine("5. Exit");

                    Console.Write("Choose an option: ");

                    try
                    {
                        int choice = int.Parse(Console.ReadLine() ?? "");

                        switch (choice)
                        {
                            case 1:
                                Console.Write("Enter task title: ");
                                string title = Console.ReadLine() ?? "";

                                Console.Write("Enter priority (1=Low, 2=Medium, 3=High): ");
                                int priority = int.Parse(Console.ReadLine() ?? "");

                                todoList.Add(title, priority);
                                break;

                            case 2:
                                todoList.Show();
                                break;

                            case 3:
                                Console.Write("Enter task number: ");
                                int completeNumber = int.Parse(Console.ReadLine() ?? "");

                                todoList.Complete(completeNumber);
                                break;

                            case 4:
                                Console.Write("Enter task number: ");
                                int deleteNumber = int.Parse(Console.ReadLine() ?? "");

                                todoList.Delete(deleteNumber);
                                break;

                            case 5:
                                running = false;
                                Console.WriteLine("Goodbye!");
                                break;

                            default:
                                Console.WriteLine("Invalid choice. Please choose from 1 to 5.");
                                break;
                        }
                    }
                    catch (FormatException)
                    {
                        Console.WriteLine("Invalid input! Please enter a valid number.");
                    }
                    catch (OverflowException)
                    {
                        Console.WriteLine("The number is too large.");
                    }
                }
            }
        }
    }
    

