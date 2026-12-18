using System.Collections.Generic;

public static partial class BoardQueue
{
    // Определяет позицию студента в очереди.
    public static int GetPosition(List<string> queue, string name)
    {
        // Проверяем корректность входных данных.
        if (queue == null || queue.Count == 0 ||
            string.IsNullOrWhiteSpace(name))
        {
            return -1;
        }

        // Находим индекс студента в списке.
        int index = queue.IndexOf(name);

        // Возвращаем позицию или -1, если студент не найден.
        return index == -1 ? -1 : index + 1;
    }
}