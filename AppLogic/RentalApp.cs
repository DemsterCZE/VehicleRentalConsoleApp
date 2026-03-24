using SemestralniProjekt.Abstract;
using SemestralniProjekt.Classes.Loaders;
using SemestralniProjekt.Classes.Users;
using SemestralniProjekt.Classes.Vehicles;
using SemestralniProjekt.Security;
using System.Globalization;
using System.Security.Cryptography;
using System.Text;

namespace SemestralniProjekt.AppLogic;

public sealed class RentalApp
{
    private bool isLoggedIn = false;
    private readonly UserLoader userLoader;
    private readonly VehicleLoader vehicleLoader;
    private readonly PasswordHashManager passwordHasher;
    private User loggedInUser;
    public RentalApp(string vehiclePath, string userPath, HashAlgorithm hashAlgorithm)
    {
        this.userLoader = new UserLoader(userPath);
        this.vehicleLoader = new VehicleLoader(vehiclePath);
        this.passwordHasher = new PasswordHashManager(hashAlgorithm);
    }

    public void run()
    {
        userLoader.load();
        vehicleLoader.load();
        Console.OutputEncoding = Encoding.UTF8;
        drawHeader();
        if (!isLoggedIn)
        {
            Console.WriteLine("Před používáním systému je třeba se přihlásit");
            do
            {
                Console.WriteLine();
                Console.WriteLine("p - Přihlásit se");
                Console.WriteLine("r - Registrovat se");
                char choice = Char.ToLower(Console.ReadKey(true).KeyChar);

                switch (choice)
                {

                    case 'p':
                        {
                            (string username, string password, User user) loginData = drawLogin();
                            if (loginData.username == null || loginData.password == null || loginData.user == null)
                            {
                                Console.WriteLine("Přihlášení se nezdařilo, zkuste to znovu.");
                                break;
                            }

                            if (passwordHasher.verifyPassword(loginData.password, loginData.user.getPasswordHash()))
                            {
                                Console.WriteLine($"Přihlášení úspěšné, vítejte {loginData.user.getName()}!");
                                loggedInUser = loginData.user;
                                isLoggedIn = true;
                            }
                            else
                            {
                                Console.WriteLine("Neplatné heslo, zkuste to znovu.");
                            }
                            break;
                        }


                    case 'r':
                        {
                            (string username, string password, DateOnly time) registerData = drawRegister();
                            try
                            {
                                User newUser = new Customer(registerData.username, registerData.time, passwordHasher.hashPassword(registerData.password));
                                userLoader.add(null, newUser);
                                loggedInUser = newUser;
                                isLoggedIn = true;

                            }
                            catch (Exception e)
                            {
                                Console.WriteLine($"Registrace se nezdařila: {e.Message}");
                            }
                            break;
                        }
                    default:
                        {
                            Console.WriteLine("Neplatná volba, zkuste to znovu.");
                            break;
                        }
                }
            } while (!isLoggedIn);
        }

        do
        {
            char choice;
            Console.Clear();
            drawMainMenu();
            try
            {
                choice = Console.ReadKey(true).KeyChar;
            }
            catch (Exception e)
            {
                choice = '0';
            }
            switch (choice)
            {
                case '1':
                    {
                        rentVehicleCustomer();
                        break;
                    }
                case '2':
                    {
                        returnVehicleCustomer();
                        break;
                    }
                case '3':
                    {
                        if (loggedInUser.isAdmin())
                        {
                            Console.Clear();
                            drawAdminPanel();
                        }
                        else
                        {
                            
                        }
                        break;
                    }
                default:
                    {
                        Console.WriteLine("Neplatná volba, zkuste to znovu.");
                        break;
                    }

            }

        } while (isLoggedIn);


    }

    // Část vytvořena pomocí AI(gemini) prompt : "Udělej mi hezké ui do mého systému půjčovny vozidel, jedná se o konzolovou aplikaci v jazyce c#" 
    private void drawHeader()
    {
        Console.ForegroundColor = ConsoleColor.Cyan;
        Console.WriteLine("╔══════════════════════════════════════════════════════╗");
        Console.WriteLine("║                                                      ║");
        Console.WriteLine("║           🚗  SYSTÉM PŮJČOVNY VOZIDEL 1.0            ║");
        Console.WriteLine("║                                                      ║");
        Console.WriteLine("╚══════════════════════════════════════════════════════╝");
        Console.ForegroundColor = ConsoleColor.Green;
    }


    private void returnVehicleCustomer()
    {
        Console.Clear();
        int choice;
        int index = 1;
        List<Vehicle> vehicles = vehicleLoader.getUserRentedVehicles(loggedInUser);
        foreach (Vehicle vehicle in vehicles) {
            Console.WriteLine($"({index}) {vehicle.ToString()}");
            index++;
        }
        Console.WriteLine("Vyberte vozidlo k vrácení zadáním jeho čísla:");
        try
        {
            choice = int.Parse(Console.ReadKey(true).KeyChar.ToString());
        }
        catch (Exception ex) { 
            Console.WriteLine("Neplatný vstup, zadejte číslo.");
            Console.WriteLine("\nStiskněte libovolnou klávesu pro návrat...");
            Console.ReadKey();
            return;
        }
        choice--;
        if(choice<0 || choice >= vehicles.Count)
        {
            Console.WriteLine("Neplatný výběr, zadejte číslo z nabídky.");
            Console.WriteLine("\nStiskněte libovolnou klávesu pro návrat...");
            Console.ReadKey();
            return;
        }
        
        
        Console.Clear();
        Console.WriteLine("Opravdu chcete vrátit:");
        Console.WriteLine(vehicles[choice].ToString()+" ?");
        Console.WriteLine("a - Ano, vrátit vozidlo");
        if (Console.ReadKey(true).KeyChar != 'a')
        {
            Console.WriteLine("Vrácení vozidla bylo zrušeno.");
            Console.WriteLine("\nStiskněte libovolnou klávesu pro návrat...");
            Console.ReadKey();
            return;
        }
        try
        {
            vehicleLoader.returnVehicle(loggedInUser, vehicles[choice]);
        }
        catch (Exception ex) { 
            Console.WriteLine($"Chyba při vracení vozidla: {ex.Message}");
            Console.WriteLine("\nStiskněte libovolnou klávesu pro návrat...");
            Console.ReadKey();
            return;
        }
        
        Console.WriteLine("Vozidlo bylo úspěšně vráceno.");
        Console.WriteLine("\nStiskněte libovolnou klávesu pro návrat...");
        Console.ReadKey();

    }

    private void rentVehicleCustomer()
    {
        string inputDate;
        DateTime rentedTo;
        int choice;
        Console.Clear();
        Console.WriteLine("Dostupná vozidla:");
        List<Vehicle> availableVehicles = vehicleLoader.getAvailibleVehicles();
        if (availableVehicles.Count == 0)
        {
            Console.WriteLine("Momentálně nejsou k dispozici žádná vozidla.");
            Console.WriteLine("\nStiskněte libovolnou klávesu pro návrat...");
            Console.ReadKey();

            return;
        }
        int index = 1;
        foreach (Vehicle vehicle in availableVehicles)
        {
            Console.WriteLine($"({index}) {vehicle.ToString()}");
            index++;
        }

        try
        {
            choice = int.Parse(Console.ReadLine());
        }
        catch (Exception e)
        {
            Console.WriteLine("Neplatný vstup, zadejte číslo.");
            Console.WriteLine("\nStiskněte libovolnou klávesu pro návrat...");
            Console.ReadKey();
            return;
        }
        choice--;
        if (choice < 0 || choice >= availableVehicles.Count)
        {
            Console.WriteLine("Neplatný výběr, zadejte číslo z nabídky.");
            Console.WriteLine("\nStiskněte libovolnou klávesu pro návrat...");
            Console.ReadKey();
            return;
        }
        Console.WriteLine("Zadejte datum vrácení vozidla (dd.mm.rrrr):");

        inputDate = Console.ReadLine();
        
        if(!DateTime.TryParseExact(inputDate, "dd.MM.yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out rentedTo)) {
            Console.WriteLine("Špatný formát data. Použij dd.MM.yyyy.");
            Console.WriteLine("\nStiskněte libovolnou klávesu pro návrat...");
            Console.ReadKey();
            return;
        }
        int days = (rentedTo.Date - DateTime.Now.Date).Days;
        if (days <= 0) days = 1;
        Vehicle selectedVehicle = availableVehicles[choice];
        try
        {
            Console.Clear();
            Console.WriteLine("--- SHRNUTÍ OBJEDNÁVKY ---");
            Console.WriteLine($"Vozidlo:         {selectedVehicle.getBrandName()} {selectedVehicle.getModelName()}");
            Console.WriteLine($"Datum vypůjčení: {DateTime.Now:dd.MM.yyyy}");
            Console.WriteLine($"Datum vrácení:   {rentedTo:dd.MM.yyyy}");
            Console.WriteLine($"Počet dní:       {days}");
            Console.WriteLine($"Celková cena:    {selectedVehicle.calculateRentalCost(rentedTo)} Kč");
            Console.WriteLine("--------------------------");
            Console.Write("Potvrdit objednávku? (a/n): ");
        } catch (Exception e)
        {
            Console.Clear();
            Console.WriteLine($"Chyba při výpočtu rezervace: {e.Message}");
            Console.WriteLine("\nStiskněte libovolnou klávesu pro návrat...");
            Console.ReadKey();
            return;
        }
        string confirm = Console.ReadLine()?.ToLower();
        if (confirm != "a")
        {
            Console.WriteLine("Objednávka byla zrušena.");
            Console.WriteLine("\nStiskněte libovolnou klávesu pro návrat...");
            Console.ReadKey();
            return;
        }

        try
        {
            vehicleLoader.rentVehicle(loggedInUser, selectedVehicle, rentedTo);
            Console.WriteLine("\nRezervace proběhla úspěšně!");
        }
        catch (Exception e)
        {
            Console.WriteLine($"Chyba při půjčování vozidla: {e.Message}");
        }

        Console.WriteLine("\nStiskněte libovolnou klávesu pro návrat...");
        Console.ReadKey();
    }


    private void drawMainMenu()
    {
        Console.WriteLine();
        Console.Write($"Přihlášen jako:");
        Console.ForegroundColor = ConsoleColor.Yellow;
        Console.Write($" {loggedInUser.getName()} ");
        Console.ForegroundColor = ConsoleColor.Green;
        Console.WriteLine("");
        Console.WriteLine("1. Půjčit vozidlo");
        Console.WriteLine("2. Vrátit vozidlo");
        if (loggedInUser.isAdmin())
        {
            Console.WriteLine("3. Správa vozidel (admin)");
        }
    }



    private void drawAdminPanel()
    {
        bool inAdminMenu = true;
        while (inAdminMenu)
        {
            Console.Clear();
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine("               🛠️  ADMINISTRAČNÍ PANEL");
            Console.WriteLine("────────────────────────────────────────────────────────");
            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine("  1. Zobrazit kompletní seznam vozidel");
            Console.WriteLine("  2. Přidat nové vozidlo");
            Console.WriteLine("  3. Odstranit vozidlo");
            Console.WriteLine("  0. Zpět do hlavního menu");
            Console.WriteLine("────────────────────────────────────────────────────────");
            Console.ForegroundColor = ConsoleColor.Green;
            Console.Write("Vyberte akci: ");

            string choice = Console.ReadKey(true).KeyChar.ToString();

            switch (choice)
            {
                case "1":
                    showAllVehiclesAdmin();
                    break;
                case "2":
                    addNewVehicleAdmin();
                    break;
                case "3":
                    removeVehicleAdmin();
                    break;
                case "0":
                    inAdminMenu = false;
                    break;
                default:
                    Console.WriteLine("Neplatná volba.");
                    break;
            }
        }
    }

    private void showAllVehiclesAdmin()
    {
        Console.Clear();
        Console.WriteLine("📋 KOMPLETNÍ SEZNAM VOZIDEL");
        Console.WriteLine("--------------------------");
        List<Vehicle> allVehicles = vehicleLoader.getAllItems();

        if (allVehicles.Count == 0)
        {
            Console.WriteLine("V databázi nejsou žádná vozidla.");
        }
        else
        {
            int index = 1;
            foreach (Vehicle v in allVehicles)
            {
                string status = v.isVehicleRented() ? "Vypůjčené" : "Volné";
                Console.WriteLine($"{v.getId()} [{status}] {v.ToString()}");
            }
        }
        Console.WriteLine("\nStiskněte libovolnou klávesu pro návrat...");
        Console.ReadKey();
    }

    // Část vytvořena pomocí AI(gemini) prompt : "udelas mi hezke ui barvy formatovani teto metody" "
    private void addNewVehicleAdmin()
    {
        Console.Clear();

        Console.ForegroundColor = ConsoleColor.Cyan;
        Console.WriteLine("=================================");
        Console.WriteLine("        ➕ PŘIDÁNÍ VOZIDLA       ");
        Console.WriteLine("=================================");
        Console.ResetColor();

        string brandName, modelName;
        int yearOfProduction;
        decimal pricePerDay;

        // ZNAČKA
        Console.ForegroundColor = ConsoleColor.Yellow;
        Console.Write("Zadejte značku vozidla: ");
        Console.ResetColor();

        brandName = Console.ReadLine();

        if (String.IsNullOrWhiteSpace(brandName))
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine("❌ Prosím zadejte značku.");
            Console.ResetColor();

            Console.WriteLine("\nStiskněte libovolnou klávesu pro návrat...");
            Console.ReadKey();
            return;
        }

        // MODEL
        Console.ForegroundColor = ConsoleColor.Yellow;
        Console.Write("Zadejte model vozidla: ");
        Console.ResetColor();

        modelName = Console.ReadLine();

        if (String.IsNullOrWhiteSpace(modelName))
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine("❌ Prosím zadejte model.");
            Console.ResetColor();

            Console.WriteLine("\nStiskněte libovolnou klávesu pro návrat...");
            Console.ReadKey();
            return;
        }

        // ROK
        Console.ForegroundColor = ConsoleColor.Yellow;
        Console.Write("Zadejte rok výroby: ");
        Console.ResetColor();

        try
        {
            yearOfProduction = int.Parse(Console.ReadLine());
        }
        catch
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine("❌ Neplatný vstup. Zadejte pouze číslo.");
            Console.ResetColor();

            Console.WriteLine("\nStiskněte libovolnou klávesu pro návrat...");
            Console.ReadKey();
            return;
        }

        // CENA
        Console.ForegroundColor = ConsoleColor.Yellow;
        Console.Write("Zadejte cenu za den pronájmu: ");
        Console.ResetColor();

        try
        {
            pricePerDay = decimal.Parse(Console.ReadLine());
        }
        catch
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine("❌ Neplatná cena.");
            Console.ResetColor();

            Console.WriteLine("\nStiskněte libovolnou klávesu pro návrat...");
            Console.ReadKey();
            return;
        }

        // TYP VOZIDLA
        Console.ForegroundColor = ConsoleColor.Cyan;
        Console.WriteLine("\nVyberte typ vozidla:");
        Console.ResetColor();

        Console.WriteLine("1️⃣  Osobní auto");

        Console.ForegroundColor = ConsoleColor.Yellow;
        Console.Write("\nVaše volba: ");
        Console.ResetColor();

        char typeChoice = Console.ReadKey(true).KeyChar;

        switch (typeChoice)
        {
            case '1':
                try
                {
                    Vehicle newVehicle = new Car(brandName, modelName, yearOfProduction, pricePerDay);
                    vehicleLoader.add(loggedInUser, newVehicle);

                    Console.ForegroundColor = ConsoleColor.Green;
                    Console.WriteLine("\n\n✅ Vozidlo bylo úspěšně přidáno.");
                    Console.ResetColor();
                }
                catch (Exception ex)
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine($"\n❌ Chyba: {ex.Message}");
                    Console.ResetColor();
                    Console.WriteLine("\nStiskněte libovolnou klávesu pro návrat...");
                    Console.ReadKey();
                    return;
                }
                break;

            default:
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("\n❌ Neplatný výběr typu vozidla.");
                Console.ResetColor();
                break;
        }

        Console.WriteLine("\nStiskněte libovolnou klávesu pro návrat...");
        Console.ReadKey();
    }

    private void removeVehicleAdmin()
    {
        Console.WriteLine("\n❌ ODSTRANĚNÍ VOZIDLA");
        List<Vehicle> allVehicles = vehicleLoader.getAllItems();
        int idChoice;
        int index = 1;
        foreach (Vehicle v in allVehicles)
        {
            string status = v.isVehicleRented() ? "Vypůjčené" : "Volné";
            Console.WriteLine($"({index}) [{status}] {v.ToString()}");
            index++;
        }
        Console.WriteLine("Vyberte vozidlo k odstranění zadáním jeho čísla:");
        try
        {
            idChoice = int.Parse(Console.ReadLine());
        }
        catch (Exception e)
        {
            Console.WriteLine("Neplatný vstup, zadejte číslo.");
            Console.WriteLine("\nStiskněte libovolnou klávesu pro návrat...");
            Console.ReadKey();
            return;
        }
        idChoice--;
        if (idChoice < 0 || idChoice >= allVehicles.Count)
        {
            Console.WriteLine("Neplatný výběr, zadejte číslo z nabídky.");
            Console.WriteLine("\nStiskněte libovolnou klávesu pro návrat...");
            Console.ReadKey();
            return;
        }

        try
        {
            vehicleLoader.remove(loggedInUser, allVehicles[idChoice]);
        }
        catch (Exception e)
        {
            Console.WriteLine($"Chyba při odstraňování vozidla: {e.Message}");
            Console.WriteLine("\nStiskněte libovolnou klávesu pro návrat...");
            Console.ReadKey();
            return;
        }
        Console.WriteLine("Vozidlo bylo odstraněno.");
        Console.WriteLine("\nStiskněte libovolnou klávesu pro návrat...");
        Console.ReadKey();
    }

    // Část vytvořena pomocí AI(gemini) prompt : "V aplikaci budu mit jeste autentizaci udelas mi tedy ui pro registraci a login ?" 
    private (string username, string password, DateOnly time) drawRegister()
    {
        DateOnly dateOfBirth;
        string username, password, confirmPassword, inputDate = "";
        Console.WriteLine();
        Console.ForegroundColor = ConsoleColor.White;
        Console.WriteLine("📝 REGISTRACE");
        Console.WriteLine("─────────────");
        Console.WriteLine();

        Console.ForegroundColor = ConsoleColor.Green;
        do
        {
            Console.Write("  Uživatelské jméno: ");
            username = Console.ReadLine();

            if (String.IsNullOrWhiteSpace(username))
            {
                Console.WriteLine("Uživatelské jméno nesmí být prázdné");
            }

            if (userLoader.doesUserExist(username))
            {
                Console.WriteLine("Uživatelské jméno již existuje, zvolte jiné.");
                username = "";
            }

        } while (String.IsNullOrWhiteSpace(username));

        do
        {
            Console.WriteLine("  Datum narození (dd.mm.rrrr): ");
            inputDate = Console.ReadLine();

            if (!DateOnly.TryParseExact(inputDate, "dd.MM.yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out dateOfBirth))
            {
                Console.WriteLine("Špatný formát data. Použij dd.MM.yyyy.");
            }

        } while (!DateOnly.TryParseExact(inputDate, "dd.MM.yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out dateOfBirth));

        do
        {
            Console.Write("  Heslo: ");
            password = Console.ReadLine();
            Console.Write("  Heslo znovu: ");
            confirmPassword = Console.ReadLine();

            if (password != confirmPassword)
            {
                Console.WriteLine("Hesla se musí shodovat");
            }
        } while (password != confirmPassword);

        return (username, password, dateOfBirth);
    }

    // Část vytvořena pomocí AI(gemini) prompt : "V aplikaci budu mit jeste autentizaci udelas mi tedy ui  pro registraci a login ?" 
    private (string? username, string? password, User? user) drawLogin()
    {
        User user;
        Console.WriteLine();
        Console.ForegroundColor = ConsoleColor.White;
        Console.WriteLine("🔐 PŘIHLÁŠENÍ");
        Console.WriteLine("─────────────");
        Console.WriteLine();

        Console.ForegroundColor = ConsoleColor.Green;
        Console.Write("  Uživatelské jméno: ");
        string username = Console.ReadLine();
        try
        {
            user = userLoader.getItemByName(username);
        }
        catch (KeyNotFoundException err)
        {
            Console.WriteLine(err.Message);
            return (null, null, null);
        }

        Console.Write("  Heslo: ");
        string password = Console.ReadLine();

        Console.ResetColor();

        return (username, password, user);
    }
}

