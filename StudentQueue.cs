using System.Collections.Generic;

public static class QueueManager
{
    public static void AddStudent(List<string> students, string name)
    {
        if (students == null)
        {
            Console.WriteLine("Ошибка: список очереди не создан.");
            return;
        }

        if (string.IsNullOrWhiteSpace(name))
        {
            Console.WriteLine("Ошибка: имя студента не указано.");
            return;
        }

        students.Add(name);
        Console.WriteLine($"Студент {name} добавлен в очередь.");
    }
}

