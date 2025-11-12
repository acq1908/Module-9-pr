using System;
using System.Collections.Generic;
using System.Linq;

// ПАТТЕРН ФАСАД 
public class RoomBookingSystem
{
    public void BookRoom(string guestName, int roomNumber)
    {
        Console.WriteLine($"[RoomBooking] Room #{roomNumber} booked for {guestName}.");
    }

    public void CancelBooking(int roomNumber)
    {
        Console.WriteLine($"[RoomBooking] Booking for room #{roomNumber} canceled.");
    }
}

public class RestaurantSystem
{
    public void ReserveTable(string guestName, int tableNumber)
    {
        Console.WriteLine($"[Restaurant] Table #{tableNumber} reserved for {guestName}.");
    }

    public void OrderFood(string guestName, string dish)
    {
        Console.WriteLine($"[Restaurant] {guestName} ordered {dish}.");
    }
}

public class EventManagementSystem
{
    public void BookConferenceHall(string eventName)
    {
        Console.WriteLine($"[EventManagement] Conference hall booked for '{eventName}'.");
    }

    public void OrderEquipment(string eventName, string equipment)
    {
        Console.WriteLine($"[EventManagement] Equipment '{equipment}' ordered for '{eventName}'.");
    }
}

public class CleaningService
{
    public void ScheduleCleaning(int roomNumber)
    {
        Console.WriteLine($"[CleaningService] Cleaning scheduled for room #{roomNumber}.");
    }

    public void PerformCleaning(int roomNumber)
    {
        Console.WriteLine($"[CleaningService] Room #{roomNumber} cleaned.");
    }
}
public class TaxiService
{
    public void OrderTaxi(string guestName)
    {
        Console.WriteLine($"[TaxiService] Taxi ordered for {guestName}.");
    }
}
// ФАСАД ДЛЯ УПРАВЛЕНИЯ ОТЕЛЕМ
public class HotelFacade
{
    private RoomBookingSystem _roomBooking;
    private RestaurantSystem _restaurant;
    private EventManagementSystem _eventSystem;
    private CleaningService _cleaning;
    private TaxiService _taxi;

    public HotelFacade(
        RoomBookingSystem roomBooking,
        RestaurantSystem restaurant,
        EventManagementSystem eventSystem,
        CleaningService cleaning,
        TaxiService taxi)
    {
        _roomBooking = roomBooking;
        _restaurant = restaurant;
        _eventSystem = eventSystem;
        _cleaning = cleaning;
        _taxi = taxi;
    }

    public void BookRoomWithServices(string guestName, int roomNumber, string dish)
    {
        Console.WriteLine("\n=== Scenario: Book room with services ===");
        _roomBooking.BookRoom(guestName, roomNumber);
        _restaurant.OrderFood(guestName, dish);
        _cleaning.ScheduleCleaning(roomNumber);
        Console.WriteLine("[HotelFacade] Room booking with services completed.\n");
    }

    public void OrganizeEvent(string eventName, string equipment, string guestName, int roomNumber)
    {
        Console.WriteLine("\n=== Scenario: Organize event ===");
        _eventSystem.BookConferenceHall(eventName);
        _eventSystem.OrderEquipment(eventName, equipment);
        _roomBooking.BookRoom(guestName, roomNumber);
        Console.WriteLine("[HotelFacade] Event organized successfully.\n");
    }

    public void ReserveTableWithTaxi(string guestName, int tableNumber)
    {
        Console.WriteLine("\n=== Scenario: Reserve table with taxi ===");
        _restaurant.ReserveTable(guestName, tableNumber);
        _taxi.OrderTaxi(guestName);
        Console.WriteLine("[HotelFacade] Table reserved and taxi ordered.\n");
    }

    public void CancelRoom(int roomNumber)
    {
        Console.WriteLine("\n=== Scenario: Cancel room booking ===");
        _roomBooking.CancelBooking(roomNumber);
    }

    public void RequestCleaning(int roomNumber)
    {
        Console.WriteLine("\n=== Scenario: Request cleaning ===");
        _cleaning.PerformCleaning(roomNumber);
    }
}


// ПАТТЕРН КОМПОНОВЩИК (COMPOSITE)

public abstract class OrganizationComponent
{
    protected string _name;

    public OrganizationComponent(string name)
    {
        _name = name;
    }

    public abstract void Display(int depth);
    public abstract double GetBudget();
    public abstract int GetEmployeeCount();

    public virtual void Add(OrganizationComponent component)
    {
        throw new NotImplementedException();
    }

    public virtual void Remove(OrganizationComponent component)
    {
        throw new NotImplementedException();
    }

    public virtual OrganizationComponent FindByName(string name)
    {
        return _name.Equals(name, StringComparison.OrdinalIgnoreCase) ? this : null;
    }
}

public class Employee : OrganizationComponent
{
    public string Position { get; set; }
    public double Salary { get; set; }
    public bool IsContractor { get; set; } 

    public Employee(string name, string position, double salary, bool isContractor = false)
        : base(name)
    {
        Position = position;
        Salary = salary;
        IsContractor = isContractor;
    }

    public override void Display(int depth)
    {
        string type = IsContractor ? "Contractor" : "Employee";
        Console.WriteLine(new string('-', depth) + $" {type}: {_name} ({Position}), Salary: {Salary}");
    }

    public override double GetBudget()
    {
        return IsContractor ? 0 : Salary;
    }

    public override int GetEmployeeCount()
    {
        return 1;
    }
}
public class Department : OrganizationComponent
{
    private List<OrganizationComponent> _children = new List<OrganizationComponent>();

    public Department(string name) : base(name) { }

    public override void Add(OrganizationComponent component)
    {
        _children.Add(component);
    }

    public override void Remove(OrganizationComponent component)
    {
        _children.Remove(component);
    }

    public override void Display(int depth)
    {
        Console.WriteLine(new string('-', depth) + $" Department: {_name}");
        foreach (var c in _children)
            c.Display(depth + 2);
    }

    public override double GetBudget()
    {
        return _children.Sum(c => c.GetBudget());
    }

    public override int GetEmployeeCount()
    {
        return _children.Sum(c => c.GetEmployeeCount());
    }

    public override OrganizationComponent FindByName(string name)
    {
        if (_name.Equals(name, StringComparison.OrdinalIgnoreCase))
            return this;

        foreach (var c in _children)
        {
            var found = c.FindByName(name);
            if (found != null)
                return found;
        }
        return null;
    }
    public void ShowAllEmployees()
    {
        Console.WriteLine($"\nСотрудники отдела '{_name}':");
        Display(2);
    }
}

// ГЛАВНАЯ ПРОГРАММА
class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("===== ПАТТЕРН ФАСАД =====");

        var facade = new HotelFacade(
            new RoomBookingSystem(),
            new RestaurantSystem(),
            new EventManagementSystem(),
            new CleaningService(),
            new TaxiService()
        );

        facade.BookRoomWithServices("Ален Чернов", 101, "Паста Карбонара");
        facade.OrganizeEvent("IT Meetup", "Проектор и микрофоны", "Руслан Моисеев", 202);
        facade.ReserveTableWithTaxi("Андрей Иванов", 5);
        facade.RequestCleaning(101);
        facade.CancelRoom(202);

        Console.WriteLine("\n===== ПАТТЕРН КОМПОНОВЩИК =====");

        Department headOffice = new Department("Головной офис");

        Department itDept = new Department("IT отдел");
        Department hrDept = new Department("HR отдел");
        Department subDept = new Department("Отдел тестирования");

        Employee emp1 = new Employee("Ален Чернов", "Разработчик", 250000);
        Employee emp2 = new Employee("Руслан Моисеев", "Системный администратор", 220000);
        Employee emp3 = new Employee("Мария Петрова", "HR менеджер", 180000);
        Employee emp4 = new Employee("Иван Сидоров", "Тестировщик", 150000);
        Employee emp5 = new Employee("Дмитрий Ким", "Фрилансер", 100000, isContractor: true);

        subDept.Add(emp4);
        itDept.Add(emp1);
        itDept.Add(emp2);
        itDept.Add(emp5);
        itDept.Add(subDept);
        hrDept.Add(emp3);

        headOffice.Add(itDept);
        headOffice.Add(hrDept);

        headOffice.Display(1);

        Console.WriteLine($"\nОбщий бюджет компании: {headOffice.GetBudget()} тенге");
        Console.WriteLine($"Общее количество сотрудников: {headOffice.GetEmployeeCount()}");

        var found = headOffice.FindByName("Ален Чернов");
        if (found != null)
        {
            Console.WriteLine("\nНайден сотрудник:");
            found.Display(2);
        }

        itDept.ShowAllEmployees();
    }
}
