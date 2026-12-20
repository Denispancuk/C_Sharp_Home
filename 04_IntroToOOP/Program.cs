Point point = new Point();
point.Print();
Console.WriteLine(point);
class MyClass
{
    private int number;
    private string name;

    private const float PI = 3.14f;
    private readonly int id = 10;

    public MyClass()
    {
        id = 100;
    }
    //void setID(int id)
    //{
    //    this.id = id;
    //}
}

class Point
{
    private int x;

    private int y;

    public Point():this(0,0)
    {
        
    }
    public Point(int x,int y)
    {
        X = x;
        Y = y;
    }
    public void SetX(int NewX)
    {
        if (NewX > 0)
        {
            this.x = NewX;
        }
        else { 
        this.x = 0; 
        }
    }
    public void SetY(int NewY)
    {
        if (NewY > 0)
        {
            this.y = NewY;
        }
        else
        {
            this.y = 0;
        }
    }
    public int GetX() { return x; } 
    public int GetY() { return y; }
    private string name;

    public string Name
    {
        get { return name; }
        set { name = value; }
    }


    //Properties
    public int X
    {
        get { return x; }
        set
        {
            if (value < 0)
                x = 0;
            else
            {
                x = value;
            }

        }
    }
    public int Y
    {
        get { return y; }
        set
        {
            if (value < 0)
                y = 0;
            else
            {
                y = value;
            }

        }
    }
    public void Print()
    {
        Console.WriteLine($"X: {x} | Y: {y}");
    }

    public override string ToString()
    {
        return $"X: {x} | Y: {y}";
    }
}
