using System;
using System.Collections.Generic;

public static partial class BoardQueue
{
    public static void ShowQueue(List<string> queue)
    {
        foreach (string student in queue)
        {
            Console.WriteLine(student);
        }
    }
}