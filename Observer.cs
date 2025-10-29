namespace _2025_2026;

public class Observer
{
    public static Action<double> Action = 
        delegate (double d){};
    public static Func<double, double> Func = 
        delegate (double d){ return d; };
    
    public delegate float SomeDelegate(string s);
    public static event SomeDelegate SomeEvent = 
        delegate (string s) { return 1.0f; };

    public static float Invoke(string s)
    {
        return SomeEvent.Invoke(s);
    }
}
