using System;
using System.Collections.Generic;

Console.OutputEncoding = System.Text.Encoding.UTF8;

Console.WriteLine("Практична робота №1. Шаблонний метод");
Console.WriteLine();

Console.WriteLine("Завдання 1:");
TaskProcessor mathTask = new MathTaskProcessor();
TaskProcessor programmingTask = new ProgrammingTaskProcessor();
mathTask.ProcessTask();
Console.WriteLine();
programmingTask.ProcessTask();

Console.WriteLine();
Console.WriteLine("Завдання 2:");
string text = "Шаблонний метод дозволяє винести незмінну структуру алгоритму в базовий клас, " +
              "а змінні частини реалізувати у похідних класах. Це допомагає уникнути дублювання коду.";

TextFrame left = new LeftAlignedTextFrame();
TextFrame right = new RightAlignedTextFrame();

Console.WriteLine("Вирівнювання зліва:");
left.PrintFrame(text);

Console.WriteLine();
Console.WriteLine("Вирівнювання справа:");
right.PrintFrame(text);

abstract class TaskProcessor
{
    public void ProcessTask()
    {
        Console.WriteLine("Розпочато виконання завдання.");
        ExecuteTask();
        Console.WriteLine("Завдання успішно завершено.");
    }

    protected abstract void ExecuteTask();
}

class MathTaskProcessor : TaskProcessor
{
    protected override void ExecuteTask()
    {
        Console.WriteLine("Виконується перевірка математичного розрахунку.");
    }
}

class ProgrammingTaskProcessor : TaskProcessor
{
    protected override void ExecuteTask()
    {
        Console.WriteLine("Виконується компіляція та перевірка програмного коду.");
    }
}

abstract class TextFrame
{
    protected const int Width = 100;

    public void PrintFrame(string text)
    {
        PrintBorder();
        foreach (string line in SplitText(text))
        {
            PrintLine(AlignText(line));
        }
        PrintBorder();
    }

    private static void PrintBorder()
    {
        Console.WriteLine("+" + new string('-', Width + 2) + "+");
    }

    private static void PrintLine(string line)
    {
        Console.WriteLine("| " + line.PadRight(Width) + " |");
    }

    private static List<string> SplitText(string text)
    {
        List<string> lines = new();
        string[] words = text.Split(' ', StringSplitOptions.RemoveEmptyEntries);
        string currentLine = "";

        foreach (string word in words)
        {
            if ((currentLine + " " + word).Trim().Length > Width)
            {
                lines.Add(currentLine);
                currentLine = word;
            }
            else
            {
                currentLine = (currentLine + " " + word).Trim();
            }
        }

        if (currentLine.Length > 0)
        {
            lines.Add(currentLine);
        }

        return lines;
    }

    protected abstract string AlignText(string line);
}

class LeftAlignedTextFrame : TextFrame
{
    protected override string AlignText(string line) => line.PadRight(Width);
}

class RightAlignedTextFrame : TextFrame
{
    protected override string AlignText(string line) => line.PadLeft(Width);
}
