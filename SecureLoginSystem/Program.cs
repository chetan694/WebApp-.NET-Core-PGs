using System;
using System.Collections.Generic;
using System.IO;
using System.Security.Cryptography;
using System.Text;

class Program
{
    static Dictionary<string, (string Hash, string Role)> users = new Dictionary<string, (string, string)>();
    static string logFile = "log.txt";

    static void Main()
    {
        while (true)
        {
            Console.WriteLine("1. Register");
            Console.WriteLine("2. Login");
            Console.WriteLine("3. Exit");
            var choice = Console.ReadLine();

            try
            {
                if (choice == "1") Register();
                else if (choice == "2") Login();
                else if (choice == "3") break;
                else Console.WriteLine("Invalid choice");
            }
            catch (Exception ex)
            {
                Log("ERROR: " + ex.Message);
                Console.WriteLine("Something went wrong");
            }
        }
    }

    static void Register()
    {
        Console.Write("Username: ");
        var username = Console.ReadLine();

        if (users.ContainsKey(username))
        {
            Console.WriteLine("User already exists");
            return;
        }

        Console.Write("Password: ");
        var password = Console.ReadLine();

        Console.Write("Role (Admin/User): ");
        var role = Console.ReadLine();

        var hash = HashPassword(password);
        users[username] = (hash, role);

        Log("User registered: " + username);
        Console.WriteLine("Registration successful");
    }

    static void Login()
    {
        Console.Write("Username: ");
        var username = Console.ReadLine();

        Console.Write("Password: ");
        var password = Console.ReadLine();

        if (!users.ContainsKey(username))
        {
            Console.WriteLine("User not found");
            Log("Login failed for: " + username);
            return;
        }

        var storedHash = users[username].Hash;

        if (VerifyPassword(password, storedHash))
        {
            Console.WriteLine("Login successful");
            Log("Login success: " + username);

            var role = users[username].Role;
            RoleAccess(role);
        }
        else
        {
            Console.WriteLine("Invalid password");
            Log("Invalid password for: " + username);
        }
    }

    static void RoleAccess(string role)
    {
        if (role.ToLower() == "admin")
        {
            Console.WriteLine("Admin Access Granted");
        }
        else
        {
            Console.WriteLine("User Access Granted");
        }
    }

    static string HashPassword(string password)
    {
        using (SHA256 sha = SHA256.Create())
        {
            var bytes = Encoding.UTF8.GetBytes(password);
            var hash = sha.ComputeHash(bytes);
            return Convert.ToBase64String(hash);
        }
    }

    static bool VerifyPassword(string input, string storedHash)
    {
        var hashOfInput = HashPassword(input);
        return hashOfInput == storedHash;
    }

    static void Log(string message)
    {
        File.AppendAllText(logFile, DateTime.Now + " - " + message + Environment.NewLine);
    }
}