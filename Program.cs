
namespace SemestralniProjekt;

using SemestralniProjekt.AppLogic;
using System.Security.Cryptography;

internal class Program
{
    static void Main(string[] args)
    {

        RentalApp app = new RentalApp("Vehicles.json", "Users.json", SHA256.Create());
        app.run();

    }
}