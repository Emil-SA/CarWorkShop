class WorkShop
{
    private List<Car> carList;
    private List<Car> ownedCars;

    public WorkShop()
    {
        carList =
            [
            new Car("Toyota", "new", "old", "pink")
            ];
        ownedCars = 
            [

            ];
    }
    public void Garage()
    {
        int index = 0;
        foreach( Car car in ownedCars)
        {
            car.CarName(index);
        }
    }
    public void BuyCar()
    {
        int index = 0;
        Console.Clear();
        Console.WriteLine("Which car would u like");
        foreach( Car car in carList)
        {
            index++;
            car.CarName(index);
        }
        var input = Console.ReadLine();
        if ( input != null )
        {
            carList.Add(new Car(input,"new","new","red"));
            Garage();
        }
        
    }

    public void Menu()
    {
        Console.WriteLine("1. Pick a car\n2. Buy new car\n3. Leave Workshop");
        var input = Console.ReadKey();
        switch (input.Key)
        {
            case ConsoleKey.D1:
                Console.Clear();
                Garage();
                break;
            case ConsoleKey.D2:
                Console.Clear();
                BuyCar();
                break;
            case ConsoleKey.D3:
                Environment.Exit(0);
                break;


        }

        
    }
}
