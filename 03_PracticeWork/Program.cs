//First Task
using System.Text;

string Row = Console.ReadLine();
int pos = int.Parse(Console.ReadLine());
string RowToInsert = Console.ReadLine();
string NewRow = Row.Insert(pos, RowToInsert);
Console.WriteLine(NewRow);
//Second Task
string Row1 = Console.ReadLine();
string Row1Reverse = new string(Row1.Reverse().ToArray());
if (Row1 == Row1Reverse)
{
    Console.WriteLine("Palindrome");
}
else
{
    Console.WriteLine("Not Palindrome");
}
//Third Task
string Row3 = "Helsadl";
int Row3Count = Row3.Length;
int CountSmall = 0;
int CountBig = 0;
foreach (var item in Row3)
{
    if (char.IsLower(item))
    {
        CountSmall++;
    }
    else if (char.IsUpper(item))
    {
        CountBig++;
    }
}
Console.WriteLine($"Count small: {((double)CountSmall / Row3Count) * 100:f2}%");
Console.WriteLine($"Count big: {((double)CountBig / Row3Count) * 100:f2}%");
//Fourth Task
string[] words = { "car", "program", "code", "language", "sun" };
int len = 5;

for (int i = 0; i < words.Length; i++)
{
    if (words[i].Length == len && len >= 3)
    {
        string newWord = "";

        for (int j = 0; j < len - 3; j++)
        {
            newWord += words[i][j];
        }

        words[i] = newWord + "$$$";
    }
}

Console.WriteLine(string.Join(", ", words));
//Fiveth Task
string text4 = "How are you today";
int wordNum = 3;
string[] words2 = text4.Split(" ");

if (wordNum >= 1 && wordNum <= words2.Length)
{
    string target = words2[wordNum - 1];
    Console.WriteLine(target[0]);
}
//Sixth Task
string text5 = "   Hello    how   are    you   ";
string[] words3 = text5.Split(" ", StringSplitOptions.RemoveEmptyEntries);
string res = string.Join("*", words3);
Console.WriteLine(res);
//Seventh Task
StringBuilder sb = new StringBuilder();
string word1 = "";

while (true)
{
    word1 = Console.ReadLine();
    sb.Append(word1);

    if (word1[word1.Length - 1] == '.')
        break;

    sb.Append(", ");
}

Console.WriteLine(sb);