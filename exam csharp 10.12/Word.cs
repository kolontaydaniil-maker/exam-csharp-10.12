using System;
using System.Collections.Generic;

class Word
{
    public string Name;
    public List<string> Translations;

    public Word(string name)
    {
        Name = name;
        Translations = new List<string>();
    }

    public void AddTranslation(string translation)
    {
        Translations.Add(translation);
    }
}