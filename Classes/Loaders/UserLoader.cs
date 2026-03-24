using SemestralniProjekt.Abstract;
using SemestralniProjekt.Interface;
using System.Text.Json;


namespace SemestralniProjekt.Classes.Loaders;

public sealed class UserLoader : ILoader<User>
{
    private readonly string filePath;
    private readonly JsonSerializerOptions config = new JsonSerializerOptions() { WriteIndented = true };
    private List<User> users;
    public UserLoader(string filePath)
    {
        if (Path.GetExtension(filePath) != ".json")
        {
            throw new ArgumentException("Povolený je pouze soubor s příponou .json");
        }

        if (!File.Exists(filePath))
        {
            File.WriteAllText(filePath, "[]"); // Vytvoří prázdný soubor, pokud neexistuje
        }
        this.filePath = filePath;
    }

    public bool doesUserExist(string name)
    {
        return users.Any(u => u.getName() == name);
    }
    public void load()
    {
        string jsonString = File.ReadAllText(filePath);
        if (string.IsNullOrWhiteSpace(jsonString))
        {
            jsonString = "[]";
        }
        users = JsonSerializer.Deserialize<List<User>>(jsonString) ?? new List<User>();
    }
    public void add(User? caller, User item)
    {
        users.Add(item);
        save();
    }

    private void save()
    {
        string json = JsonSerializer.Serialize(users, config);
        File.WriteAllText(filePath, json);
    }

    public List<User> getAllItems()
    {
        return users;
    }

    public User getItemById(Guid id)
    {
        return users.FirstOrDefault(u => u.getId() == id) ?? throw new KeyNotFoundException($"Uživatel s ID '{id}' nebyl nalezen.");
    }

    public User getItemByName(string name)
    {
        return users.FirstOrDefault(u => u.getName() == name) ?? throw new KeyNotFoundException($"Uživatel se zadaným jménem neexistuje");
    }

    public void remove(User caller, User item)
    {
        if (caller == null || !caller.isAdmin())
        {
            throw new UnauthorizedAccessException("Pouze administrátor může odstranit uživatele.");
        }
        if (!users.Remove(item))
        {
            throw new KeyNotFoundException("Uživatel nebyl nalezen a nelze jej odstranit.");
        }
        save();
    }
}