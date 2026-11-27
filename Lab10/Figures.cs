interface IMovable
{
    void MoveHorizontal(double distance);
    void MoveVertical(double distance);
}

abstract class Figure : IMovable
{
    protected string color;
    protected bool visible;
    protected double x;
    protected double y;

    protected Figure(double x, double y, string color, bool visible)
    {
        this.x = x; this.y = y; this.color = color; this.visible = visible;
    }
    public void MoveHorizontal(double distance) { x += distance; }
    public void MoveVertical(double distance) { y += distance; }
    public void ChangeColor(string color) { this.color = color; }
    public void SetVisible(bool visible) { this.visible = visible; }
    public bool IsVisible() { return visible; }
    public virtual void Print()
    {
        Console.WriteLine($"Координаты: ({x}; {y}), цвет: {color}, видимость: {(visible ? "видимая" : "невидимая")}");
    }
}

class Point : Figure
{
    public Point(double x, double y, string color, bool visible) : base(x, y, color, visible) { }
    public override void Print() { Console.Write("Точка. "); base.Print(); }
}

class Circle : Point
{
    private double radius;
    public Circle(double x, double y, string color, bool visible, double radius) : base(x, y, color, visible)
    {
        if (radius < 0) throw new ArgumentException("Радиус не может быть отрицательным.");
        this.radius = radius;
    }
    public double Area() { return Math.PI * radius * radius; }
    public override void Print()
    {
        Console.WriteLine($"Окружность. Центр: ({x}; {y}), цвет: {color}, видимость: {(visible ? "видимая" : "невидимая")}, радиус: {radius}, площадь круга: {Area():F2}");
    }
}

class Rectangle : Point
{
    private double width;
    private double height;
    public Rectangle(double x, double y, string color, bool visible, double width, double height) : base(x, y, color, visible)
    {
        if (width < 0 || height < 0) throw new ArgumentException("Стороны не могут быть отрицательными.");
        this.width = width; this.height = height;
    }
    public double Area() { return width * height; }
    public override void Print()
    {
        Console.WriteLine($"Прямоугольник. Координаты: ({x}; {y}), цвет: {color}, видимость: {(visible ? "видимая" : "невидимая")}, ширина: {width}, высота: {height}, площадь: {Area():F2}");
    }
}
