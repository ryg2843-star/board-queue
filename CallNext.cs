using System.Collections.Generic;

public static partial class BoardQueue
{
    public static string CallNext(List<string> queue)
    {
        string student = queue[0];
        queue.RemoveAt(0);
        return student;
    }
}