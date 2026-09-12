using System;
using System.Collections.Generic;

interface IInventoryItem
{
    int Id { get; }
    string Name { get; }
    int Quantity { get; set; }
}

class ElectronicItem : IInventoryItem
{
    public int Id { get; }
    public string Name { get; }
    public int Quantity { get; set; }
    public string Brand { get; }
    public int WarrantyMonths { get; }

    public ElectronicItem(int id, string name, int quantity, string brand, int warrantyMonths)
    {
        Id = id;
        Name = name;
        Quantity = quantity;
        Brand = brand;
        WarrantyMonths = warrantyMonths;
    }
}

class GroceryItem : IInventoryItem
{
    public int Id { get; }
    public string Name { get; }
    public int Quantity { get; set; }
    public DateTime ExpiryDate { get; }

    public GroceryItem(int id, string name, int quantity, DateTime expiryDate)
    {
        Id = id;
        Name = name;
        Quantity = quantity;
        ExpiryDate = expiryDate;
    }
}

class DuplicateItemException : Exception
{
    public DuplicateItemException(string message) : base(message)
    {
    }
}

class ItemNotFoundException : Exception
{
    public ItemNotFoundException(string message) : base(message)
    {
    }
}

class InvalidQuantityException : Exception
{
    public InvalidQuantityException(string message) : base(message)
    {
    }
}

class InventoryRepository<T> where T : IInventoryItem
{
    private readonly Dictionary<int, T> _items = new();

    public void AddItem(T item)
    {
        if (_items.ContainsKey(item.Id))
        {
            throw new DuplicateItemException($"Item with ID {item.Id} already exists.");
        }
        _items[item.Id] = item;
    }

    public T GetItemById(int id)
    {
        if (!_items.TryGetValue(id, out var item))
        {
            throw new ItemNotFoundException($"Item with ID {id} not found.");
        }
        return item;
    }

    public void RemoveItem(int id)
    {
        if (!_items.Remove(id))
        {
            throw new ItemNotFoundException($"Item with ID {id} not found.");
        }
    }

    public List<T> GetAllItems()
    {
        return _items.Values.ToList();
    }

    public void UpdateQuantity(int id, int newQuantity)
    {
        if (newQuantity < 0)
        {
            throw new InvalidQuantityException("Quantity cannot be negative.");
        }
        var item = GetItemById(id);
        item.Quantity = newQuantity;
    }
}

class WareHouseManager
{
    private readonly InventoryRepository<ElectronicItem> _electronics = new();
    private readonly InventoryRepository<GroceryItem> _groceries = new();

    public void SeedData()
    {
        _electronics.AddItem(new ElectronicItem(1, "Laptop", 10, "Dell", 24));
        _electronics.AddItem(new ElectronicItem(2, "Smartphone", 25, "Samsung", 12));
        _electronics.AddItem(new ElectronicItem(3, "Tablet", 15, "Apple", 12));

        _groceries.AddItem(new GroceryItem(1, "Milk", 50, DateTime.Now.AddDays(7)));
        _groceries.AddItem(new GroceryItem(2, "Bread", 30, DateTime.Now.AddDays(3)));
        _groceries.AddItem(new GroceryItem(3, "Eggs", 100, DateTime.Now.AddDays(14)));
    }

    public void PrintAllItems<T>(InventoryRepository<T> repository) where T : IInventoryItem
    {
        var items = repository.GetAllItems();
        if (items.Count == 0)
        {
            Console.WriteLine("No items found.");
            return;
        }

        foreach (var item in items)
        {
            if (item is ElectronicItem electronic)
            {
                Console.WriteLine($"ID: {electronic.Id}, Name: {electronic.Name}, Quantity: {electronic.Quantity}, Brand: {electronic.Brand}, Warranty: {electronic.WarrantyMonths} months");
            }
            else if (item is GroceryItem grocery)
            {
                Console.WriteLine($"ID: {grocery.Id}, Name: {grocery.Name}, Quantity: {grocery.Quantity}, Expiry: {grocery.ExpiryDate:yyyy-MM-dd}");
            }
        }
    }

    public void IncreaseStock<T>(InventoryRepository<T> repository, int id, int amount) where T : IInventoryItem
    {
        try
        {
            var item = repository.GetItemById(id);
            repository.UpdateQuantity(id, item.Quantity + amount);
            Console.WriteLine($"Stock increased for item {id}. New quantity: {item.Quantity}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error increasing stock: {ex.Message}");
        }
    }

    public void RemoveItemById<T>(InventoryRepository<T> repository, int id) where T : IInventoryItem
    {
        try
        {
            repository.RemoveItem(id);
            Console.WriteLine($"Item {id} removed successfully.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error removing item: {ex.Message}");
        }
    }

    public InventoryRepository<ElectronicItem> Electronics => _electronics;
    public InventoryRepository<GroceryItem> Groceries => _groceries;
}

class Program
{
    static void Main()
    {
        var manager = new WareHouseManager();
        manager.SeedData();

        Console.WriteLine("=== Groceries ===");
        manager.PrintAllItems(manager.Groceries);
        Console.WriteLine();

        Console.WriteLine("=== Electronics ===");
        manager.PrintAllItems(manager.Electronics);
        Console.WriteLine();

        Console.WriteLine("=== Triggering duplicate item add ===");
        try
        {
            manager.Electronics.AddItem(new ElectronicItem(1, "Duplicate Laptop", 5, "HP", 24));
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Caught: {ex.Message}");
        }
        Console.WriteLine();

        Console.WriteLine("=== Triggering remove non-existent item ===");
        manager.RemoveItemById(manager.Groceries, 999);
        Console.WriteLine();

        Console.WriteLine("=== Triggering invalid quantity update ===");
        try
        {
            manager.Electronics.UpdateQuantity(1, -5);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Caught: {ex.Message}");
        }
    }
}