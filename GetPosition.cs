using System.Collections.Generic;

public static partial class BoardQueue
{
    public static int GetPosition(List<string> queue, string name)
    {
        int index = queue.IndexOf(name);

        return index == -1 ? -1 : index + 1;
    }
}