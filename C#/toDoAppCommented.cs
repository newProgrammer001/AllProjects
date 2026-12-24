using System;
using System.IO;
using System.Collections.Generic;

namespace TODO {
  class TODOApp {
    string task;  // Variable to store the current task
    string ToDofilepath = "ToDo.txt";  // File path for pending tasks
    string Completedfilepath = "Completedtasks.txt";  // File path for completed tasks

    public TODOApp() {
      // Create ToDo.txt file if it does not exist
      if (!File.Exists(ToDofilepath)) {
        FileStream ToDofile = File.Create(ToDofilepath);
        ToDofile.Close();
      }
      // Create Completedtasks.txt file if it does not exist
      if (!File.Exists(Completedfilepath)) {
        FileStream Completedfile = File.Create(Completedfilepath);
        Completedfile.Close();
      }
    }

    // Method to add a new task
    static void AddTasks(TODOApp todoapp) {
      Console.WriteLine("What task do you want to add?");
      todoapp.task = Console.ReadLine();
      // Checks if the task is empty
      if (string.IsNullOrWhiteSpace(todoapp.task)) {
        Console.WriteLine("Task cannot be empty. Please try again.");
        return;
      }
      // Writes the new task to the ToDo.txt file
      try {
        using (StreamWriter write = File.AppendText(todoapp.ToDofilepath)) {
          write.WriteLine(todoapp.task);
        }
        Console.WriteLine("New task added.");
      } catch (Exception ex) {
        Console.WriteLine("An error occurred while writing to the file: " + ex.Message);
      }
    }

    // Method to remove a task
    static void RemoveTasks(TODOApp todoapp) {
      bool continueRemoval = true;
      // Read all tasks from the ToDo file into an array
      string[] lines = File.ReadAllLines("ToDo.txt");
      // Convert array to list for easier manipulation
      List<string> taskList = new List<string>(lines);
      while (continueRemoval) {
        // Print tasks with an index
        for (int i = 0; i < taskList.Count; i++) {
          Console.WriteLine($"{i + 1}. {taskList[i]}");
        }
        // Ask the user to select a task to remove
        Console.WriteLine("Select task to remove: ");
        int index = Convert.ToInt32(Console.ReadLine());
        // Remove the task if the index is valid
        if (index >= 1 && index <= taskList.Count) {
          taskList.RemoveAt(index - 1);
          Console.WriteLine("Task removed.");
        } else {
          Console.WriteLine("Invalid index");
        }
        if (index == 0) {
          continueRemoval = false;
        }
      }
      // Write the updated task list back to the file
      File.WriteAllLines("ToDo.txt", taskList.ToArray());
    }

    // Method to edit an existing task
    static void EditTasks(TODOApp todoapp) {
      bool continueEdit = true;
      // Read all tasks from the ToDo file into an array
      string[] lines = File.ReadAllLines(todoapp.ToDofilepath);
      // Convert array to list for easier manipulation
      List<string> editList = new List<string>(lines);
      while (continueEdit) {
        // Print tasks with an index
        for (int i = 0; i < editList.Count; i++) {
          Console.WriteLine($"{i + 1}. {editList[i]}");
        }
        // Ask the user to select a task to edit
        Console.WriteLine("Select task to edit: ");
        int editIndex = Convert.ToInt32(Console.ReadLine());
        // Update the task if the index is valid
        if (editIndex >= 1 && editIndex <= editList.Count) {
          Console.WriteLine("Write the new task: ");
          string newtask1 = Console.ReadLine();
          editList[editIndex - 1] = newtask1;
        } else {
          Console.WriteLine("Invalid index");
        }
        if (editIndex == 0) {
          continueEdit = false;
        }
      }
      // Write the updated task list back to the file
      File.WriteAllLines(todoapp.ToDofilepath, editList.ToArray());
    }

    // Method to mark a task as completed
    static void MarkCompleted(TODOApp todoapp) {
      // Read all tasks from the ToDo file into an array
      string[] lines = File.ReadAllLines(todoapp.ToDofilepath);
      List<string> taskList = new List<string>(lines);
      // Print tasks with an index
      for (int i = 0; i < taskList.Count; i++) {
        Console.WriteLine($"{i + 1}. {taskList[i]}");
      }
      // Ask the user to select a task to mark as completed
      Console.WriteLine("Select task to mark as completed: ");
      int doneTask = Convert.ToInt32(Console.ReadLine());
      // Move the selected task to the Completed file
      if (doneTask >= 1 && doneTask <= taskList.Count) {
        string completedtask = taskList[doneTask - 1];
        File.AppendAllText(todoapp.Completedfilepath, completedtask + Environment.NewLine);
        taskList.RemoveAt(doneTask - 1);
        File.WriteAllLines(todoapp.ToDofilepath, taskList.ToArray());
      } else {
        Console.WriteLine("Invalid index");
      }
    }

    // Method to show tasks from a specified file
    void ShowTasks(string filepath) {
      // Check if the file exists
      if (File.Exists(filepath)) {
        string[] lines = File.ReadAllLines(filepath);
        // Print lines with an index
        for (int i = 0; i < lines.Length; i++) {
          Console.WriteLine($"{i + 1}. {lines[i]}");
        }
      } else {
        Console.WriteLine("No tasks added yet.");
      }
    }

    // Method to show completed tasks
    void showCompletedTasks(string completedfilepath) {
      // Check if the file exists
      if (File.Exists(Completedfilepath)) {
        string[] lines = File.ReadAllLines(completedfilepath);
        // Print lines with an index
        for (int i = 0; i < lines.Length; i++) {
          Console.WriteLine($"{i + 1}. {lines[i]}");
        }
      } else {
        Console.WriteLine("No completed tasks found.");
      }
    }

    // Method to edit completed tasks
    static void editCompletedTaks(TODOApp todoapp) {
      bool continueEditCompleted = true;
      // Read all completed tasks from the Completed file into an array
      string[] lines = File.ReadAllLines(todoapp.Completedfilepath);
      List<string> editCompletedList = new List<string>(lines);
      while (continueEditCompleted) {
        // Print completed tasks with an index
        for (int i = 0; i < editCompletedList.Count; i++) {
          Console.WriteLine($"{i + 1}. {editCompletedList[i]}");
        }
        // Ask the user to select a task to edit
        Console.WriteLine("Select task to edit (enter 0 to exit): ");
        int editCompletedIndex = Convert.ToInt32(Console.ReadLine());
        // Update the task if the index is valid
        if (editCompletedIndex >= 1 && editCompletedIndex <= editCompletedList.Count) {
          Console.WriteLine("Write the new task: ");
          string newTask = Console.ReadLine();
          editCompletedList[editCompletedIndex - 1] = newTask;
        } else if (editCompletedIndex == 0) {
          continueEditCompleted = false;
        } else {
          Console.WriteLine("Invalid index");
        }
      }
      // Write the updated list of completed tasks back to the file
      File.WriteAllLines(todoapp.Completedfilepath, editCompletedList.ToArray());
    }

    // Method to mark a completed task as pending
    static void markAsPending(TODOApp todoapp) {
      // Read all completed tasks from the Completed file into an array
      string[] lines = File.ReadAllLines(todoapp.Completedfilepath);
      List<string> completedTaskList = new List<string>(lines);
      // Display completed tasks to the user
      for (int i = 0; i < completedTaskList.Count; i++) {
        Console.WriteLine($"{i + 1}. {completedTaskList[i]}");
      }
      // Ask the user to select a task to mark as pending
      Console.WriteLine("Select task to mark as pending: ");
      int pendingTaskIndex = Convert.ToInt32(Console.ReadLine());
      // Move the selected task back to the ToDo file
      if (pendingTaskIndex >= 1 && pendingTaskIndex <= completedTaskList.Count) {
        string pendingTask = completedTaskList[pendingTaskIndex - 1];
        File.AppendAllText(todoapp.ToDofilepath, pendingTask + Environment.NewLine);
        completedTaskList.RemoveAt(pendingTaskIndex - 1);
        File.WriteAllLines(todoapp.Completedfilepath, completedTaskList.ToArray());
      } else {
        Console.WriteLine("Invalid index");
      }
    }

    // Method to manage pending tasks with a menu
    static void ManagePendingTasks(TODOApp todoapp) {
      int choice;
      do {
        Console.WriteLine("Manage Pending Tasks Menu");
        Console.WriteLine("1 View Pending Tasks");
        Console.WriteLine("2 Add New Pending Task");
        Console.WriteLine("3 Edit Pending Task");
        Console.WriteLine("4 Remove Pending Task");
        Console.WriteLine("5 Mark Task as Completed");
        Console.WriteLine("6 Return to Main Menu");
        Console.Write("Enter your choice: ");
        choice = Convert.ToInt32(Console.ReadLine());

        switch (choice) {
          case 1:
            todoapp.ShowTasks(todoapp.ToDofilepath);
            break;
          case 2:
            AddTasks(todoapp);
            break;
          case 3:
            EditTasks(todoapp);
            break;
          case 4:
            RemoveTasks(todoapp);
            break;
          case 5:
            MarkCompleted(todoapp);
            break;
          case 6:
            Console.WriteLine("Returning to main menu...");
            break;
          default:
            Console.WriteLine("Invalid choice, please try again.");
            break;
        }
      } while (choice != 6);
    }

    // Method to manage completed tasks with a menu
    static void ManageCompletedTasks(TODOApp todoapp) {
      int choice;
      do {
        Console.WriteLine("Manage Completed Tasks Menu");
        Console.WriteLine("1 View Completed Tasks");
        Console.WriteLine("2 Edit Completed Task");
        Console.WriteLine("3 Mark Completed Task as Pending");
        Console.WriteLine("4 Return to Main Menu");
        Console.Write("Enter your choice: ");
        choice = Convert.ToInt32(Console.ReadLine());

        switch (choice) {
          case 1:
            todoapp.showCompletedTasks(todoapp.Completedfilepath);
            break;
          case 2:
            editCompletedTaks(todoapp);
            break;
          case 3:
            markAsPending(todoapp);
            break;
          case 4:
            Console.WriteLine("Returning to main menu...");
            break;
          default:
            Console.WriteLine("Invalid choice, please try again.");
            break;
        }
      } while (choice != 4);
    }

    // Main method to start the application
    static void Main(string[] args) {
      TODOApp todoapp = new TODOApp();
      int choice;
      do {
        Console.WriteLine("Main Menu");
        Console.WriteLine("1 Manage Pending Tasks");
        Console.WriteLine("2 Manage Completed Tasks");
        Console.WriteLine("3 Exit");
        Console.Write("Enter your choice: ");
        choice = Convert.ToInt32(Console.ReadLine());

        switch (choice) {
          case 1:
            ManagePendingTasks(todoapp);
            break;
          case 2:
            ManageCompletedTasks(todoapp);
            break;
          case 3:
            Console.WriteLine("Exiting application...");
            break;
          default:
            Console.WriteLine("Invalid choice, please try again.");
            break;
        }
      } while (choice != 3);
    }
  }
}
