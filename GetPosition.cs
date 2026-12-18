using System.Collections.Generic;

public static partial class BoardQueue
{
    public static int GetPosition(List<string> queue, string name)
    {
        for (int i = 0; i < queue.Count; i++)
        {
            if (queue[i] == name)
            {
                return i + 1;
            }
        }

        return -1;
    }
}