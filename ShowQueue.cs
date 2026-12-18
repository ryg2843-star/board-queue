using System;
using System.Collections.Generic;

public static partial class BoardQueue
{
    // Выводит текущую очередь студентов.
    public static void ShowQueue(List<string> queue)
    {
        // Проверяем наличие студентов в очереди.
        if (queue == null || queue.Count == 0)
        {
            Console.WriteLine("Очередь пуста");
            return;
        }

        // Выводим студентов с порядковыми номерами.
        for (int i = 0; i < queue.Count; i++)
        {
            Console.WriteLine($"{i + 1}. {queue[i]}");
        }
    }
}