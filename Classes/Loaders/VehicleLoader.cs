using SemestralniProjekt.Abstract;
using SemestralniProjekt.Interface;
using System.Security;
using System.Text.Json;

namespace SemestralniProjekt.Classes.Loaders;

public sealed class VehicleLoader : ILoader<Vehicle>
{
    private readonly string filePath;
    private readonly JsonSerializerOptions config = new JsonSerializerOptions() { WriteIndented = true };
    private List<Vehicle> vehicles;
    public VehicleLoader(string filePath)
    {
        if (Path.GetExtension(filePath) != ".json")
        {
            throw new ArgumentException("Povolený je pouze soubor s příponou .json");
        }

        if (!File.Exists(filePath))
        {
            File.WriteAllText(filePath, "[]");
        }
        this.filePath = filePath;
    }

    public void add(User caller, Vehicle item)
    {
        if (caller == null || !caller.isAdmin())
        {
            throw new SecurityException("Nemáte dostatečná oprávnění");
        }
        vehicles.Add(item);
        save();
    }

    public List<Vehicle> getAllItems()
    {
        return vehicles;
    }

    public List<Vehicle> getAvailibleVehicles()
    {
        return vehicles.Where(v => !(v.isVehicleRented())).ToList();
    }

    public Vehicle getItemById(Guid id)
    {
        return vehicles.FirstOrDefault(v => v.Id == id) ?? throw new KeyNotFoundException($"Vozidlo s ID '{id}' nebylo nalezeno.");
    }

    public void load()
    {
        string jsonString = File.ReadAllText(filePath);
        if (string.IsNullOrWhiteSpace(jsonString))
        {
            jsonString = "[]";
        }
        vehicles = JsonSerializer.Deserialize<List<Vehicle>>(jsonString) ?? throw new JsonException("Nastala chyba při načítání zkontrolujte strukturu souboru");
    }

    public void rentVehicle(User caller, Vehicle item, DateTime to)
    {
        if (caller == null)
        {
            throw new SecurityException("Pro zarezervovani se musíte přihlásit");
        }
        item.rentVehicle(to, caller);
        save();
    }

    public void returnVehicle(User caller, Vehicle item)
    {
        if (caller == null || caller.isAdmin())
        {
            throw new SecurityException("Pouze zákazník může vrátit auto");
        }
        if (item.getRentedById() != caller.getId())
        {
            throw new SecurityException("Nemůžete vrátit auto, které jste si nepronajali");
        }
        item.returnVehicle(caller);
        save();
    }

    public List<Vehicle> getUserRentedVehicles(User user)
    {
        return vehicles.Where(v => v.getRentedById() == user.getId()).ToList();
    }

    private void save()
    {
        string json = JsonSerializer.Serialize(vehicles, config);
        File.WriteAllText(filePath, json);
    }
    public void remove(User caller, Vehicle item)
    {

        if (!caller.isAdmin())
        {
            throw new SecurityException("Nemáte oprávnění provést tuto operaci");
        }
        vehicles.Remove(item);
        save();
    }

}

