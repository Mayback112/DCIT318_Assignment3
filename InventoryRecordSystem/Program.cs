using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;

interface IInventoryEntity
{
    int Id { get; }
}

record InventoryItem(int Id, string Name, int Quantity, DateTime DateAdded) : IInventoryEntity;

class InventoryLogger<T> where T : IInventoryEntity
{
    private readonly List<T> _log = new();
    private readonly string _filePath;

    public InventoryLogger(string filePath)
    {
        _filePath = filePath;
    }

    public void Add(T item)
    {
        _log.Add(item);
    }

    public List<T> GetAll()
    {
        return _log;
    }

    public void SaveToFile()
    {
        try
        {
            var options = new JsonSerializerOptions { WriteIndented = true };
            var json = JsonSerializer.Serialize(_log, options);
            File.WriteAllText(_filePath, json);
            Console.WriteLine($"Data saved to {_filePath}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error saving to file: {ex.Message}");
        }
    }

    public void LoadFromFile()
    {
        try
        {
            if (!File.Exists(_filePath))
            {
                Console.WriteLine("No saved data file found.");
                return;
            }

            var json = File.ReadAllText(_filePath);
            var items = JsonSerializer.Deserialize<List<T>>(json);
            if (items != null)
            {
                _log.Clear();
                _log.AddRange(items);
                Console.WriteLine($"Data loaded from {_filePath}");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error loading from file: {ex.Message}");
        }
    }
}

class InventoryApp
{
    private readonly InventoryLogger<InventoryItem> _logger;

    public InventoryApp()
    {
        _logger = new InventoryLogger<InventoryItem>("inventory.json");
    }

    public void SeedSampleData()
    {
        _logger.Add(new InventoryItem(1, "Laptop", 10, DateTime.Now.AddDays(-30)));
        _logger.Add(new InventoryItem(2, "Mouse", 50, DateTime.Now.AddDays(-15)));
        _logger.Add(new InventoryItem(3, "Keyboard", 30, DateTime.Now.AddDays(-10)));
        _logger.Add(new InventoryItem(4, "Monitor", 15, DateTime.Now.AddDays(-5)));
        _logger.Add(new InventoryItem(5, "Headphones", 25, DateTime.Now.AddDays(-2)));
    }

    public void SaveData()
    {
        _logger.SaveToFile();
    }

    public void LoadData()
    {
        _logger.LoadFromFile();
    }

    public void PrintAllItems()
    {
        var items = _logger.GetAll();
        Console.WriteLine("=== Inventory Items ===");
        if (items.Count == 0)
        {
            Console.WriteLine("No items in inventory.");
            return;
        }

        foreach (var item in items)
        {
            Console.WriteLine($"ID: {item.Id}, Name: {item.Name}, Quantity: {item.Quantity}, Date Added: {item.DateAdded:yyyy-MM-dd}");
        }
    }

    public void ClearLog()
    {
        _logger.GetAll().Clear();
        Console.WriteLine("In-memory log cleared.");
    }
}

class Program
{
    static void Main()
    {
        var app = new InventoryApp();
        app.SeedSampleData();
        app.SaveData();
        app.ClearLog();
        app.LoadData();
        app.PrintAllItems();
    }
}