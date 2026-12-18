using System.Collections.Generic;

public static partial class BoardQueue
{
    public static int GetPosition(List<string> queue, string name)
    {
        if (queue == null || queue.Count == 0 ||
            string.IsNullOrWhiteSpace(name))
        {
            return -1;
        }

        int index = queue.IndexOf(name);

        return index == -1 ? -1 : index + 1;
    }
}