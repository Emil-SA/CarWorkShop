class Car
{
    private string _name;
    private string _engine;
    private string _wheel;
    private string _body;
    private List<string> Accessories;

    public Car(string name, string engine, string wheel, string body)
    {
        _name = name;
        _engine = engine;
        _wheel = wheel;
        _body = body;

    }

    public void ShowCarParts()
    {
        Console.WriteLine($" {_engine}\n {_wheel}\n {_body}");
    }
    public void CarName(int index)
    {
        Console.WriteLine($"{index}: {_name}");
    }
}
