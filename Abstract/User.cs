using SemestralniProjekt.Classes.Users;
using SemestralniProjekt.Exceptions;
using System.Text.Json.Serialization;

namespace SemestralniProjekt.Abstract;


// Anotace pro deserializaci uživatelů, kteří mohou být buď admini nebo zákazníci. Discriminator "type" bude sloužit k rozlišení mezi těmito dvěma typy při načítání z JSON souboru.
[JsonPolymorphic(TypeDiscriminatorPropertyName = "type")]
[JsonDerivedType(typeof(Admin), "admin")]
[JsonDerivedType(typeof(Customer), "customer")]
public abstract class User
{

    private readonly Guid id;
    private string name;
    private string passwordHash;
    private readonly DateOnly dateOfBirth;

    // Properties pro JsonSerializer
    public Guid Id => id;
    public string Name => name;
    public DateOnly DateOfBirth => dateOfBirth;
    public string PasswordHash => passwordHash;

    public Guid getId()
    {
        return id;
    }

    public string getName()
    {
        return name;
    }

    public DateOnly getDateOfBirth()
    {
        return dateOfBirth;
    }

    public string getPasswordHash()
    {
        return passwordHash;
    }


    // Konstruktor pro inicializaci uživatele s validací vstupních dat

    [JsonConstructor]
    public User(Guid id, string name, DateOnly dateOfBirth, string passwordHash)
    {
        if (String.IsNullOrWhiteSpace(name))
        {
            throw new ArgumentException("Jméno nesmí být prázdné.");
        }
        if (dateOfBirth > DateOnly.FromDateTime(DateTime.Today))
        {
            throw new ArgumentException("Datum narození nesmí být v budoucnosti.");
        }
        DateOnly today = DateOnly.FromDateTime(DateTime.Today);
        int age = today.Year - dateOfBirth.Year;

        if (today < dateOfBirth.AddYears(age))
        {
            age--;
        }

        if (age < 18)
        {
            throw new InvalidAgeException("Musí Vám být alespoň 18 let.");
        }



        this.id = id;
        this.name = name;
        this.dateOfBirth = dateOfBirth;
        this.passwordHash = passwordHash;
    }

    public User(string name, DateOnly dateOfBirth, string passwordHash) : this(Guid.NewGuid(), name, dateOfBirth, passwordHash)
    {
    }

    public abstract bool isAdmin();

    public int getAgeFromDateOfBirth()
    {
        DateOnly today = DateOnly.FromDateTime(DateTime.Today);

        int age = today.Year - dateOfBirth.Year;
        if (today < dateOfBirth.AddYears(age))
        {
            age--;
        }
        return age;
    }

}

