using System.Reflection;

Assembly assembly = Assembly.LoadFrom("TextToolsLibrary.dll");

Type? type = assembly.GetType("TextToolsLibrary.TextProcessor");

object? processor = Activator.CreateInstance(type!);

Console.Write("Введіть текст: ");
string text = Console.ReadLine()!;

Console.WriteLine();

Console.WriteLine("Кількість слів: " +
    type!.GetMethod("CountWords")!
    .Invoke(processor, new object[] { text }));

Console.WriteLine("Верхній регістр: " +
    type.GetMethod("ToUpperCase")!
    .Invoke(processor, new object[] { text }));

Console.WriteLine("Паліндром: " +
    type.GetMethod("IsPalindrome")!
    .Invoke(processor, new object[] { text }));

Console.WriteLine("Зворотний текст: " +
    type.GetMethod("ReverseText")!
    .Invoke(processor, new object[] { text }));

Console.WriteLine("Кількість голосних: " +
    type.GetMethod("CountVowels")!
    .Invoke(processor, new object[] { text }));