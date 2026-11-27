using System.Text;
class Program
{
    static void Main()
    {
        Console.OutputEncoding = Encoding.UTF8;
        Console.WriteLine("Домашнее задание 10.1. Геометрические фигуры. Ввод не требуется."); Figure[] figures = { new Point(1, 2, "красный", true), new Circle(0, 0, "синий", true, 3), new Rectangle(2, 3, "зелёный", false, 4, 5) }; foreach (Figure figure in figures) { figure.Print(); figure.MoveHorizontal(2); figure.MoveVertical(-1); figure.ChangeColor("жёлтый"); figure.SetVisible(!figure.IsVisible()); figure.Print(); }
    }
}
