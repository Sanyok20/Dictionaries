using System.Text;

namespace Dictionaries
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;
            Console.InputEncoding = Encoding.UTF8;

            var ukrEng = new Dictionary<string, List<string>>();
            var engUkr = new Dictionary<string, List<string>>();

            while (true)
            {
                Console.WriteLine("-------Program menu-------");
                Console.WriteLine("1 - create dictionary");
                Console.WriteLine("2 - add word or phrase in dictionary");
                Console.WriteLine("3 - remove word or phrase from dictionary");
                Console.WriteLine("4 - change word or phrase in dictionary");
                Console.WriteLine("5 - search word translation"); 
                Console.WriteLine("6 - export word to file"); 
                Console.WriteLine("7 - write ukrEng dictionary in file");
                Console.WriteLine("8 - write engUkr dictionary in file");
                Console.WriteLine("9 - read ukrEng dictionary from file");
                Console.WriteLine("10 - read engUkr dictionary from file");
                Console.Write("Your choice : ");
                int choice = int.Parse(Console.ReadLine()!);

                Console.Write("Enter dictionary type (ukrEng/engUkr) or '0' to go back: ");
                string typeChoice = Console.ReadLine()!;
                if (typeChoice == "0") 
                    continue;

                string wordPhrase = "";
                string translation = "";

                switch (choice)
                {
                    case 1:
                        switch (typeChoice)
                        {
                            case "ukrEng":
                                ukrEng["привіт"] = new List<string> { "hello" };
                                ukrEng["як справи?"] = new List<string> { "how are you?" };
                                ukrEng["як тебе звати?"] = new List<string> { "what is your name?" };
                                ukrEng["скільки тобі років?"] = new List<string> { "how old are you?" };
                                Console.WriteLine("ukrEng dictionary was created with default values");
                                break;
                            case "engUkr":
                                engUkr["hello"] = new List<string> { "привіт" };
                                engUkr["how are you?"] = new List<string> { "як справи?" };
                                engUkr["what is your name?"] = new List<string> { "як тебе звати?" };
                                engUkr["how old are you?"] = new List<string> { "скільки тобі років?" };
                                Console.WriteLine("engUkr dictionary was created with default values");
                                break;
                        }
                        break;

                    case 2:
                        switch (typeChoice)
                        {
                            case "ukrEng":
                                Console.Write("Enter what word or phrase you want to add : ");
                                wordPhrase = Console.ReadLine()!;
                                Console.Write("Enter what translation you want to add : ");
                                translation = Console.ReadLine()!;

                                if (ukrEng.ContainsKey(wordPhrase))
                                    ukrEng[wordPhrase].Add(translation);
                                else
                                    ukrEng[wordPhrase] = new List<string> { translation };
                                break;

                            case "engUkr":
                                Console.Write("Enter what word or phrase you want to add : ");
                                wordPhrase = Console.ReadLine()!;
                                Console.Write("Enter what translation you want to add : ");
                                translation = Console.ReadLine()!;

                                if (engUkr.ContainsKey(wordPhrase))
                                    engUkr[wordPhrase].Add(translation);
                                else
                                    engUkr[wordPhrase] = new List<string> { translation };
                                break;
                        }
                        break;

                    case 3:
                        switch (typeChoice)
                        {
                            case "ukrEng":
                                Console.Write("Enter what word or phrase you want to remove : ");
                                wordPhrase = Console.ReadLine()!;

                                if (ukrEng.ContainsKey(wordPhrase))
                                {
                                    Console.Write("Remove word and translation - 1, remove translation - 2");
                                    string delMode = Console.ReadLine()!;
                                    if (delMode == "1")
                                    {
                                        ukrEng.Remove(wordPhrase);
                                    }
                                    else
                                    {
                                        Console.Write("Enter translation to remove : ");
                                        translation = Console.ReadLine()!;
                                        if (ukrEng[wordPhrase].Count <= 1)
                                            Console.WriteLine("Can`t remove, because it`s a last translation");
                                        else
                                            ukrEng[wordPhrase].Remove(translation);
                                    }
                                }
                                break;

                            case "engUkr":
                                Console.Write("Enter what word or phrase you want to remove : ");
                                wordPhrase = Console.ReadLine()!;

                                if (engUkr.ContainsKey(wordPhrase))
                                {
                                    Console.Write("Remove word and translation - 1, remove translation - 2");
                                    string delMode = Console.ReadLine()!;
                                    if (delMode == "1")
                                    {
                                        engUkr.Remove(wordPhrase);
                                    }
                                    else
                                    {
                                        Console.Write("Enter translation to remove : ");
                                        translation = Console.ReadLine()!;
                                        if (engUkr[wordPhrase].Count <= 1)
                                            Console.WriteLine("Can`t remove, because it`s a last translation");
                                        else
                                            engUkr[wordPhrase].Remove(translation);
                                    }
                                }
                                break;
                        }
                        break;

                    case 4:
                        switch (typeChoice)
                        {
                            case "ukrEng":
                                Console.Write("Enter what word or phrase you want to change : ");
                                wordPhrase = Console.ReadLine()!;
                                if (ukrEng.ContainsKey(wordPhrase))
                                {
                                    Console.Write("Enter new translation for this word : ");
                                    translation = Console.ReadLine()!;
                                    ukrEng[wordPhrase][0] = translation;
                                }
                                break;

                            case "engUkr":
                                Console.Write("Enter what word or phrase you want to change : ");
                                wordPhrase = Console.ReadLine()!;
                                if (engUkr.ContainsKey(wordPhrase))
                                {
                                    Console.Write("Enter new translation for this word : ");
                                    translation = Console.ReadLine()!;
                                    engUkr[wordPhrase][0] = translation;
                                }
                                break;
                        }
                        break;

                    case 5: 
                        Console.Write("Enter word to search : ");
                        wordPhrase = Console.ReadLine()!;
                        if (typeChoice == "ukrEng" && ukrEng.ContainsKey(wordPhrase))
                            Console.WriteLine("Translations : " + string.Join(", ", ukrEng[wordPhrase]));
                        else if (typeChoice == "engUkr" && engUkr.ContainsKey(wordPhrase))
                            Console.WriteLine("Translations : " + string.Join(", ", engUkr[wordPhrase]));
                        else
                            Console.WriteLine("Word not found");
                        break;

                    case 6: 
                        Console.Write("Enter word to export : ");
                        wordPhrase = Console.ReadLine()!;
                        var currentDic = typeChoice == "ukrEng" ? ukrEng : engUkr;
                        if (currentDic.ContainsKey(wordPhrase))
                        {
                            string content = wordPhrase + " - " + string.Join(", ", currentDic[wordPhrase]);
                            File.WriteAllText($"{wordPhrase}_export.txt", content, Encoding.UTF8);
                            Console.WriteLine($"Word exported successfully to '{wordPhrase}_export.txt'");
                        }
                        break;

                    case 7: 
                        using (FileStream fs = new FileStream("ukrEng.txt", FileMode.Create, FileAccess.Write))
                        using (StreamWriter sw = new StreamWriter(fs, Encoding.UTF8))
                        {
                            foreach (var pair in ukrEng)
                                sw.WriteLine($"{pair.Key}:{string.Join(",", pair.Value)}");
                        }
                        Console.WriteLine("saved");
                        break;

                    case 8: 
                        using (FileStream fs = new FileStream("engUkr.txt", FileMode.Create, FileAccess.Write))
                        using (StreamWriter sw = new StreamWriter(fs, Encoding.UTF8))
                        {
                            foreach (var pair in engUkr)
                                sw.WriteLine($"{pair.Key}:{string.Join(",", pair.Value)}");
                        }
                        Console.WriteLine("saved");
                        break;

                    case 9: 
                        if (File.Exists("ukrEng.txt"))
                        {
                            ukrEng.Clear();
                            using (FileStream fs = new FileStream("ukrEng.txt", FileMode.Open, FileAccess.Read))
                            using (StreamReader sr = new StreamReader(fs, Encoding.UTF8))
                            {
                                string line;
                                while ((line = sr.ReadLine()!) != null)
                                {
                                    string[] parts = line.Split(':');
                                    ukrEng[parts[0]] = new List<string>(parts[1].Split(','));
                                    Console.WriteLine($"{parts[0]} -> {parts[1]}");
                                }
                            }
                        }
                        break;

                    case 10:
                        if (File.Exists("engUkr.txt"))
                        {
                            engUkr.Clear();
                            using (FileStream fs = new FileStream("engUkr.txt", FileMode.Open, FileAccess.Read))
                            using (StreamReader sr = new StreamReader(fs, Encoding.UTF8))
                            {
                                string line;
                                while ((line = sr.ReadLine()!) != null)
                                {
                                    string[] parts = line.Split(':');
                                    engUkr[parts[0]] = new List<string>(parts[1].Split(','));
                                    Console.WriteLine($"{parts[0]} -> {parts[1]}");
                                }
                            }
                        }
                        break;
                }
            }
        }
    }
}
