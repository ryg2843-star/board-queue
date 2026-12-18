
using System.Collections.Generic;

public static class QueueManager
{
    public static void AddStudent(List<string> students, string name)
	{
    	 	students.Add(name);
    		Console.WriteLine($"Студент {name} добавлен в очередь.");
	}
}


