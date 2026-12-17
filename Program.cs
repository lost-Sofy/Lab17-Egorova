int[] scores = { 60, 80, 40, 80, 90 };
int sum = 0;

foreach (int score in scores)
{
    sum += score;
}

Console.WriteLine(SumArray(scores));
Console.WriteLine(SumArray(new int[] { 5, -2, 7 }));

int SumArray(int[] numbers)
{
    int sum = 0;

    foreach (int number in numbers)
    {
        sum += number;
    }

    return sum;
}

/* 4. Подсчёт элементов по условию */
Console.WriteLine();
Console.WriteLine(CountAtLeast(scores, 50));
Console.WriteLine(CountAtLeast(new int[] { 40, 50, 80 }, 50));

int CountAtLeast(int[] numbers, int limit)
{
    int count = 0;

    foreach (int number in numbers)
    {
        if (number >= limit)
        {
            count++;
        }
    }

    return count;
}

/* 5. Минимум и максимум */
Console.WriteLine();
Console.WriteLine(FindMax(scores));
Console.WriteLine(FindMin(scores));


int FindMax(int[] numbers)
{
    int max = numbers[0];

    for (int i = 1; i < numbers.Length; i++)
    {
        if (numbers[i] > max)
        {
            max = numbers[i];
        }
    }

    return max;
}

int FindMin(int[] numbers)
{
    int min = numbers[0];

    for (int i = 1; i < numbers.Length; i++)
    {
        if (min > numbers[i])
        {
            min = numbers[i];
        }
    }

    return min;
}

/* */
Console.WriteLine();
