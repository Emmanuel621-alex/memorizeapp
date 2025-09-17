using System;
using System.Collections.Generic;
using System.Linq;

/// <summary>
/// Program.cs
/// Exceeding requirements:
/// - Supports scripture library (selects random scripture from list).
/// - Hides only words that are still visible (no wasted picks).
/// - Allows user to choose difficulty (number of words hidden per step).
/// </summary>
class Program
{
    static void Main(string[] args)
    {
        // Scripture library (extendable)
        List<Scripture> scriptures = new List<Scripture>()
        {
            new Scripture(new Reference("John", 3, 16),
                "For God so loved the world, that he gave his only begotten Son, " +
                "that whosoever believeth in him should not perish, but have everlasting life."),
            
            new Scripture(new Reference("Proverbs", 3, 5, 6),
                "Trust in the Lord with all thine heart; and lean not unto thine own understanding. " +
                "In all thy ways acknowledge him, and he shall direct thy paths.")
        };

        // Pick a random scripture
        Random rand = new Random();
        Scripture scripture = scriptures[rand.Next(scriptures.Count)];

        Console.Write("Choose difficulty (1 = easy, 3 = medium, 5 = hard): ");
        int difficulty = int.TryParse(Console.ReadLine(), out int d) ? d : 3;

        while (!scripture.AllHidden())
        {
            Console.Clear();
            scripture.Display();
            Console.WriteLine("\nPress <Enter> to hide more words or type 'quit' to exit.");
            string input = Console.ReadLine();

            if (input?.ToLower() == "quit") break;

            scripture.HideRandomWords(difficulty); // hide based on difficulty
        }

        Console.Clear();
        scripture.Display();
        Console.WriteLine("\nAll words hidden! Program finished.");
    }
}

/// <summary>
/// Represents a scripture reference (Book, Chapter, Verse or range).
/// </summary>
class Reference
{
    private string _book;
    private int _chapter;
    private int _verseStart;
    private int _verseEnd;

    // Single verse constructor
    public Reference(string book, int chapter, int verse)
    {
        _book = book;
        _chapter = chapter;
        _verseStart = verse;
        _verseEnd = verse;
    }

    // Verse range constructor
    public Reference(string book, int chapter, int verseStart, int verseEnd)
    {
        _book = book;
        _chapter = chapter;
        _verseStart = verseStart;
        _verseEnd = verseEnd;
    }

    public override string ToString()
    {
        return _verseStart == _verseEnd
            ? $"{_book} {_chapter}:{_verseStart}"
            : $"{_book} {_chapter}:{_verseStart}-{_verseEnd}";
    }
}

/// <summary>
/// Represents a single word in the scripture.
/// </summary>
class Word
{
    private string _text;
    private bool _hidden;

    public Word(string text)
    {
        _text = text;
        _hidden = false;
    }

    public bool IsHidden() => _hidden;

    public void Hide() => _hidden = true;

    public string GetDisplayText()
    {
        return _hidden ? new string('_', _text.Length) : _text;
    }
}

/// <summary>
/// Represents a scripture (reference + text).
/// </summary>
class Scripture
{
    private Reference _reference;
    private List<Word> _words;

    public Scripture(Reference reference, string text)
    {
        _reference = reference;
        _words = text.Split(' ')
                     .Select(w => new Word(w))
                     .ToList();
    }

    public void Display()
    {
        Console.WriteLine(_reference.ToString());
        Console.WriteLine(string.Join(" ", _words.Select(w => w.GetDisplayText())));
    }

    public void HideRandomWords(int count)
    {
        Random rand = new Random();
        var visibleWords = _words.Where(w => !w.IsHidden()).ToList();

        if (visibleWords.Count == 0) return;

        for (int i = 0; i < count && visibleWords.Count > 0; i++)
        {
            int index = rand.Next(visibleWords.Count);
            visibleWords[index].Hide();
            visibleWords.RemoveAt(index);
        }
    }

    public bool AllHidden()
    {
        return _words.All(w => w.IsHidden());
    }
}
