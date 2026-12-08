// 1
int[] numbers = { 5, 4, 6 };
long[] factorials = new long[numbers.Length];

for (int i = 0; i < numbers.Length; i++)
{
    long fact = 1;
    for (int j = 1; j <= numbers[i]; j++)
    {
        fact = fact * j;
    }
    factorials[i] = fact;
}

Console.Write("Netice: ");
for (int i = 0; i < factorials.Length; i++)
{
    Console.Write(factorials[i] + " ");
}
Console.WriteLine();


/. 2
int[] numbers = { 7, 12, 5, 8 };

int minIndex = 0;
for (int i = 1; i < numbers.Length; i++)
{
    if (numbers[i] < numbers[minIndex])
    {
        minIndex = i;
    }
}

int[] result = new int[numbers.Length - 1];
int k = 0;
for (int i = 0; i < numbers.Length; i++)
{
    if (i != minIndex)
    {
        result[k] = numbers[i];
        k++;
    }
}

Console.Write("Netice: ");
for (int i = 0; i < result.Length; i++)
{
    Console.Write(result[i] + " ");
}
Console.WriteLine();


// 3
Console.Write("Yazini daxil edin: ");
string text = Console.ReadLine();

bool found = false;

for (int i = 0; i < text.Length; i++)
{
    int count = 0;
    for (int j = 0; j < text.Length; j++)
    {
        if (text[j] == text[i])
        {
            count++;
        }
    }

    if (count == 1)
    {
        Console.WriteLine("Yalniz 1 defe islenen ilk simvol: '" + text[i] + "'");
        found = true;
        break;
    }
}

if (found == false)
{
    Console.WriteLine("Yalniz 1 defe islenen simvol yoxdur.");
}


// 4
Console.Write("N daxil edin: ");
int n = Convert.ToInt32(Console.ReadLine());
Console.Write("M daxil edin: ");
int m = Convert.ToInt32(Console.ReadLine());

Console.WriteLine("Polindrom ededler:");
for (int number = n; number <= m; number++)
{
    int temp = number;
    int reversed = 0;
    while (temp > 0)
    {
        int lastDigit = temp % 10;
        reversed = reversed * 10 + lastDigit;
        temp = temp / 10;
    }

    if (reversed == number)
    {
        Console.Write(number + " ");
    }
}
Console.WriteLine();


// 6
Console.Write("Yazini daxil edin: ");
string text = Console.ReadLine();

char mostChar = ' ';
int maxCount = 0;

for (int i = 0; i < text.Length; i++)
{
    int count = 0;
    for (int j = 0; j < text.Length; j++)
    {
        if (text[j] == text[i])
        {
            count++;
        }
    }

    if (count > maxCount)
    {
        maxCount = count;
        mostChar = text[i];
    }
}

Console.WriteLine("En cox tekrarlanan simvol: '" + mostChar + "'");
Console.WriteLine("Tekrar sayi: " + maxCount);


// 7
Console.Write("Yazini daxil edin: ");
string text = Console.ReadLine();

string result = "";
for (int i = 0; i < text.Length; i++)
{
    if (text[i] != ' ')
    {
        result = result + text[i];
    }
}

Console.WriteLine("Bosluqsuz yazi: " + result);


/ 8
string[] words = { "variable", "array", "string", "loop", "operator" };

Console.Write("Herfi daxil edin: ");
char letter = Convert.ToChar(Console.ReadLine());

int count = 0;
for (int i = 0; i < words.Length; i++)
{
    for (int j = 0; j < words[i].Length; j++)
    {
        if (words[i][j] == letter)
        {
            count++;
        }
    }
}

Console.WriteLine("'" + letter + "' herfi " + count + " defe var.");


// 9
string text = "   salam necesen?   ";

int start = 0;
while (start < text.Length && text[start] == ' ')
{
    start++;
}

string result = "";
for (int i = start; i < text.Length; i++)
{
    result = result + text[i];
}

Console.WriteLine("Evvel:  [" + text + "]");
Console.WriteLine("Sonra:  [" + result + "]");


// 10
Console.Write("Birinci eded: ");
double a = Convert.ToDouble(Console.ReadLine());
Console.Write("Ikinci eded: ");
double b = Convert.ToDouble(Console.ReadLine());

string symbol;
do
{
    Console.Write("Simvolu daxil edin (+, -, *, /): ");
    symbol = Console.ReadLine();
}
while (symbol != "+" && symbol != "-" && symbol != "*" && symbol != "/");

if (symbol == "+")
{
    Console.WriteLine("Netice: " + (a + b));
}
else if (symbol == "-")
{
    Console.WriteLine("Netice: " + (a - b));
}
else if (symbol == "*")
{
    Console.WriteLine("Netice: " + (a * b));
}
else
{
    if (b == 0)
    {
        Console.WriteLine("Sifira bolmek olmaz!");
    }
    else
    {
        Console.WriteLine("Netice: " + (a / b));
    }
}


// 11
Console.Write("Yazini daxil edin: ");
string text = Console.ReadLine();

bool hasA = false;
for (int i = 0; i < text.Length; i++)
{
    if (text[i] == 'A' || text[i] == 'a')
    {
        hasA = true;
        break;
    }
}

if (hasA)
{
    Console.WriteLine("Yazida A herfi var.");
}
else
{
    Console.WriteLine("Yazida A herfi yoxdur.");
}


// 12
Console.Write("Yazini daxil edin: ");
string text = Console.ReadLine();

int count = 0;
for (int i = 0; i < text.Length; i++)
{
    if (text[i] == 'A' || text[i] == 'a')
    {
        count++;
    }
}

Console.WriteLine("A herfinin sayi: " + count);


// 13
int number;
do
{
    Console.Write("Musbet cut eded daxil edin: ");
    number = Convert.ToInt32(Console.ReadLine());
}
while (number <= 0 || number % 2 != 0);

int square = number * number;
Console.WriteLine(number + " ededinin kvadrati: " + square);


/ 14
Console.Write("Tehsil novunu daxil edin: ");
string course = Console.ReadLine();

if (course == "programming")
{
    Console.WriteLine("400 saat");
}
else if (course == "design")
{
    Console.WriteLine("250 saat");
}
else if (course == "system")
{
    Console.WriteLine("200 saat");
}
else
{
    Console.WriteLine("Tehsil novu yanlisdir");
}
