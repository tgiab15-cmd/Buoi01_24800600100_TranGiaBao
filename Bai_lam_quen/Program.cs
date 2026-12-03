Console.OutputEncoding = System.Text.Encoding.UTF8;
Console.WriteLine("=== Chuong trinh doan so ===");

const int MAX_GUESS = 7;
Random random = new Random();
int targetNumber = random.Next(100, 1000);
string targetString = targetNumber.ToString();
int attempt = 1;
string feedback = "";

while (feedback != "+++" && attempt <= MAX_GUESS)
{
    Console.Write("Lan doan thu {0}/{1}: ", attempt, MAX_GUESS);
    string? guess = Console.ReadLine()?.Trim();

    if (!IsValidGuess(guess))
    {
        Console.WriteLine("=> Vui long nhap mot so co dung 3 chu so (100-999).");
        continue;
    }

    feedback = GetFeedback(targetString, guess!);
    Console.WriteLine("Phan hoi tu may tinh: {0}", feedback == "" ? "(khong co)" : feedback);
    attempt++;
}

if (feedback == "+++")
    Console.WriteLine("Nguoi choi da doan dung! Tro choi ket thuc sau {0} lan doan.", attempt - 1);
else
    Console.WriteLine("Nguoi choi thua cuoc. So can doan la: {0}", targetNumber);

Console.WriteLine("Nhan phim bat ky de thoat...");
Console.ReadKey(true);

static bool IsValidGuess(string? guess)
{
    return guess != null
        && guess.Length == 3
        && guess.All(char.IsAsciiDigit)
        && guess[0] != '0';
}

static string GetFeedback(string target, string guess)
{
    int correct = 0;     // so chu so dung vi tri (+)
    int misplaced = 0;   // so chu so dung nhung sai vi tri (?)

    bool[] targetUsed = new bool[target.Length];
    bool[] guessUsed = new bool[guess.Length];

    // Luot 1: tim cac chu so dung vi tri
    for (int i = 0; i < target.Length; i++)
    {
        if (target[i] == guess[i])
        {
            correct++;
            targetUsed[i] = true;
            guessUsed[i] = true;
        }
    }

    // Luot 2: tim cac chu so dung nhung sai vi tri (moi chu so chi duoc ghep 1 lan)
    for (int i = 0; i < guess.Length; i++)
    {
        if (guessUsed[i]) continue;

        for (int j = 0; j < target.Length; j++)
        {
            if (!targetUsed[j] && guess[i] == target[j])
            {
                misplaced++;
                targetUsed[j] = true;
                break;
            }
        }
    }

    return new string('+', correct) + new string('?', misplaced);
}