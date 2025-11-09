using System;
using System.Collections.Generic;
using System.IO;

namespace ToDoListConsoleApp
{
    class Program
    {
        // List to store tasks
        static List<string> tasks = new List<string>();

        // File path to save tasks safely in Documents folder
        static string filePath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments), "tasks.txt");

        static void Main(string[] args)
        {
            LoadTasks(); // Load tasks from file at start

            bool running = true;
            while (running)
            {
                Console.Clear();
                ShowMenu();

                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.Write("Choose an option: ");
                Console.ResetColor();

                string choice = Console.ReadLine();
                Console.Clear();

                switch (choice)
                {
                    case "1":
                        ShowTasks();
                        break;
                    case "2":
                        AddTask();
                        break;
                    case "3":
                        DeleteTask();
                        break;
                    case "4":
                        SaveTasks();
                        Console.ForegroundColor = ConsoleColor.Green;
                        Console.WriteLine("Tasks saved successfully!");
                        Console.ResetColor();
                        break;
                    case "5":
                        running = false;
                        SaveTasks();
                        Console.ForegroundColor = ConsoleColor.Cyan;
                        Console.WriteLine("Exiting and saving tasks...");
                        Console.ResetColor();
                        break;
                    default:
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine("Invalid option! Please try again.");
                        Console.ResetColor();
                        break;
                }

                Console.ForegroundColor = ConsoleColor.DarkGray;
                Console.WriteLine("\nPress any key to continue...");
                Console.ResetColor();
                Console.ReadKey();
            }
        }

        // Display the main menu
        static void ShowMenu()
        {
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("====================================");
            Console.WriteLine("==          TO-DO LIST            ==");
            Console.WriteLine("====================================");
            Console.ResetColor();

            Console.WriteLine("1. Show all tasks");
            Console.WriteLine("2. Add a new task");
            Console.WriteLine("3. Delete a task");
            Console.WriteLine("4. Save tasks");
            Console.WriteLine("5. Exit");
            Console.WriteLine("------------------------------------\n");
        }

        // Show all current tasks
        static void ShowTasks()
        {
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("=== Current Tasks ===");
            Console.ResetColor();

            if (tasks.Count == 0)
            {
                Console.ForegroundColor = ConsoleColor.DarkYellow;
                Console.WriteLine("No tasks available.");
                Console.ResetColor();
            }
            else
            {
                for (int i = 0; i < tasks.Count; i++)
                {
                    Console.ForegroundColor = ConsoleColor.Green;
                    Console.Write($"{i + 1}. ");
                    Console.ResetColor();
                    Console.WriteLine(tasks[i]);
                }
            }
        }

        // Add a new task
        static void AddTask()
        {
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.Write("Enter the task description: ");
            Console.ResetColor();

            string task = Console.ReadLine().Trim();

            if (!string.IsNullOrEmpty(task))
            {
                tasks.Add(task);
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine("Task added successfully!");
                Console.ResetColor();
            }
            else
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("Cannot add an empty task!");
                Console.ResetColor();
            }
        }

        // Delete a task by its number
        static void DeleteTask()
        {
            ShowTasks();

            if (tasks.Count == 0) return;

            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.Write("\nEnter the task number to delete: ");
            Console.ResetColor();

            if (int.TryParse(Console.ReadLine(), out int index))
            {
                if (index > 0 && index <= tasks.Count)
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine($"Deleted: {tasks[index - 1]}");
                    Console.ResetColor();
                    tasks.RemoveAt(index - 1);
                }
                else
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("Invalid task number!");
                    Console.ResetColor();
                }
            }
            else
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("Please enter a valid number!");
                Console.ResetColor();
            }
        }

        // Save tasks to file
        static void SaveTasks()
        {
            try
            {
                File.WriteAllLines(filePath, tasks);
            }
            catch (Exception ex)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine($"Error saving tasks: {ex.Message}");
                Console.ResetColor();
            }
        }

        // Load tasks from file at startup
        static void LoadTasks()
        {
            if (File.Exists(filePath))
            {
                tasks = new List<string>(File.ReadAllLines(filePath));
            }
        }
    }
}
