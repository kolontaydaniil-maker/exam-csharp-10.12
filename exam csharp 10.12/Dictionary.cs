using System;
using System.Collections.Generic;
using System.IO;

class Dictionary
{
    public string Name;
    public List<Word> Words;

    public Dictionary(string name)
    {
        Name = name;
        Words = new List<Word>();
    }

    public void AddWord(string name, string translation)
    {
        Word word = FindWord(name);

        if (word == null)
        {
            word = new Word(name);
            Words.Add(word);
        }

        word.AddTranslation(translation);
    }

    public Word FindWord(string name)
    {
        foreach (Word word in Words)
        {
            if (word.Name.ToLower() == name.ToLower())
            {
                return word;
            }
        }

        return null;
    }

    public void ShowWords()
    {
        if (Words.Count == 0)
        {
            Console.WriteLine("Словарь пуст.");
            return;
        }

        foreach (Word word in Words)
        {
            Console.WriteLine("\n" + word.Name + ":");

            for (int i = 0; i < word.Translations.Count; i++)
            {
                Console.WriteLine((i + 1) + ". " + word.Translations[i]);
            }
        }
    }

    public void ReplaceWord(string oldName, string newName)
    {
        Word word = FindWord(oldName);

        if (word == null)
        {
            Console.WriteLine("Слово не найдено.");
            return;
        }

        word.Name = newName;
        Console.WriteLine("Слово заменено.");
    }

    public void ReplaceTranslation(string name, int number, string newTranslation)
    {
        Word word = FindWord(name);

        if (word == null || number < 1 || number > word.Translations.Count)
        {
            Console.WriteLine("Неверные данные.");
            return;
        }

        word.Translations[number - 1] = newTranslation;

        Console.WriteLine("Перевод заменён.");
    }

    public void DeleteWord(string name)
    {
        Word word = FindWord(name);

        if (word == null)
        {
            Console.WriteLine("Слово не найдено.");
            return;
        }

        Words.Remove(word);

        Console.WriteLine("Слово удалено.");
    }

    public void DeleteTranslation(string name, int number)
    {
        Word word = FindWord(name);

        if (word == null)
        {
            Console.WriteLine("Слово не найдено.");
            return;
        }

        if (word.Translations.Count <= 1)
        {
            Console.WriteLine("Нельзя удалить последний перевод.");
            return;
        }

        if (number < 1 || number > word.Translations.Count)
        {
            Console.WriteLine("Неверный номер перевода.");
            return;
        }

        word.Translations.RemoveAt(number - 1);

        Console.WriteLine("Перевод удалён.");
    }

    public void SearchWord(string name)
    {
        Word word = FindWord(name);

        if (word == null)
        {
            Console.WriteLine("Слово не найдено.");
            return;
        }

        Console.WriteLine("\nПереводы слова " + word.Name + ":");

        foreach (string translation in word.Translations)
        {
            Console.WriteLine("- " + translation);
        }
    }

    public void ExportWord(string name)
    {
        Word word = FindWord(name);

        if (word == null)
        {
            Console.WriteLine("Слово не найдено.");
            return;
        }

        string fileName = "Export_" + name + ".txt";

        using (StreamWriter writer = new StreamWriter(fileName))
        {
            writer.WriteLine("Слово: " + word.Name);
            writer.WriteLine("Переводы:");

            foreach (string translation in word.Translations)
            {
                writer.WriteLine("- " + translation);
            }
        }

        Console.WriteLine("Данные экспортированы в файл " + fileName);
    }

    public void Save()
    {
        using (StreamWriter writer = new StreamWriter(Name + ".txt"))
        {
            foreach (Word word in Words)
            {
                writer.WriteLine(word.Name);

                foreach (string translation in word.Translations)
                {
                    writer.WriteLine(translation);
                }

                writer.WriteLine("#");
            }
        }
    }

    public void Load()
    {
        string fileName = Name + ".txt";

        if (!File.Exists(fileName))
        {
            return;
        }

        string[] lines = File.ReadAllLines(fileName);

        Word word = null;

        foreach (string line in lines)
        {
            if (line == "#")
            {
                word = null;
            }
            else if (word == null)
            {
                word = new Word(line);
                Words.Add(word);
            }
            else
            {
                word.AddTranslation(line);
            }
        }
    }
}
