using System.Text;

class program
{
    public static void Main(string[] args)
    {
        Console.WriteLine(dup("abca")); //output abc
    }
    public static string dup(string s)
    {
        int length=s.Length-1;
        Dictionary<char, int> map = new Dictionary<char, int>();
        StringBuilder sb = new StringBuilder();
        for (int i = 0; i <= length; i++)
        {
           if(!map.ContainsKey(s[i]))
            {
                map[s[i]] = i;
                sb.Append(s[i]);
            }
        }
        return sb.ToString();

    }
}