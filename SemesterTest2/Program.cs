
using System;


namespace SemesterTest2
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Coin flip challenge: Guess heads (1) or tails (2) for 5 rounds");//Welcoming Message
            Console.WriteLine("Correct: +10 Points, Wrong: -5 Points. Invalid inputs defaults to heads. The game ends if the score becomes negative. \n");//Rules

            Random random = new Random();
            int iScore = 0; // Starting score
            int iRound = 1; // Current round

            while (iRound <= 5)//Make sure the loop runs 5 times
            {
                Console.WriteLine($"Round {iRound}, Score: {iScore}");
                int iFlip = random.Next(1, 3); //integer in the loop must be 1 or 2

                int iGuess = GetPlayerGuess(out iGuess);// GetPlayerGuess Method call
                iScore = UpdateScore(iGuess, iFlip,ref iScore);// UpdateScore Method call

                iRound++;//increment

                if (iScore < 0)//End game early if score becomes negative.
                {
                    iScore = 0;
                    ShowResult(iScore);//Score should not be negative
                    iRound = 6;
                }
            }

           ShowResult(iScore); // ShowResult Method call

            Console.WriteLine("\nEnter any key to exit...");//Exit message
            Console.ReadKey();//Keeps terminal open until user closes it
        }//Main method
        static int GetPlayerGuess(out int _iGuess)
        {
            Console.Write("Guess (1 Heads, 2 Tails): ");
            string sGuess = Console.ReadLine();
            
            if(!int.TryParse(sGuess, out _iGuess) || _iGuess < 1 || _iGuess > 2)
            {
                Console.WriteLine("Invalid input, using Heads (1).");
                _iGuess = 1;
            }

            return _iGuess;
        }//Method
        static int UpdateScore(int iGuess, int iFlip,ref int iScore)
        {
           switch(iFlip)//For displaying message depending on heads or tails.
            {
                case 1:
                    Console.Write("Coin shows Heads. ");
                    if (iFlip == iGuess)//If you guess correctly
                    {
                        Console.WriteLine("Correct: +10 Points \n");
                        iScore += 10;//Incrementing the sure
                    }
                    else //if you guess wrong
                    {
                        Console.WriteLine("Wrong: -5 Points \n");
                        iScore -= 5;//Decrementing the score
                    }
                    break;

                case 2:
                    Console.Write("Coin shows Tails. ");
                    if (iFlip == iGuess)
                    {
                        Console.WriteLine("Correct: +10 Points \n");
                        iScore += 10; //Incrementing the sure
                    }
                    else
                    {
                        Console.WriteLine("Wrong: -5 Points \n");
                        iScore -= 5;//Decrementing the score
                    }
                    break;
            }

            return iScore;//Method returns the score
        }//Method
        static void ShowResult(int iScore)
        {
            Console.WriteLine($"Game Over! Final Score: {iScore}");

            //Print different messages depending on the players score
            if(iScore < 25)
            {
                Console.WriteLine("Better luck next time!");
            }
            else 
            {
                Console.WriteLine("Great job!");
            }

        }//Method
    }
}
