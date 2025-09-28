// Створіть окремий статичний клас. До нього треба додати рекурсивну функцію для обчислення числа Фібоначчі певного порядку.
// Метод приймає номер числа і повертає число Фібоначчі вказаного номеру. Вважати першим числом послідовності 0, другим — 1.

static int FibonacciNumber(int n)
{
    if (n == 1) return 0;

    if (n == 2) return 1;

    return FibonacciNumber(n - 1) + FibonacciNumber(n - 2);   
}

Console.WriteLine(FibonacciNumber(11));