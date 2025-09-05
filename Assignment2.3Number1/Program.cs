/* Write a console application to persist data to a text file. 
 * 1. Accept user input for:
 * userId
 * firstName
 * lastName
 * age
 * address (as String)
 * 
 * Save or append to a file and prompt for next choice. 
 * 
 * 2. Read the file and print list of user info to console.
 * 
 * 3. Exit
 */



using System;
using System.IO;


    

 string filePath = "users.txt";

 bool running = true;

 while (running)
 {
        Console.WriteLine("\n--- Menu ---");
        Console.WriteLine("1. Add New User");
        Console.WriteLine("2. View All Users");
        Console.WriteLine("3. Exit");
        Console.Write("Enter your choice: ");
        string choice = Console.ReadLine();

        switch (choice)
        {
            case "1":
                AddUser();
                break;

            case "2":
                ViewUsers();
                break;

            case "3":
                running = false;
                Console.WriteLine("Goodbye!");
                break;

            default:
                Console.WriteLine("Invalid choice, try again.");
                break;
        }
 }
    

    void AddUser()
    {
    Console.Write("Enter User ID: ");
    string userId = Console.ReadLine();

    Console.Write("Enter First Name: ");
    string firstName = Console.ReadLine();

    Console.Write("Enter Last Name: ");
    string lastName = Console.ReadLine();

    Console.Write("Enter Age: ");
    string age = Console.ReadLine();

    Console.Write("Enter Address: ");
    string address = Console.ReadLine();

    string userData = $"{userId},{firstName},{lastName},{age},{address}";


    File.AppendAllText(filePath, userData + Environment.NewLine);
    Console.WriteLine("User data saved successfully.");
    }

    void ViewUsers()
    {

        if (File.Exists(filePath))
        {
            string[] lines = File.ReadAllLines(filePath);

            Console.WriteLine("\n--- User List ---");
            foreach (string line in lines)
            {
                string[] parts = line.Split(',');

                if (parts.Length == 5)
                {
                    Console.WriteLine($"User ID: {parts[0]}");
                    Console.WriteLine($"First Name: {parts[1]}");
                    Console.WriteLine($"Last Name: {parts[2]}");
                    Console.WriteLine($"Age: {parts[3]}");
                    Console.WriteLine($"Address: {parts[4]}");
                    Console.WriteLine("------------------------");
                }
                else
                {
                    Console.WriteLine("Invalid record found in file.");
                }
            }
        }
        else
        {
            Console.WriteLine("No users found. File does not exist.");
        }
    }
        
    

