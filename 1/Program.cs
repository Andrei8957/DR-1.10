// See https://aka.ms/new-console-template for more information
Console.Write("daj chislata na edin red - ");
int[] numbers = Console.ReadLine().Split(' ').Select(int.Parse).ToArray();
int min = numbers[0];
for (int i = 0; i < numbers.Length; i++)
{
    if (numbers[i] < min)
    {
        min = numbers[i];
    }
}
Console.WriteLine($"nai-malkoto chislo e {min}");

