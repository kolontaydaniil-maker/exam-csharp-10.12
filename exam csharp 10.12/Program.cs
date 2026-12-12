using System;
using System.Collections.Generic;
using System.IO;

class Program
{
    static List<Dictionary> dictionaries = new List<Dictionary>();

    static void Main()
    {
        LoadDictionaries();

        while (true)
        {
            Console.WriteLine("\n========== СЛОВАРИ ==========");
            Console.WriteLine("1. Создать словарь");
            Console.WriteLine("2. Выбрать словарь");
            Console.WriteLine("3. Показать все словари");
            Console.WriteLine("4. Выход");
            Console.Write("Выберите действие: ");

            string choice = Console.ReadLine();

            switch (choice)
            {
                case "1":
                    CreateDictionary();
                    break;

                case "2":
                    SelectDictionary();
                    break;

                case "3":
                    ShowDictionaries();
                    break;

                case "4":
                    SaveDictionaries();
                    return;

                default:
                    Console.WriteLine("Неверный выбор.");
                    break;
            }
        }
    }

    static void CreateDictionary()
    {
        Console.Write("Введите название словаря: ");
        string name = Console.ReadLine();

        foreach (Dictionary dictionary in dictionaries)
        {
            if (dictionary.Name.ToLower() == name.ToLower())
            {
                Console.WriteLine("Такой словарь уже существует.");
                return;
            }
        }

        Dictionary newDictionary = new Dictionary(name);

        newDictionary.Load();

        dictionaries.Add(newDictionary);

        Console.WriteLine("Словарь создан.");
    }

    static void SelectDictionary()
    {
        if (dictionaries.Count == 0)
        {
            Console.WriteLine("Сначала создайте словарь.");
            return;
        }

        ShowDictionaries();

        Console.Write("Введите номер словаря: ");

        int number;

        if (!int.TryParse(Console.ReadLine(), out number))
        {
            Console.WriteLine("Неверный номер.");
            return;
        }

        if (number < 1 || number > dictionaries.Count)
        {
            Console.WriteLine("Неверный номер.");
            return;
        }

        Dictionary dictionary = dictionaries[number - 1];

        DictionaryMenu(dictionary);
    }

    static void ShowDictionaries()
    {
        if (dictionaries.Count == 0)
        {
            Console.WriteLine("Словарей пока нет.");
            return;
        }

        Console.WriteLine("\nСписок словарей:");

        for (int i = 0; i < dictionaries.Count; i++)
        {
            Console.WriteLine((i + 1) + ". " + dictionaries[i].Name);
        }
    }

    static void DictionaryMenu(Dictionary dictionary)
    {
        while (true)
        {
            Console.WriteLine("\n========== " + dictionary.Name + " ==========");
            Console.WriteLine("1. Добавить слово и перевод");
            Console.WriteLine("2. Заменить слово");
            Console.WriteLine("3. Заменить перевод");
            Console.WriteLine("4. Удалить слово");
            Console.WriteLine("5. Удалить перевод");
            Console.WriteLine("6. Найти перевод");
            Console.WriteLine("7. Экспортировать слово");
            Console.WriteLine("8. Показать все слова");
            Console.WriteLine("9. Назад");
            Console.Write("Выберите действие: ");

            string choice = Console.ReadLine();

            switch (choice)
            {
                case "1":
                    Console.Write("Введите слово: ");
                    string name = Console.ReadLine();

                    Console.Write("Введите перевод: ");
                    string translation = Console.ReadLine();

                    dictionary.AddWord(name, translation);
                    break;

                case "2":
                    Console.Write("Введите старое слово: ");
                    string oldName = Console.ReadLine();

                    Console.Write("Введите новое слово: ");
                    string newName = Console.ReadLine();

                    dictionary.ReplaceWord(oldName, newName);
                    break;

                case "3":
                    Console.Write("Введите слово: ");
                    string wordName = Console.ReadLine();

                    dictionary.SearchWord(wordName);

                    Console.Write("Номер перевода: ");
                    int replaceNumber;

                    if (int.TryParse(Console.ReadLine(), out replaceNumber))
                    {
                        Console.Write("Введите новый перевод: ");
                        string newTranslation = Console.ReadLine();

                        dictionary.ReplaceTranslation(
                            wordName,
                            replaceNumber,
                            newTranslation
                        );
                    }
                    break;

                case "4":
                    Console.Write("Введите слово: ");
                    string deleteName = Console.ReadLine();

                    dictionary.DeleteWord(deleteName);
                    break;

                case "5":
                    Console.Write("Введите слово: ");
                    string deleteWord = Console.ReadLine();

                    dictionary.SearchWord(deleteWord);

                    Console.Write("Номер перевода: ");
                    int deleteNumber;

                    if (int.TryParse(Console.ReadLine(), out deleteNumber))
                    {
                        dictionary.DeleteTranslation(deleteWord, deleteNumber);
                    }
                    break;

                case "6":
                    Console.Write("Введите слово для поиска: ");
                    string searchName = Console.ReadLine();

                    dictionary.SearchWord(searchName);
                    break;

                case "7":
                    Console.Write("Введите слово для экспорта: ");
                    string exportName = Console.ReadLine();

                    dictionary.ExportWord(exportName);
                    break;

                case "8":
                    dictionary.ShowWords();
                    break;

                case "9":
                    dictionary.Save();
                    return;

                default:
                    Console.WriteLine("Неверный выбор.");
                    break;
            }
        }
    }

    static void SaveDictionaries()
    {
        foreach (Dictionary dictionary in dictionaries)
        {
            dictionary.Save();
        }

        Console.WriteLine("Все словари сохранены.");
    }

    static void LoadDictionaries()
    {
        string[] files = Directory.GetFiles(".", "*.txt");

        foreach (string file in files)
        {
            string name = Path.GetFileNameWithoutExtension(file);

            if (name.StartsWith("Export_"))
            {
                continue;
            }

            Dictionary dictionary = new Dictionary(name);

            dictionary.Load();

            dictionaries.Add(dictionary);
        }
    }
}
