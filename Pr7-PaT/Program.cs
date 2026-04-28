int result = Fibonacci(5);
Console.WriteLine(result);

///<summary> Цикл ведет отсчет от 2 до n (нужное число в последовательности Фибоначчи). 
///          Если n значение меньше 2, цикл никогда не выполняется. </summary>
///<param name="n"> Минимальное конечное число последовательности Фибоначи. 
///                 (Если число не попадает в последовательность Фибоначи, берется ближайшее после него) </param>
///<returns> Возвращает число последовательности Фибоначи равное n или ближайшее к n с большей стороны. </returns>
static int Fibonacci(int n)
{
    Console.WriteLine("The output is: ");
    int n1 = 0;
    int n2 = 1;
    int sum;

    for (int i = 2; i <= n; i++)
    {
        sum = n1 + n2;
        n1 = n2;
        n2 = sum;
    }

    return n == 0 ? n1 : n2;
}