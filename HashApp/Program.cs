using System;
using System.Text;
using System.Security.Cryptography;

namespace demoEncryption
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Enter password: ");
            string password = Console.ReadLine();

            string hashed = Hashpassword(password);

            Console.WriteLine("Hashed Password: " + hashed);
        }

        public static string Hashpassword(string password)
        {
            using (SHA256 sha1 = SHA256.Create())
            {
                var bytes = Encoding.UTF8.GetBytes(password);
                var hash = sha1.ComputeHash(bytes);
                return Convert.ToBase64String(hash);
            }
        }
    }
}