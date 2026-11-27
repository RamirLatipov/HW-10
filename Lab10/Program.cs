using System.Text;
class Program
{
    static void Main()
    {
        Console.OutputEncoding = Encoding.UTF8;
        Console.WriteLine("Упражнение 10.1. Шифрование и дешифрование строк.");
        string text = "Привет, Мир! Ёж, Яя Zz";
        Console.WriteLine("Исходный текст: " + text);
        ICipher[] ciphers = { new ACipher(), new BCipher() };
        foreach (ICipher cipher in ciphers)
        {
            string encrypted = cipher.Encode(text);
            Console.WriteLine(cipher.GetType().Name + ": " + encrypted);
            Console.WriteLine("Обратно: " + cipher.Decode(encrypted));
        }

        Console.WriteLine("\nДомашнее задание 10.1. Геометрические фигуры.");
        Console.WriteLine("Программа сама перемещает фигуры и меняет цвет, ввод не требуется.");
        Figure[] figures = { new Point(1, 2, "красный", true), new Circle(0, 0, "синий", true, 3), new Rectangle(2, 3, "зелёный", false, 4, 5) };
        foreach (Figure figure in figures)
        {
            figure.Print();
            figure.MoveHorizontal(2);
            figure.MoveVertical(-1);
            figure.ChangeColor("жёлтый");
            figure.SetVisible(!figure.IsVisible());
            figure.Print();
        }
    }
}
