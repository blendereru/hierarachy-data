1st Task
```csharp
using System;

public class HelloWorld
{
    public static void Main(string[] args)
    {
        string a = Console.ReadLine();
        string b = Console.ReadLine();

        Console.WriteLine(Sum(a, b));
    }

    public static string Sum(string a, string b)
    {
        int max = Math.Max(a.Length, b.Length);

        char[] arr = new char[max + 1];
        char[] first = new char[max];
        char[] second = new char[max];

        for (int i = 0; i < max; i++)
        {
            first[i] = (i < max - a.Length) ? '0' : a[i - (max - a.Length)];
        }
        
        for (int i = 0; i < max; i++)
        {
            second[i] = (i < max - b.Length) ? '0' : b[i - (max - b.Length)];
        }
        
        int carry = 0;

        for (int i = max; i > 0; i--)
        {
            int d1 = first[i - 1] - '0';
            int d2 = second[i - 1] - '0';

            int sum = d1 + d2 + carry;
            arr[i] = (char)((sum % 10) + '0');
            carry = sum / 10;
        }

        if (carry > 0) {
            arr[0] = (char)(carry + '0');
        }
        else {
            return new string(arr, 1, max);
        }

        return new string(arr);
    }
}
```