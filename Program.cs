using System;

class Program
{
    static void Main()
    {
        Console.Write("Enter ransom note: ");
        string ransomNote = Console.ReadLine();

        Console.Write("Enter magazine: ");
        string magazine = Console.ReadLine();

        bool canConstruct = CanConstruct(ransomNote, magazine);

        Console.WriteLine("Can construct: " + canConstruct);
    }

    static bool CanConstruct(string ransomNote, string magazine)
    {
        //Converting strings to character arrays
        char[] ransomChars = ransomNote.ToCharArray();
        char[] magazineChars = magazine.ToCharArray();

        //Loop ransom note characters
        for (int i = 0; i < ransomChars.Length; i++)
        {
            bool found = false;

            //Checking
            for (int j = 0; j < magazineChars.Length; j++)
            {
                if (ransomChars[i] == magazineChars[j])
                {
                    // Mark this letter as used
                    magazineChars[j] = '#';
                    found = true;
                    break;
                }
            }

            //not found, return false
            if (!found)
            {
                return false;
            }
        }

        //If all ransom note letters were matched
        return true;
    }
}