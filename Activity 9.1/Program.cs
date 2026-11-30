class Program
{
    static void Main()
    {
        Dictionary<string, string> translator = new Dictionary<string, string>()
        {
            {"Hello", "Kablaaw"},
            {"Good morning", "Naimbag nga bigat"},
            {"Good afternoon", "Naimbag nga aldaw"},
            {"Good evening", "Naimbag nga rabii"},
            {"Thank you", "Agyamannak"},
            {"Yes", "Wen"},
            {"No", "Haan"},
            {"Water", "Danum"},
            {"Food", "Makan"},
            {"Friend", "Gayyem"}
        };

        string choice;

        do
        {
            Console.Clear();
            Console.WriteLine("AVAILABLE WORDS:");
            foreach (var word in translator)
            {
                Console.WriteLine("- " + word.Key);
            }

            Console.Write("\nEnter the English word to translate: ");
            string input = Console.ReadLine();

            if (translator.ContainsKey(input))
            {
                Console.WriteLine("\nTranslation: " + translator[input]);
            }
            else
            {
                Console.WriteLine("\nWord not found in the dictionary.");
            }

            Console.Write("\nDo you want to translate another word? (Y/N): ");
            choice = Console.ReadLine().ToUpper();

        } while (choice == "Y");

        Console.WriteLine("\nProgram ended.");
    }
}
