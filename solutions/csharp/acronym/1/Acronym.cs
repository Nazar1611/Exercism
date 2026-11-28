using System;
using System.Text;

public static class Acronym
{
    public static string Abbreviate(string phrase)
    {
        var result = new StringBuilder();
        bool startOfWord = true;

        foreach (char ch in phrase)
        {
            if (char.IsLetter(ch))
            {
                if (startOfWord)
                {
                    result.Append(char.ToUpperInvariant(ch));
                    startOfWord = false;
                }
            }
            else if (ch == ' ' || ch == '-' || ch == '_')
            {
                startOfWord = true; // нове слово починається після роздільника
            }
            // інші символи (апостроф, кома, знак оклику тощо) пропускаємо,
            // не змінюючи стан, тому "It's" лишається одним словом
        }

        return result.ToString();
    }
}