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
		if(!File.Exists(Completedfilepath)) {
			FileStream Completedfile = File.Create(Completedfilepath);
			Completedfile.Close();
		}
	}
	static void addTasks(TODOApp todoapp) {
		Console.WriteLine("What task you want to add?");
		todoapp.task = Console.ReadLine();
		//Checks if task is empty
		if (string.IsNullOrWhiteSpace(todoapp.task)) {
			Console.WriteLine("Task cannot be empty. Please try again.");
			return;
		}
		//writes the tasks into the ToDo.txt
		try {
			using (StreamWriter write = File.AppendText(todoapp.ToDofilepath)) {
				write.WriteLine(todoapp.task);
			}
			Console.WriteLine("New task added.");
		} catch (Exception ex) {
			Console.WriteLine("An error occurred while writing to the file: " + ex.Message);
		}
	}
	static void removeTasks() {}
	static void editTasks() {}
	static void markCompleted() {}
	void showTasks() {
		//checks if file Exists
		if(File.Exists(ToDofilepath)) {
			string[] lines = File.ReadAllLines(ToDofilepath);
			//it prints the lines within file with an index
			for(int i=0; i<lines.Length; i++) {
				Console.WriteLine($"{i+1}. {lines[i]}");
			}
		} else {
			Console.WriteLine("No tasks added yet.");
		}
	}
	static void Main(string[] args) {
		TODOApp tasks = new TODOApp();
		int choice = 0;
		while(choice != 6) {
			Console.WriteLine("TO-DO App Menu");
			Console.WriteLine("1 Add Tasks");
			Console.WriteLine("2 Remove Tasks");
			Console.WriteLine("3 Edit Tasks");
			Console.WriteLine("4 Mark task as complete");
			Console.WriteLine("5 Check Tasks");
			Console.WriteLine("6 Exit");
			Console.WriteLine("Which option do you pick: ");
			choice = Convert.ToInt32(Console.ReadLine());
			switch(choice) {
			case 1: {
				addTasks(tasks);
				break;
			}
			case 2: {
				break;
			}
			case 3: {
				break;
			}
			case 4: {
				break;
			}
			case 5: {
				tasks.showTasks();
				break;
			}
			case 6: {
				return;
			}
			}
		}
	}
}
}