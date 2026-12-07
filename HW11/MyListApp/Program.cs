class Program
{
    static void Main()
    {
        MyList<int> numbers = new MyList<int>();
        for (int i = 1; i <= 5; i++)
        {
            numbers.Add(i);
        }

        Console.WriteLine($"Size: {numbers.Size}, Capacity: {numbers.Capacity}");

        numbers.Erase(1);
        numbers[0] = 10;
        numbers.Capacity = numbers.Size;

        for (int i = 0; i < numbers.Size; i++)
        {
            Console.WriteLine(numbers[i]);
        }
        Console.WriteLine($"Size: {numbers.Size}, Capacity: {numbers.Capacity}");

        MyList<string> words = new MyList<string>(0);
        words.Add("привет");
        words.Add("мир");
        words.Erase(0);
        Console.WriteLine(words[0]);
    }
}
