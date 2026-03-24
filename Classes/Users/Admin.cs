using SemestralniProjekt.Abstract;
using System.Text.Json.Serialization;

namespace SemestralniProjekt.Classes.Users;

public sealed class Admin : User
{

    [JsonConstructor]
    public Admin(Guid id, string name, DateOnly dateOfBirth, string passwordHash) : base(id, name, dateOfBirth, passwordHash)
    {
    }
    public Admin(string name, DateOnly dateOfBirth, string passwordHash) : base(name, dateOfBirth, passwordHash)
    {
    }
    public override bool isAdmin()
    {
        return true;
    }
}