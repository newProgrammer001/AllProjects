using System;
using System.IO;
using System.Collections.Generic;

namespace TODO {
  class TODOApp {
    string task;
    string ToDofilepath = "ToDo.txt";
    string Completedfilepath = "Completedtasks.txt";

    public TODOApp() {
      if (!File.Exists(ToDofilepath)) {
        FileStream ToDofile = File.Create(ToDofilepath);
        ToDofile.Close();
      }
      if (!File.Exists(Completedfilepath)) {
        FileStream Completedfile = File.Create(Completedfilepath);
        Completedfile.Close();
      }
    }
    //Methods for pending tasks
    static void AddTasks(TODOApp todoapp) {
      Console.WriteLine("What task do you want to add?");
      todoapp.task = Console.ReadLine();
      // Checks if task is empty
      if (string.IsNullOrWhiteSpace(todoapp.task)) {
        Console.WriteLine("Task cannot be empty. Please try again.");
        return;
      }
      // Writes the task into the ToDo.txt
      try {
        using(StreamWriter write = File.AppendText(todoapp.ToDofilepath)) {
          write.WriteLine(todoapp.task);
        }
        Console.WriteLine("New task added.");
      } catch (Exception ex) {
        Console.WriteLine("An error occurred while writing to the file: " + ex.Message);
      }
    }

    static void RemoveTasks(TODOApp todoapp) {
      bool continueRemoval = true;
      // Step 1: Read the lines from the ToDo file into an array
      string[] lines = File.ReadAllLines("ToDo.txt");
      // Step 2: Turn the array into a list
      List < string > taskList = new List < string > (lines);
      while (continueRemoval) {
        // Step 3: Loop to print tasks with an index
        for (int i = 0; i < taskList.Count; i++) {
          Console.WriteLine($"{i + 1}. {taskList[i]}");
        }
        // Step 4: Ask the user to select a task to remove
        Console.WriteLine("Select task to remove: ");
        int index = Convert.ToInt32(Console.ReadLine());
        // Step 5: Remove the task if the index is valid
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
      // Step 6: Write the updated list back to the file
      File.WriteAllLines("ToDo.txt", taskList.ToArray());
    }
    static void EditTasks(TODOApp todoapp) {
      bool continueEdit = true;
      string[] lines = File.ReadAllLines(todoapp.ToDofilepath);
      List < string > editList = new List < string > (lines);
      while (continueEdit) {
        for (int i = 0; i < editList.Count; i++) {
          Console.WriteLine($"{i+1}. {editList[i]}");
        }
        Console.WriteLine("Select task to edit: ");
        int editIndex = Convert.ToInt32(Console.ReadLine());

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
      File.WriteAllLines(todoapp.ToDofilepath, editList.ToArray());
    }

    static void MarkCompleted(TODOApp todoapp) {
      string[] lines = File.ReadAllLines(todoapp.ToDofilepath);
      List < string > taskList = new List < string > (lines);

      for (int i = 0; i < taskList.Count; i++) {
        Console.WriteLine($"{i+1}. {taskList[i]}");
      }
      Console.WriteLine("Select task to mark as completed: ");
      int doneTask = Convert.ToInt32(Console.ReadLine());

      if (doneTask >= 1 && doneTask <= taskList.Count) {
        string completedtask = taskList[doneTask - 1];
        File.AppendAllText(todoapp.Completedfilepath, completedtask);

        taskList.RemoveAt(doneTask - 1);
        File.WriteAllLines(todoapp.ToDofilepath, taskList.ToArray());
      } else {
        Console.WriteLine("Invalid index");
      }
    }

    void ShowTasks(string filepath) {
      // Checks if file exists
      if (File.Exists(filepath)) {
        string[] lines = File.ReadAllLines(filepath);
        // Prints the lines within file with an index
        for (int i = 0; i < lines.Length; i++) {
          Console.WriteLine($"{i + 1}. {lines[i]}");
        }
      } else {
        Console.WriteLine("No tasks added yet.");
      }
    }
    //methods for completed tasks
    void showCompletedTasks(string completedfilepath) {
      // Checks if file exists
      if (File.Exists(Completedfilepath)) {
        string[] lines = File.ReadAllLines(completedfilepath);
        // Prints the lines within file with an index
        for (int i = 0; i < lines.Length; i++) {
          Console.WriteLine($"{i + 1}. {lines[i]}");
        }
      } else {
        Console.WriteLine("No completed tasks found.");
      }
    }
    static void editCompletedTaks(TODOApp todoapp) {
      bool continueEditCompleted = true;
      string[] lines = File.ReadAllLines(todoapp.Completedfilepath);
      List < string > editCompletedList = new List < string > (lines);

      while (continueEditCompleted) {
        for (int i = 0; i < editCompletedList.Count; i++) {
          Console.WriteLine($"{i + 1}. {editCompletedList[i]}");
        }

        Console.WriteLine("Select task to edit (enter 0 to exit): ");
        int editCompletedIndex = Convert.ToInt32(Console.ReadLine());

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

      File.WriteAllLines(todoapp.Completedfilepath, editCompletedList.ToArray());
    }
    static void markAsPending(TODOApp todoapp) {
      {
        // Read the existing tasks from the Completed file
        string[] lines = File.ReadAllLines(todoapp.Completedfilepath);
        List < string > completedTaskList = new List < string > (lines);

        // Display completed tasks to the user
        for (int i = 0; i < completedTaskList.Count; i++) {
          Console.WriteLine($"{i + 1}. {completedTaskList[i]}");
        }
        Console.WriteLine("Select task to mark as pending: ");
        int pendingTaskIndex = Convert.ToInt32(Console.ReadLine());

        // Validate the user input
        if (pendingTaskIndex >= 1 && pendingTaskIndex <= completedTaskList.Count) {
          // Get the selected task
          string pendingTask = completedTaskList[pendingTaskIndex - 1];

          // Append the task to the ToDo file
          File.AppendAllText(todoapp.ToDofilepath, pendingTask + Environment.NewLine);

          // Remove the task from the completed list
          completedTaskList.RemoveAt(pendingTaskIndex - 1);

          // Write the updated list back to the Completed file
          File.WriteAllLines(todoapp.Completedfilepath, completedTaskList.ToArray());
        } else {
          Console.WriteLine("Invalid index");
        }
      }

    }
    static void ManagePendingTasks(TODOApp todoapp) {
      int choice;
      do {
        Console.WriteLine("Manage Pending Tasks Menu");
        Console.WriteLine("1 View Pending Tasks");
        Console.WriteLine("2 Add New Pending Task");
        Console.WriteLine("3 Edit Pending Task");
        Console.WriteLine("4 Remove Pending Task");
        Console.WriteLine("5 Mark Pending Task as Completed");
        Console.WriteLine("6 Back to Main Menu");
        Console.WriteLine("Which option do you pick: ");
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
          return;
        }
      } while (choice != 5);
    }

    static void ManageCompletedTasks(TODOApp todoapp) {
      int choice;
      do {
        Console.WriteLine("Manage Completed Tasks Menu");
        Console.WriteLine("1 View Completed Tasks");
        Console.WriteLine("2 Edit Completed Task");
        Console.WriteLine("3 Mark Completed Task as Pending");
        Console.WriteLine("4 Back to Main Menu");
        Console.WriteLine("Which option do you pick: ");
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
          return;
        }
      } while (choice != 4);
    }

    static void Main(string[] args) {
      TODOApp tasks = new TODOApp();
      int choice = 0;
      while (choice != 6) {
        Console.WriteLine("TO-DO App Menu");
        Console.WriteLine("1 Manage Pending Tasks");
        Console.WriteLine("2 Manage Completed Tasks");
        Console.WriteLine("3 Exit");
        Console.WriteLine("Which option do you pick: ");
        choice = Convert.ToInt32(Console.ReadLine());
        switch (choice) {
        case 1:
          ManagePendingTasks(tasks);
          break;
        case 2:
          ManageCompletedTasks(tasks);
          break;
        case 3:
          return;
        }
      }
    }
  }
}