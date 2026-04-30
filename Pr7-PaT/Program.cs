using System;

class ArrayExample
{
    static void Main()
    {
        char[] letters = { 'f', 'r', 'e', 'd', ' ', 's', 'm', 'i', 't', 'h' };
        string name = "";
        int[] a = new int[10];
        for (int i = 0; i < letters.Length; i++)
        {
            name += letters[i];
            a[i] = i + 1;
            SendMessage(name, a[i]);
        }
        Console.ReadKey();
    }
    /// <summary>
    /// Вывод строки с получаемой частью имени и кол-ва символов
    /// </summary>
    /// <param name="name"> Получаемое имя для вывода </param>
    /// <param name="msg"> Получаемое кол-во символов имя для вывода </param>
    static void SendMessage(string name, int msg)
    {
        Console.WriteLine("Hello, " + name + "! Count to " + msg);
    }
}