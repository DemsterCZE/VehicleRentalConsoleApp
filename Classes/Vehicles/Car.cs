using SemestralniProjekt.Abstract;
using System.Text.Json.Serialization;

namespace SemestralniProjekt.Classes.Vehicles;

public sealed class Car : Vehicle
{

    [JsonConstructor]
    public Car(Guid id, string brandName, string modelName, int yearOfProduction, decimal pricePerDay,bool isRented,Guid? rentedBy,DateTime? rentedFrom,DateTime? rentedTo) : base(id, brandName, modelName, yearOfProduction, pricePerDay,isRented,rentedBy,rentedFrom,rentedTo)
    {
    }
    public Car(string brandName, string modelName, int yearOfProduction, decimal pricePerDay) : base(brandName, modelName, yearOfProduction, pricePerDay)
    {
    }

    public override int getMinAge()
    {
        return 18;
    }

    public override string getVehicleType()
    {
        return "Auto";
    }
}
