using System.Security.Cryptography;
using System.Text;

namespace SemestralniProjekt.Security;

public class PasswordHashManager
{
    private HashAlgorithm hashAlgorithm;
    public PasswordHashManager(HashAlgorithm hashAlgorithm)
    {
        this.hashAlgorithm = hashAlgorithm ?? throw new ArgumentNullException("Vyberte hashovaci algoritmus");
    }
    public string hashPassword(string password)
    {
        if (String.IsNullOrWhiteSpace(password))
        {
            throw new ArgumentNullException("Heslo nemsmí být prázdné");
        }
        byte[] bytes = hashAlgorithm.ComputeHash(Encoding.UTF8.GetBytes(password));
        StringBuilder builder = new StringBuilder();
        for (int i = 0; i < bytes.Length; i++)
        {
            builder.Append(bytes[i].ToString("x2"));
        }
        return builder.ToString();
    }

    public bool verifyPassword(string password, string hash)
    {
        if (String.IsNullOrWhiteSpace(password) || String.IsNullOrWhiteSpace(hash))
        {
            return false;
        }
        string hashedPassword = hashPassword(password);
        return String.Equals(hashedPassword, hash);
    }
}
