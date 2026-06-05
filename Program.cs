class UnitConverter
{
    private Dictionary<string, double> _unit = new Dictionary<string, double>();

    public UnitConverter()
    {
        _unit["MILLIMETER"] = 10;
        _unit["CENTIMETER"] = 1.0;
        _unit["DECIMETER"] = 0.1;
        _unit["METER"] = 0.01;
        _unit["KILOMETER"] = 0.00001;
    }

    public double Converter(string from, string to, double amount)
    {
        if (!_unit.ContainsKey(from.ToUpper()) || !_unit.ContainsKey(to.ToUpper()))
        {
            return -1;
        }
        double fromRate = _unit[from.ToUpper()];
        double toRate = _unit[to.ToUpper()];

        return amount / fromRate * toRate;
    }
}

class Operation
{
    private UnitConverter _unitConvert = new UnitConverter();

    enum MenuOption { Unknown, Exit, Convert }

    private MenuOption ParseCommand(string command)
    {
        return command switch
        {
            "0" or "exit" => MenuOption.Exit,
            "1" or "start" => MenuOption.Convert,
            _ => MenuOption.Unknown
        };
    }

    public void Start()
    {
        while (true)
        {
            Menu();
            string userInput = Input();
            MenuOption option = ParseCommand(userInput);

            switch (option)
            {
                case MenuOption.Exit:
                    return;

                case MenuOption.Convert:
                    ExecuteConvertation();
                    break;

                case MenuOption.Unknown:
                default:
                    Console.WriteLine("Error. Unknown command");
                    break;
            }
        }
    }

    public void ExecuteConvertation()
    {
        Console.WriteLine("-----New Convertation------");

        Console.WriteLine("Enter unit from (millimeter, centimeter, decimeter, meter, kilometer)");
        string fromUnit = Console.ReadLine()?.Trim() ?? "";

        Console.WriteLine("Enter unit to (millimeter, centimeter, decimeter, meter, kilometer)");
        string toUnit = Console.ReadLine()?.Trim() ?? "";

        Console.WriteLine("Enter amount: ");
        if (double.TryParse(Console.ReadLine(), out double amount))
        {
            double result = _unitConvert.Converter(fromUnit, toUnit, amount);

            if (result == -1)
            {
                Console.WriteLine("Error: One or both units are not supported");
            }

            else Console.WriteLine($"Result: {amount} {fromUnit.ToUpper()} = {result:F4} {toUnit.ToUpper()}");
        }

        else
        {
            Console.WriteLine("Invalid amount format");
        }

    }

    public void Menu()
    {
        Console.WriteLine("-----Unit Convertation-----");
        Console.WriteLine("[1] or [start] - convertation");
        Console.WriteLine("[0] or [exit] - exit programm");
    }

    public string Input()
    {
        Console.Write("Choose:");
        string input = Console.ReadLine();
        return input.Trim().ToLower() ?? "";
    }
}

class Program
{
    static void Main()
    {
        Operation convert = new Operation();
        convert.Start();
    }
}