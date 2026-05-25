Console.OutputEncoding = System.Text.Encoding.UTF8;
string s = "Програма для заміни літер у рядку";
char letter = 'р';

int i = 0;
while (i < s.Length)
{
    if (s[i] == letter)
    {
        s = s.Remove(i, 1).Insert(i, "???");
        i += 3;
    }
    else
    {
        i++;
    }
}
Console.WriteLine(s);