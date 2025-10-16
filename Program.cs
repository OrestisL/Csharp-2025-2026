using Newtonsoft.Json;
namespace _2025_2026;

class Program
{
    public static List<Student> Students = [];
    public static Student Student;
    public static List<Animal> Zoo = [];
    static void Main()
    {
        string json = File.ReadAllText("info.txt");
        Students = JsonConvert.DeserializeObject<List<Student>>(json);

        Zoo.Add(new Cat());
        Zoo.Add(new Cat());
        Zoo.Add(new Dog());

        for (int i = 0; i < Zoo.Count; i++)
        {
            Zoo[i].Voice();
        }

        string allInfo = "";
        for (int i = 0; i < Students.Count; i++)
        {
            allInfo += PrintStudentInfo(Students[i]);
        }

        PrintToFile("info.txt", JsonConvert.SerializeObject(Students, Formatting.Indented));
    }

    static string PrintStudentInfo(Student student)
    {
        string info =
            $"ID:{student.Id}\nName:{student.Name}\n" +
            $"Age:{student.Age}\n";
        for (int i = 0; i < student.Grades.Count; i++)
        {
            KeyValuePair<string, float> pair = student.Grades.ElementAt(i);
            info += $"Subject name: {pair.Key} -> {pair.Value}\n";
        }
        info += $"Average: {student.GetAverageGrade()}\n";
        Console.Write(info);

        return info;
    }

    public static void PrintToFile(string filePath, string content)
    {
        if (File.Exists(filePath))
        {
            Console.WriteLine("File already exists, overwriting!!!");
        }

        File.WriteAllText(filePath, content);
    }
}

public class Student
{
    public static int StudentCount = 0;
    public int Id;
    public string Name;
    public int Age;

    private Dictionary<string, float> _grades = new();
    public Dictionary<string, float> Grades
    {
        get { return _grades; }
    }
    public Student() { StudentCount++; }
    public Student(int id, string name, int age)
    {
        Id = id;
        Name = name;
        Age = age;
        StudentCount++;
    }

    public void UpdateName(string name)
    {
        Name = name;
    }

    public void AddOrUpdateGrade(string name, float value)
    {
        if (_grades.ContainsKey(name))
        {
            _grades[name] = value;
        }
        else
        {
            _grades.Add(name, value);
        }
    }

    public float GetAverageGrade()
    {
        float sum = 0;
        foreach (KeyValuePair<string, float> pair in _grades)
        {
            if (pair.Key == "Thesis")
                continue;

            sum += pair.Value;
        }

        return (sum * 0.8f / (_grades.Count - 1) + _grades["Thesis"] * 0.2f);
    }
}

public abstract class Animal
{
    public string Name;

    public abstract void Voice();
}

public class Cat : Animal
{
    public override void Voice()
    {
        Console.WriteLine("Meow\n");
    }
}

public class Dog : Animal
{
    public override void Voice()
    {
        Console.WriteLine("Woof\n");
    }
}
