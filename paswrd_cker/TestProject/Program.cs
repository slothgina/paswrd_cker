using System;

Console.WriteLine("=== Password Strength Evaluator ===");
Console.Write("Enter a password: ");
string? password = Console.ReadLine();

int score = EvaluatePassword(string.IsNullOrEmpty(password) ? string.Empty : password);

Console.WriteLine($"\nPassword score: {score}");

switch (score)
{
    case 5:
        Console.WriteLine("Strength: Excellent");
        break;
    case 4:
        Console.WriteLine("Strength: Strong");
        break;
    case 3:
        Console.WriteLine("Strength: Medium");
        break;
    case 2:
        Console.WriteLine("Strength: Weak");
        break;
    default:
        Console.WriteLine("Strength: Very Weak");
        break;
}

int EvaluatePassword(string password)
{
    int score = 0;

    char[] specialChars = { '!', '@', '#', '$', '%', '^', '&', '*', '(', ')', '-', '+' };

    bool hasUpper = false;
    bool hasLower = false;
    bool hasDigit = false;
    bool hasSpecial = false;

    foreach (char c in password)
    {
        if (char.IsUpper(c)) hasUpper = true;
        if (char.IsLower(c)) hasLower = true;
        if (char.IsDigit(c)) hasDigit = true;

        foreach (char s in specialChars)
        {
            if (c == s)
            {
                hasSpecial = true;
                break;
            }
        }
    }

    if (password.Length >= 8) score++;
    if (hasUpper) score++;
    if (hasLower) score++;
    if (hasDigit) score++;
    if (hasSpecial) score++;

    return score;
}

