namespace SemestralniProjekt.Exceptions;


/* 
 Vyhazuje se, pokud řidič nesplní minimalní podmínky
 věku pro pronájem vozidla. Například pokud se pokusí pronajmout silnou motorku pro kterou je , ale je mu pouze 18 let, což je pod minimálním věkem 24 let pro pronájem motorky.
 */
public sealed class InvalidAgeException : Exception
{
    public InvalidAgeException(string message) : base(message) { }
}

/* 
   Vyhazuje se, pokud zadané datum pronájmu není platné. 
  Například pokud se pokusí pronajmout vozidlo s datem konce pronájmu, 
  které je dříve než datum začátku pronájmu.
*/
public sealed class InvalidRentalPeriodException : Exception
{
    public InvalidRentalPeriodException(string message) : base(message) { }
}

/* 
Vyhazuje se, pokud se někdo pokusí pronajmout vozidlo, které je již pronajaté.
*/
public sealed class VehicleAlreadyRentedException : Exception
{
    public VehicleAlreadyRentedException(string message) : base(message) { }
}
