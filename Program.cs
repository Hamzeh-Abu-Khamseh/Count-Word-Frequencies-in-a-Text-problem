using System;



public class Program
{
    public static void Main()
    {
        string str = "hello world hello universe";
        Dictionary<string,int>wordCount = new Dictionary<string,int>();

        foreach(string word in str.Split(' '))
        {
            if(wordCount.ContainsKey(word))
            {
                wordCount[word]++;
            }
            else
            {
                wordCount[word] = 1;
            }
        }
        foreach(var pair in wordCount)
        {
            Console.WriteLine($"{pair.Key}: {pair.Value}");
        }

        
    }
}