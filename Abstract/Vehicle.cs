using SemestralniProjekt.Classes.Users;
using SemestralniProjekt.Classes.Vehicles;
using SemestralniProjekt.Exceptions;
using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json.Serialization;

namespace SemestralniProjekt.Abstract;


/* Abstraktni trida pro vozidla, ktera bude slouzit jako zaklad pro konkretni typy vozidel (auto, motorka, dodavka atd.) */
    [JsonPolymorphic(TypeDiscriminatorPropertyName = "type")]
    [JsonDerivedType(typeof(Car), "Auto")]
public abstract class Vehicle { 
        
        private readonly Guid id;
        private readonly string brandName;
        private readonly string modelName;
        private readonly int yearOfProduction;
        private decimal pricePerDay;
        private bool isRented = false;
        private Guid? rentedBy; 
        private DateTime? rentedFrom;
        private DateTime? rentedTo;

    //Properties pro JsonSerializer
        public Guid Id => id;
        public string BrandName => brandName;
        public string ModelName => modelName;  
        public int YearOfProduction => yearOfProduction;
        public decimal PricePerDay => pricePerDay;
        public bool IsRented => isRented;
        public Guid? RentedBy => rentedBy;
        public DateTime? RentedFrom => rentedFrom;
        public DateTime? RentedTo => rentedTo;



    // Konstruktor pro inicializaci vozidla s validací vstupních dat
    [JsonConstructor]
    public Vehicle(Guid id, string brandName, string modelName, int yearOfProduction, decimal pricePerDay,bool isRented,Guid? rentedBy,DateTime? rentedFrom, DateTime? rentedTo) {

            if (String.IsNullOrWhiteSpace(brandName) || String.IsNullOrWhiteSpace(modelName)) {
                throw new ArgumentException("Je nutné vyplnit oba dva názvy (Značka a Model)"); 
            }
            if(yearOfProduction < 1990 || yearOfProduction > DateTime.Today.Year) { 
                throw new ArgumentException("Rok výroby musí být mezi 1990 a aktuálním rokem.");
            }

            if(pricePerDay <= 0) { 
                throw new ArgumentException("Cena za den musí být nezáporná.");
            }

            this.id = id;
            this.brandName = brandName;
            this.modelName = modelName;
            this.yearOfProduction = yearOfProduction;
            this.pricePerDay = pricePerDay;
            this.isRented = isRented;
            this.rentedBy = rentedBy;
            this.rentedFrom = rentedFrom;
            this.rentedTo = rentedTo;
    
        }

       public Vehicle(string brandName, string modelName, int yearOfProduction, decimal pricePerDay) : this(Guid.NewGuid(), brandName, modelName, yearOfProduction, pricePerDay,false,null,null,null) {}

        public Guid getId() { 
                return id;
            }

        public string getBrandName() { 
            return brandName;
        }

        public string getModelName() { 
            return modelName;
        }

        public int getYearOfProduction() { 
            return yearOfProduction;
        }

        public decimal getPricePerDay() {
            return pricePerDay;
        }

        public abstract int getMinAge();

        public abstract string getVehicleType();

        public DateTime? getRentedFrom() {
            return rentedFrom;
        }

        public DateTime? getRentedTo(){
            return rentedTo;
        }
        
        public Guid? getRentedById() {
            return rentedBy;
    }   

        public void setRentedBy(User renter) {
            this.rentedBy = renter.getId();
    }

        private void clearRentalState()
        {
            this.rentedBy = null;
            this.rentedFrom = null;
            this.rentedTo = null;
            this.isRented = false;
    }

    public bool isVehicleRented() { 
            return isRented;
        }

        public void rentVehicle(DateTime rentedTo, User customer) {

        /*  
         Podmínka kontrolující, zda je vozidlo již pronajato. 
         */
        if (isRented) {
               throw new VehicleAlreadyRentedException("Toto vozidlo je již pronajato.");
            }

        /* 
         Podmínka kontrolující věk řidiče
         */

        if (customer.getAgeFromDateOfBirth() < getMinAge()) {
                throw new InvalidAgeException($"Pro pronájem tohoto vozidla musíte být alespoň {this.getMinAge()} let starý.");
            }

            DateTime currentTime = DateTime.Today;

            /*  
            Podmínka kontrolující, zdali je datum vrácení v budoucnosti.
            */

        if (currentTime > rentedTo.Date) {
                throw new InvalidRentalPeriodException("Datum vrácení musí být v budoucnosti.");
            }

           /*  
           Podmínka kontrolující, zdali je doba půjčení alespoň 3 dny.
           */

        if ((rentedTo.Date - currentTime).Days < 3) {
                throw new InvalidRentalPeriodException("Doba půjčení musí být minimalně 3 dny.");
            }
            
            this.rentedFrom = currentTime;
            this.rentedTo = rentedTo;
            this.isRented = true;
            this.setRentedBy(customer);

    }

            public void returnVehicle(User calledBy) {
 
                if (!isRented) {
                    throw new InvalidOperationException("Toto vozidlo není momentálně pronajato.");
                }

                if (calledBy.getId() != rentedBy)
                {
                    throw new ArgumentException("Toto vozidlo může vrátit pouze uživatel, který si ho pronajal.");
                }

        this.clearRentalState();
    }

    public decimal calculateRentalCost(DateTime returnDate)
    {
        DateTime startDate = rentedFrom ?? DateTime.Now;

        if (returnDate.Date < startDate.Date)
        {
            throw new ArgumentException("Datum vrácení nemůže být dříve než datum vypůjčení.");
        }
        int rentalDuration = (returnDate.Date - startDate.Date).Days;

        const int minimumDays = 3;
        if (rentalDuration < minimumDays)
        {
            rentalDuration = minimumDays;
        }

        return rentalDuration * this.pricePerDay;
    }
    public override string ToString()
    {
        return $"{getVehicleType()}: {getBrandName()} {getModelName()} ({getYearOfProduction()}) - {getPricePerDay()}CZK/den";
    }
}

