Freezer[] freezers = new Freezer[8];

freezers[0] = new Freezer();
freezers[1] = new Freezer(150);
freezers[2] = new Freezer(200, 18, 24);
freezers[3] = new Freezer(250, 16, 22, "White");
freezers[4] = new Freezer(300, 18, 25, "Silver", "Bosch");
freezers[5] = new Freezer(320, 20, 26, "Black", "Samsung", true);
freezers[6] = new Freezer(400, 18, 24, "Graphite", "LG", true, 18500.50m);
freezers[7] = new Freezer(-50, -10, -5, "   ", "", true, -500m);

for (int i = 0; i < freezers.Length; i++)
{
    Console.WriteLine($"Freezer #{i + 1}");
    Console.WriteLine(freezers[i].ToString());
}
partial class Freezer
{
    private int capacity;
    private int min_temp;
    private int max_temp;
    private string color;
    private string brand;
    private bool isNoFrost;       
    private decimal price;    
    
    private static int voltage;
    private static string category;

    static Freezer()
    {
        voltage = 220;
        category = "household appliances";
    }
    public Freezer()
    {
        capacity = 0;
        min_temp = 0;
        max_temp = 0;
        color = "none";
        brand = "none";
        isNoFrost = false;
        price = 0;
    }
    
}
partial class Freezer
{
    public Freezer(int capacity) : this()
    {
        if (capacity < 0) this.capacity = 0;
        else this.capacity = capacity;

    }
    public Freezer(int capacity, int min_temp, int max_temp) : this(capacity)
    {
        if (min_temp < 0)
        {
            this.min_temp = 0;
        }
        else
        {
            this.min_temp = min_temp;
        }
        if (max_temp < 0)
        {
            this.max_temp = 0;
        }
        else
        {
            this.max_temp = max_temp;
        }
    }
    public Freezer(int capacity, int min_temp, int max_temp, string color) : this(capacity, min_temp, max_temp)
    {
        if (String.IsNullOrEmpty(color) || String.IsNullOrWhiteSpace(color))
        {
            this.color = "none";
        }
        else
        {
            this.color = color;
        }
    }
    public Freezer(int capacity, int min_temp, int max_temp, string color, string brand) : this(capacity, min_temp, max_temp, color)
    {

        if (String.IsNullOrEmpty(brand) || String.IsNullOrWhiteSpace(brand))
        {
            this.brand = "none";
        }
        else
        {
            this.brand = brand;
        }
    }
    public Freezer(int capacity, int min_temp, int max_temp, string color, string brand, bool isNoFrost) : this(capacity, min_temp, max_temp, color, brand)
    {
        this.isNoFrost = isNoFrost;
    }
    public Freezer(int capacity, int min_temp, int max_temp, string color, string brand, bool isNoFrost, decimal price) : this(capacity, min_temp, max_temp, color, brand, isNoFrost)
    {
        if (price < 0)
        {
            this.price = 0;
        }
        else
        {
            this.price = price;
        }
    }
    public override string ToString()
    {
        return $"Capacity: {capacity}\nMin temp: {min_temp}\nMax temp: {max_temp}\nColor: {color}\nBrand: {brand}\nIs no frost: {isNoFrost}\nPrice: {price}\nVoltage: {voltage}\nCategory: {category}\n";
    }
}