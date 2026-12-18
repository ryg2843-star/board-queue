using System.Collections.Generic;

public static partial class BoardQueue
{
    // Вызывает первого студента из очереди для ответа у доски.
    public static string CallNext(List<string> queue)
    {
        // Проверяем, есть ли студенты в очереди.
        if (queue == null || queue.Count == 0)
        {
            return string.Empty;
        }

        // Получаем первого студента.
        string student = queue[0];

        // Удаляем вызванного студента из очереди.
        queue.RemoveAt(0);

        return student;
    }
}