using Newtonsoft.Json;
namespace Phonebook;

public class Contact
{   
    public static List<Contact> ContactList = [];
    public string Name { get; private set; }
    public string Email { get; private set; }
    public string PhoneNumber { get; private set; }

    public Contact(string name, string email, string phoneNumber)
    {
        Name = name;
        Email = email;
        PhoneNumber = phoneNumber;
    }

    public string ShowInfo()
    {
        return $"Name: {Name}\n" +
            $"Phone #: {PhoneNumber}\n" +
            $"email: {Email}\n";
    }

    public static void CheckForExistingContacts(string path)
    {
        if (string.IsNullOrWhiteSpace(path))
            path = "contacts.txt";

        if (File.Exists(path))
        {
            string json = File.ReadAllText(path);
            ContactList = JsonConvert.DeserializeObject<List<Contact>>(json);
        }
    }

    public static void SaveContacts(string path)
    {
        if (string.IsNullOrWhiteSpace(path))
            path = "contacts.txt";
        string json = JsonConvert.SerializeObject(ContactList, Formatting.Indented);
        File.WriteAllText(path, json);
    }
}