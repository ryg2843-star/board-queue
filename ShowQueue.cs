using System;
using System.Collections.Generic;

public static partial class BoardQueue
{
    public static void ShowQueue(List<string> queue)
    {
        if (queue == null || queue.Count == 0)
        {
            Console.WriteLine("Очередь пуста");
            return;
        }

        for (int i = 0; i < queue.Count; i++)
        {
            Console.WriteLine($"{i + 1}. {queue[i]}");
        }
    }
}