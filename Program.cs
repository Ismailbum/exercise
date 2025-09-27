int[] table = { 16, 5, 21, 3, 1 };
int b = 0;
for (int i = 0; i < 5; i++)
{
    for (int t = 0; t < 5; t++)
    {
        if (table[i] < table[t])
        {
            b = table[i];
            table[i] = table[t];
            table[t] = b;
        }
    }
}
for (int i = 0; i < 5; i++)
{
    Console.WriteLine(table[i]);
}