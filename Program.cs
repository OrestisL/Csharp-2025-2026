using ArgumentParser;
using Phonebook;

namespace _2025_2026;

class Program
{
    private static int height = 0;
    private static int width = 0;
    private static double p = 5;
    private static void Something(double d)
    {
        p+=d;
    }

    private double Something1(double d)
    {
        p+=d;
        return p;
    }

    private static void SetHeight(string s)
    {
        int.TryParse(s, out height);
    }

    private static void SetWidth(string s)
    {
        int.TryParse(s, out width);
    }

    private static double[,] CreateArray()
    {
        double[,] data = new double[width, height];
        for (int i = 0; i < width; i++)
        {
            for (int j = 0; j < height; j++)
            {
                data[i, j] = Random.Shared.NextDouble();
            }
        }

        return data;
    }

    private static void Print2dArray(double[,] data)
    {
        string array = "";
        for (int i = 0; i < data.GetLength(0); i++)
        {
            for (int j = 0; j < data.GetLength(1); j++)
            {
                array += $" {data[i, j].ToString("f3").Replace(",", ".")} ";
            }
            array += "\n";
        }
        Console.WriteLine(array);
    }
    private static void SetArgsList()
    {
        Argument.ArgsList.Add(new Argument("", "", "help", "-h", "Shows description for all arguments."));
        Argument.ArgsList.Add(new Argument("", "int", "width", "-wi", "Sets width of table."));
        Argument.ArgsList.Add(new Argument("", "int", "height", "-he", "Sets height of table."));
        Argument.ArgsList.Add(new Argument("", "string", "ContactName", "-name", "Sets name of contact."));
        Argument.ArgsList.Add(new Argument("", "string", "ContactNo", "-number", "Sets phone number of contact."));
        Argument.ArgsList.Add(new Argument("", "string", "ContactEmail", "-email", "Sets email of contact."));
        Argument.ArgsList.Add(new Argument("", "string", "ShowContacts", "-show", "Shows all contacts."));
        Argument.ArgsList.Add(new Argument("", "string", "Check for existing contacts", "-path", "Uses path to check for contacts. If empty, checks \"contacts.txt\""));
    }

    private static void ProcessArgument(string[] input,
        int idx, string cmd, ArgumentCallback callback)
    {
        // check if argument command exists in the list
        foreach (var argument in Argument.ArgsList)
        {
            if (argument.Cmd == cmd)
            {
                // special case for help
                if (argument.Cmd == "-h" ||
                    argument.Cmd == "-show")
                {
                    callback("");
                    return;
                }

                // call callback for the next index in the array
                if (idx < input.Length)
                    callback(input[idx + 1]);
                else if (idx == input.Length)
                    callback(input[idx]);
                else
                    throw new IndexOutOfRangeException();
            }
        }
    }

    private static void ShowHelp(string s)
    {
        string details = "";
        foreach (var argument in Argument.ArgsList)
        {
            details += argument.GetDetails() + "\n\n";
        }

        Console.WriteLine(details);
    }

    // contacts
    private static string Name = "";
    private static string PhoneNumber = "";
    private static string Email = "";
    private static string path = "";
    private static void SetName(string s)
    {
        Name = s;
    }

    private static void SetPhoneNo(string s)
    {
        PhoneNumber = s;
    }

    private static void SetEmail(string s)
    {
        Email = s;
    }

    private static void ShowContacts(string s)
    {
        string everything = "";
        foreach (Contact contact in Contact.ContactList)
        {
            everything += contact.ShowInfo() + "\n";
        }

        Console.WriteLine(everything);
    }

    private static void CheckForContacts(string s)
    {
        Contact.CheckForExistingContacts(s);
        path = s;
    }

    public static int Main(string[] args)
    {
        Observer.Action += Something;
        Observer.Action += Something;
        Observer.Action += Something;
        Observer.Action += Something;
        Observer.Action += Something;

        Observer.Action += (double _) => { Console.WriteLine(p); };

        Observer.Action?.Invoke(5.0);

        Observer.SomeEvent += Observer_SomeEvent;
        Observer.SomeEvent += Observer_SomeEvent;
        Observer.Invoke("0.5");
        CheckForContacts("");
        SetArgsList();

        for (int i = 0; i < args.Length; i++)
        {
            if (args[i].Equals("-h"))
                ProcessArgument(args, i, args[i], ShowHelp);
            else if (args[i].Equals("-he"))
                ProcessArgument(args, i, args[i], SetHeight);
            else if (args[i].Equals("-wi"))
                ProcessArgument(args, i, args[i], SetWidth);
            else if (args[i].Equals("-name"))
                ProcessArgument(args, i, args[i], SetName);
            else if (args[i].Equals("-number"))
                ProcessArgument(args, i, args[i], SetPhoneNo);
            else if (args[i].Equals("-email"))
                ProcessArgument(args, i, args[i], SetEmail);
            else if (args[i].Equals("-show"))
                ProcessArgument(args, i, args[i], ShowContacts);
            else if (args[i].Equals("-path"))
                ProcessArgument(args, i, args[i], CheckForContacts);
        }
        if (!string.IsNullOrWhiteSpace(Name) &&
            !string.IsNullOrWhiteSpace(Email) &&
            !string.IsNullOrWhiteSpace(PhoneNumber))
        {
            Contact contact = new Contact(Name, Email, PhoneNumber);
            Contact.ContactList.Add(contact);
            Contact.SaveContacts(path);
        }
        //Print2dArray(CreateArray());

        return 0;
    }

    private static float Observer_SomeEvent(string s)
    {
       return float.Parse(s);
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

//public static List<Student> Students = [];
//public static Student Student;
//public static List<Animal> Zoo = [];
//static void Main()
//{
//    string json = File.ReadAllText("info.txt");
//    Students = JsonConvert.DeserializeObject<List<Student>>(json);

//    Zoo.Add(new Cat());
//    Zoo.Add(new Cat());
//    Zoo.Add(new Dog());

//    for (int i = 0; i < Zoo.Count; i++)
//    {
//        Zoo[i].Voice();
//    }

//    string allInfo = "";
//    for (int i = 0; i < Students.Count; i++)
//    {
//        allInfo += PrintStudentInfo(Students[i]);
//    }

//    PrintToFile("info.txt", JsonConvert.SerializeObject(Students, Formatting.Indented));
//}

//static string PrintStudentInfo(Student student)
//{
//    string info =
//        $"ID:{student.Id}\nName:{student.Name}\n" +
//        $"Age:{student.Age}\n";
//    for (int i = 0; i < student.Grades.Count; i++)
//    {
//        KeyValuePair<string, float> pair = student.Grades.ElementAt(i);
//        info += $"Subject name: {pair.Key} -> {pair.Value}\n";
//    }
//    info += $"Average: {student.GetAverageGrade()}\n";
//    Console.Write(info);

//    return info;
//}

//public static void PrintToFile(string filePath, string content)
//{
//    if (File.Exists(filePath))
//    {
//        Console.WriteLine("File already exists, overwriting!!!");
//    }

//    File.WriteAllText(filePath, content);
//}