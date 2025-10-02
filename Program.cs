using System.Diagnostics;

abstract class Product
{
    internal int price;
    public int Price
    {
        set {
            if (value > 0) { price = value; }
        }
        get { return price; }
    }
    public int Id;
    public Product(int id, int price) {  
        Id = id;
        Price = price;
    }

    public virtual void Display_id() 
    {
        Console.WriteLine($"изделие {Id}");
    }
}

class Mechanism: Product
{
    public Mechanism(int id, int price) : base(id, price) { }
    public override void Display_id() //переопределение
    {
        base.Display_id(); 
        Console.WriteLine($"является изделием типа 'механизм'");
    }
}

class Node: Product
{
    public Node(int id, int price) : base(id, price) { }
    public override void Display_id()
    {
        Console.WriteLine($"Id изделия типа 'узел': {Id}");
    }
    public override string ToString()
    {
        return "Цена изделия типа 'узел' составляет " + Price + " руб";
    }
}

class Detail: Product
{
    public Detail(int id, int price) : base(id, price) { }
    public override void Display_id()
    {
        Console.WriteLine($"Id изделия типа 'деталь': {Id}");
    }

    public static Detail operator +(Detail det1, Detail det2) 
    {
        int id = det1.Id;
        int total = det1.Price + det2.Price;
        return new Detail(id, total);
    }
}

class Programm
{
    static void Main()
    {
        Detail det1 = new Detail(1234, 30);
        det1.Display_id();
        Detail det2 = new Detail(1235, 70);

        Node node1 = new Node(5678, 110);
        node1.Display_id();
        Console.WriteLine(node1);

        Product mech1 = new Mechanism(9012, 200);
        mech1.Display_id();

        Detail det3 = det1 + det2;
        Console.WriteLine("Цена объединнёной детали {0}: {1} руб", det3.Id, det3.Price);
    }
}
