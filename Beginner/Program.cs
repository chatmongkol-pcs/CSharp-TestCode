var random = new Random();
int randomNumber = random.Next(1, 101); // Generates a random number between 1 and 100
int userGuess = 0;

Console.WriteLine("Welcome to the Number Guessing Game!");

while (true)
{
    Console.Write("Enter your guess (1-100): ");
    userGuess = int.Parse(Console.ReadLine());

    if (userGuess == randomNumber)
    {
        Console.WriteLine("Congratulations! You guessed the number.");
        break;
    }
    else if (userGuess < randomNumber)
    {
        Console.WriteLine("Too low! Try again.");
    }
    else
    {
        Console.WriteLine("Too high! Try again.");
    }
}