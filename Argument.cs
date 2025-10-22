namespace ArgumentParser;

// function signature for argument callbacks
public delegate void ArgumentCallback(string s);

/// <summary>
/// Command line argument base class.
/// </summary>
public class Argument
{
    public static List<Argument> ArgsList = [];
    private readonly object _value;

    private string _name = "";
    public string Name => _name;

    private readonly string _type;
    public string Type => _type;

    private string _cmd = "";
    public string Cmd => _cmd;
    private string _description = "";
    public string Description => _description;

    public object Value
    {
        get
        {
            if (_value == null)
            {
                switch (Type)
                {
                    case "double":
                    case "float":
                    case "int":
                        return 0;
                    case "string":
                        return "";
                    case "bool":
                        return false;
                    case "char":
                        return '0';
                    default:
                        return null;

                }
            }
            else 
            {
                switch (Type)
                {
                    case "double":
                        return (double)_value;
                    case "float":
                        return (float)_value;
                    case "int":
                        return (int)_value;
                    case "string":
                        return (string)_value;
                    case "bool":
                        return (bool)_value;
                    case "char":
                        return (char)_value;
                    default:
                        return null;

                }
            }
        }
    }

    public Argument(object value, string type, string name, string cmd, string description)
    {
        _value = value;
        _type = type;
        _name = name;
        _cmd = cmd;
        _description = description;
    }

    public string GetDetails()
    {
        string value = Name == "help" ? "" : $"value ({Type})";

        return $"Argument: {Name}\n" +
            $"Description: {Description}\n" +
            $"Usage: {Cmd} {value}";
    }
}