using SemestralniProjekt.Abstract;
using System.Text.Json.Serialization;

namespace SemestralniProjekt.Classes.Users;

public sealed class Customer : User
{
    [JsonConstructor]
    public Customer(Guid id, string name, DateOnly dateOfBirth, string passwordHash) : base(id, name, dateOfBirth, passwordHash)
    {
    }
    public Customer(string name, DateOnly dateOfBirth, string passwordHash) : base(name, dateOfBirth, passwordHash)
    {
    }
    public override bool isAdmin()
    {
        return false;
    }
}

