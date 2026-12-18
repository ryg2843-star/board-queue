using System.Collections.Generic;

public static partial class BoardQueue
{
    public static string CallNext(List<string> queue)
    {
        if (queue == null || queue.Count == 0)
        {
            return string.Empty;
        }

        string student = queue[0];
        queue.RemoveAt(0);
        return student;
    }
}