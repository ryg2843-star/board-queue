using System;
using System.Collections.Generic;

List<string> queue = new List<string>();

Console.WriteLine("=== Электронная очередь ===");

// Добавление студентов.
QueueManager.AddStudent(queue, "Иван");
QueueManager.AddStudent(queue, "Анна");
QueueManager.AddStudent(queue, "Максим");

// Просмотр очереди.
Console.WriteLine("\nТекущая очередь:");
BoardQueue.ShowQueue(queue);

// Определение позиции студента.
Console.WriteLine("\nПозиция Анны: " +
    BoardQueue.GetPosition(queue, "Анна"));

// Вызов следующего студента.
Console.WriteLine("\nВызван студент: " +
    BoardQueue.CallNext(queue));

// Удаление студента.
QueueManager.RemoveStudent(queue, "Максим");

// Просмотр итоговой очереди.
Console.WriteLine("\nИтоговая очередь:");
BoardQueue.ShowQueue(queue);