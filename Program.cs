/*
Word Reversal Challenge
Splits a sentence into individual words, reverses the letters in each word,
and reconstructs the sentence with reversed words in their original positions.
Demonstrates: Split(), ToCharArray(), Array.Reverse(), and String.Join()
 */

string pangram = "The quick brown fox jumps over the lazy dog";
string[] substrings = pangram.Split(" ");

for (int i = 0; i < substrings.Length; i++)
{
    string currentWord = substrings[i];
    char[] chared = currentWord.ToCharArray();
    Array.Reverse(chared);
    substrings[i] = new string(chared);
}
string result = String.Join(" ", substrings);
Console.WriteLine(result);