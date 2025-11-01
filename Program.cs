class Program
{
    static void Main()
    {
        int[] precios = { 250, 120, 75, 300, 100, 180, 90, 220 };

        for (int i = 0; i < precios.Length - 1; i++)
        {
            int minIndex = i;
            for (int j = i + 1; j < precios.Length; j++)
                if (precios[j] < precios[minIndex]) minIndex = j;

            Console.WriteLine($"Iteración {i}: minIndex = {minIndex}");

            int temp = precios[i];
            precios[i] = precios[minIndex];
            precios[minIndex] = temp;
        }

        Console.WriteLine("Orden ascendente:");
        Console.WriteLine(string.Join(", ", precios));
    }
}