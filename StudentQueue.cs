
using System.Collections.Generic;

public static class QueueManager
{
    /// <summary>
    /// Добавляет студента в электронную очередь.
    /// </summary>
    /// <param name="students">Список студентов.</param>
    /// <param name="name">Имя добавляемого студента.</param>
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

    /// <summary>
    /// Удаляет студента из электронной очереди.
    /// </summary>
    /// <param name="students">Список студентов.</param>
    /// <param name="name">Имя удаляемого студента.</param>
    public static void RemoveStudent(List<string> students, string name)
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

        students.Remove(name);
        Console.WriteLine($"Студент {name} удален из очереди.");
    }
}
