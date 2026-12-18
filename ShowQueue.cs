using System;
using System.Collections.Generic;

public static partial class BoardQueue
{
    public static void ShowQueue(List<string> queue)
    {
        for (int i = 0; i < queue.Count; i++)
        {
            Console.WriteLine($"{i + 1}. {queue[i]}");
        }
    }
}