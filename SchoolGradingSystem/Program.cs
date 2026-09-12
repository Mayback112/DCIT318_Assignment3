using System;
using System.Collections.Generic;
using System.IO;

class Student
{
    public int Id { get; }
    public string FullName { get; }
    public int Score { get; }

    public Student(int id, string fullName, int score)
    {
        Id = id;
        FullName = fullName;
        Score = score;
    }

    public char GetGrade()
    {
        return Score switch
        {
            >= 80 and <= 100 => 'A',
            >= 70 and <= 79 => 'B',
            >= 60 and <= 69 => 'C',
            >= 50 and <= 59 => 'D',
            _ => 'F'
        };
    }
}

class InvalidScoreFormatException : Exception
{
    public InvalidScoreFormatException(string message) : base(message)
    {
    }
}

class MissingFieldException : Exception
{
    public MissingFieldException(string message) : base(message)
    {
    }
}

class StudentResultProcessor
{
    public List<Student> ReadStudentsFromFile(string path)
    {
        var students = new List<Student>();
        using var reader = new StreamReader(path);
        
        string? line;
        while ((line = reader.ReadLine()) != null)
        {
            if (string.IsNullOrWhiteSpace(line))
            {
                continue;
            }

            var fields = line.Split(',');
            if (fields.Length != 3)
            {
                throw new MissingFieldException($"Invalid field count in line: {line}");
            }

            if (!int.TryParse(fields[0].Trim(), out var id))
            {
                throw new MissingFieldException($"Invalid ID format in line: {line}");
            }

            var fullName = fields[1].Trim();

            if (!int.TryParse(fields[2].Trim(), out var score))
            {
                throw new InvalidScoreFormatException($"Invalid score format in line: {line}");
            }

            students.Add(new Student(id, fullName, score));
        }

        return students;
    }

    public void WriteReportToFile(List<Student> students, string path)
    {
        using var writer = new StreamWriter(path);
        foreach (var student in students)
        {
            var grade = student.GetGrade();
            writer.WriteLine($"{student.FullName} (ID: {student.Id}): Score = {student.Score}, Grade = {grade}");
        }
    }
}

class Program
{
    static void Main()
    {
        const string inputPath = "students.txt";
        const string outputPath = "report.txt";

        var processor = new StudentResultProcessor();

        try
        {
            var students = processor.ReadStudentsFromFile(inputPath);
            processor.WriteReportToFile(students, outputPath);
            Console.WriteLine("Report generated successfully.");
        }
        catch (FileNotFoundException)
        {
            Console.WriteLine($"Error: Input file '{inputPath}' not found.");
        }
        catch (InvalidScoreFormatException ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
        catch (MissingFieldException ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Unexpected error: {ex.Message}");
        }
    }
}