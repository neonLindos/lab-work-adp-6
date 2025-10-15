

using lab_work_adp_6.task1;
using lab_work_adp_6.task2;

void TestTask1()
{
    DeliveryContext deliveryContext = new DeliveryContext();

    Console.WriteLine("Выберите тип доставки: 1 - Стандартная, 2 - Экспресс, 3 - Международная");
    string choice = Console.ReadLine();

    switch (choice)
    {
        case "1":
            deliveryContext.SetShippingStrategy(new ShippingStrategy());
            break;
        case "2":
            deliveryContext.SetShippingStrategy(new ExpressShippingStrategy());
            break;
        case "3":
            deliveryContext.SetShippingStrategy(new InternationalShippingStrategy());
            break;
        default:
            Console.WriteLine("Неверный выбор.");
            return;
    }

    Console.WriteLine("Введите вес посылки (кг):");
    decimal weight = Convert.ToDecimal(Console.ReadLine());

    Console.WriteLine("Введите расстояние доставки (км):");
    decimal distance = Convert.ToDecimal(Console.ReadLine());

    decimal cost = deliveryContext.CalculateCost(weight, distance);
    Console.WriteLine($"Стоимость доставки: {cost:C}");
}

void TestTask2()
{
    WeatherStation weatherStation = new WeatherStation();

    WeatherDisplay mobileApp = new WeatherDisplay("Мобильное приложение");
    WeatherDisplay digitalBillboard = new WeatherDisplay("Электронное табло");

    Console.WriteLine("Регистрация наблюдателей...");
    weatherStation.RegisterObserver(mobileApp);
    weatherStation.RegisterObserver(digitalBillboard);

    weatherStation.SetTemperature(25.0f);
    weatherStation.SetTemperature(30.0f);

    Console.WriteLine("\nУдаление электронного табло...");
    weatherStation.RemoveObserver(digitalBillboard);

    weatherStation.SetTemperature(28.0f);
}

TestTask1();
TestTask2();