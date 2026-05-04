# Password Strength Evaluator

A simple C# console application that analyzes the strength of a user‑entered password.  
This project demonstrates core C# fundamentals including arrays, loops, conditionals, and custom methods that return values.

## Features
- Evaluates password length
- Detects uppercase and lowercase letters
- Detects digits
- Detects special characters
- Generates a score from 0–5
- Provides a strength rating (Very Weak → Excellent)

## How It Works
The program:
1. Prompts the user for a password  
2. Passes the input to `EvaluatePassword(string password)`  
3. Scores the password based on complexity rules  
4. Outputs a strength rating using a `switch` statement  

## Technologies Used
- C#
- .NET Console Application

## Example Output
=== Password Strength Evaluator ===

Enter a password: Sloth$3c2026

Password Score: 5/5
Strength: Excellent


## Future Improvements
- Add color‑coded output
- Add entropy calculation
- Add suggestions for improving weak passwords
- Add option to evaluate multiple passwords in one session
