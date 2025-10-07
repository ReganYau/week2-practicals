using System.Security.Cryptography.X509Certificates;
Main();
void Main()
{
    Console.WriteLine("1. Count words");
    Console.WriteLine("2. Encrypt text (Caesar cipher)");
    Console.WriteLine("3. Decrypt text");
    Console.WriteLine("0. Exit");


    int choice;
    do
    {
        Console.Write("\nEnter your choice");
        if (int.TryParse(Console.ReadLine(), out choice))
        {
            switch (choice)
            {
                case 1:
                    CountWords();
                    break;
                case 2:
                    Encrypt();
                    break;
                case 3:
                    Decrypt();
                    break;
                case 0:
                    Console.WriteLine("Gopodbye");
                    break;
                default:
                    Console.WriteLine("Please choose 0-3.");
                    break;
            }
        }
        else
        {
            Console.WriteLine("Please enter a number.");
            choice = -1;
        }

        if (choice != 0)
        {
            Console.WriteLine("\nPress Enter to return to the menu");
            Console.WriteLine("1. Count words");
            Console.WriteLine("2. Encrypt text");
            Console.WriteLine("3. Decrypt text");
            Console.WriteLine("0. Exit");
        }

    } while (choice != 0);
}

void CountWords()
{
    Console.WriteLine("\nEnter a string");
    string input = Console.ReadLine();

    string[] words = input.Split(new char[] { '' }, StringSplitOptions.RemoveEmptyEntries);
    Console.WriteLine($"\nThe sentence you inputted is: {input}");
    Console.WriteLine($"Number of words = {words.Length}");
}

void Encrypt()
{
    Console.Write("\nEnter a string: ");
    string input = Console.ReadLine();

    Console.Write("Enter number or rotations: ");
    if (int.TryParse(Console.ReadLine(), out int rotations))
    {
        string encrypted = EncryptText(input, rotations);
        Console.WriteLine($"\nThe sentence you inputted is: {input}");
        Console.WriteLine($"The encrypted sentence is now: {encrypted}");
    }
    else
    {
        Console.WriteLine("Invalid number entered.");
    }
}

void Decrypt()
{
    Console.Write("\nEnter a string to decrypt: ");
    string input = Console.ReadLine();

    Console.Write("Enter number or rotations: ");
    if (int.TryParse(Console.ReadLine(), out int rotations))
    {
        string decrypted = DecryptText(input, rotations);
        Console.WriteLine($"\nThe sentence you inputted is: {input}");
        Console.WriteLine($"The encrypted sentence is now: {decrypted}");
    }
    else
    {
        Console.WriteLine("Invalid number entered.");
    }
}

string EncryptText(string text, int k)
{
    char[] buffer = text.ToCharArray();
    for (int i = 0; i < buffer.Length; i++)
    {
        char letter = buffer[i];

        if (char.IsLetter(letter))
        {
            char offset = char.IsUpper(letter) ? 'A' : 'a';
            letter = (char)(((letter + k - offset) % 26) + offset);
        }

        buffer[i] = letter;
    }

    return new string(buffer);
}

string DecryptText(string text, int k)
{
    char[] buffer = text.ToCharArray();

    for(int i = 0;i < buffer.Length;i++)
    {
        char letter = buffer[i];

        if (char.IsLetter(letter))
        {
            char offset = char.IsUpper(letter) ? 'A' : 'a';
            letter = (char)(((letter - k - offset + 26) % 26) + offset);
        }

        buffer[i] = letter;
    }
    return new string(buffer);
}