using System;
using System.Collections.Generic;
using System.Data.SqlTypes;
using System.Linq;
using System.Security.Policy;
using System.Text;
using System.Threading.Tasks;

namespace Bowling2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //Setting up the nessecary arrays
            int framesAmount = 10;
            string[][] bowlingFrames = new string[framesAmount][];
            int[] pointsGained = new int[framesAmount];
            int[] frameScores = new int[framesAmount];

            Console.WriteLine($"SIMULATING {framesAmount} BOWLING FRAMES...");

            //Generation of all rolls:
            GeneratingResults(bowlingFrames, pointsGained, frameScores);


            Console.WriteLine("DONE!");
            Console.WriteLine();

            //Writeout of all rolls:
            Console.WriteLine("Results:");
            
            for (int i = 0; i < bowlingFrames.Length; i++)
            {
                Console.WriteLine("FRAME " + (i + 1));
                for (int j = 0; j < bowlingFrames[i].Length; j++)
                {
                    if (j == bowlingFrames[i].Length-1)
                    {
                        Console.WriteLine($"Knocked pins: {bowlingFrames[i][j]}");
                    }

                    else
                    {
                        Console.WriteLine($"Roll {j+1}: {bowlingFrames[i][j]}");
                    }
                }
                Console.WriteLine($"Points gained: {pointsGained[i]}");
                Console.WriteLine($"Score: {frameScores[i]}");
                Console.WriteLine();
            }
        }
        static string[][] GeneratingResults(string[][] bowlingFrames, int[] pointsGained, int[] frameScores)
        {
            //Setting up strings and integers
            var random = new Random();

            string firstRollSign = "test"; //These are stand ins for possible instances of "X", "/" or "-"
            string secondRollSign = "test";
            string thirdRollSign = "test";

            int firstBowlRoll = 0;
            int secondBowlRoll = 0;
            int thirdBowlRoll = 0;
            int knockedPins = 0; //Total amount of pins knocked with x rolls

            int scoreIncreaser = 0; //a stable reference for frameScores, that ads new pointsGained-values each loop without resetting
            frameScores[0] = 0;


            //For loop determined by amount of frames, producing randomized bowling results
            for (int i = 0; i < bowlingFrames.Length; i++)
            {
                knockedPins = 0; //Resets knockedPins

                //First bowl roll
                firstBowlRoll = random.Next(0, 11);
                knockedPins += firstBowlRoll;


                //IF statement for all rounds aside from round 10
                if (i < 9)
                {
                    //Determining if it's a strike or not
                    if (firstBowlRoll < 10)
                    {
                        firstRollSign = CheckForSign(firstBowlRoll);
                        secondBowlRoll = random.Next(0, (11 - firstBowlRoll));

                        //Determining if it is a spare or not
                        if (firstBowlRoll + secondBowlRoll == 10)
                        {
                            secondRollSign = "/"; 
                        }
                        else
                        {
                            secondRollSign = CheckForSign(secondBowlRoll);
                        }
                        knockedPins += secondBowlRoll;
                        bowlingFrames[i] = new string[] { firstRollSign, secondRollSign, $"{knockedPins}" };
                    }
                    else if (firstBowlRoll == 10)
                    {
                        firstRollSign = "X";
                        bowlingFrames[i] = new string[] { firstRollSign, $"{knockedPins}" };
                    }
                }

                //More complicated IF statement for the tenth round
                if (i == 9)
                {
                    //Determining if the first roll is a strike or not
                    if (firstBowlRoll < 10)
                    {
                        firstRollSign = CheckForSign(firstBowlRoll);
                        secondBowlRoll = random.Next(0, (11 - firstBowlRoll));

                        //Determining if the first and second roll make up a spare
                        if (firstBowlRoll + secondBowlRoll == 10)
                        {
                            secondRollSign = "/";
                            thirdBowlRoll = random.Next(0, 11); //A spare produces a third roll
                            thirdRollSign = CheckForSign(thirdBowlRoll);

                            knockedPins = firstBowlRoll + secondBowlRoll + thirdBowlRoll;
                            bowlingFrames[i] = new string[] { firstRollSign, secondRollSign, thirdRollSign, $"{knockedPins}" };
                        }
                        else //No third roll
                        {
                            secondRollSign = CheckForSign(secondBowlRoll);
                            knockedPins = firstBowlRoll + secondBowlRoll;
                            bowlingFrames[i] = new string[] { firstRollSign, secondRollSign, $"{knockedPins}" };
                        }
                    }
                    else //(A third roll is guaranteed)
                    {
                        firstRollSign = "X";
                        secondBowlRoll = random.Next(0, 11);

                        //Determining if the second roll was a strike or not
                        if (secondBowlRoll == 10)
                        {
                            secondRollSign = "X";
                            thirdBowlRoll = random.Next(0, 11);
                            thirdRollSign = CheckForSign(thirdBowlRoll);

                            knockedPins = firstBowlRoll + secondBowlRoll + thirdBowlRoll;
                            bowlingFrames[i] = new string[] { firstRollSign, secondRollSign, thirdRollSign, $"{knockedPins}" };
                        }
                        else
                        {
                            secondRollSign = CheckForSign(secondBowlRoll);
                            thirdBowlRoll = random.Next(0, 11) - secondBowlRoll;

                            //Determining if the second and third roll make up a spare
                            if (secondBowlRoll + thirdBowlRoll == 10)
                            {
                                thirdRollSign = "/";
                            }
                            else
                            {
                                thirdRollSign = CheckForSign(thirdBowlRoll);
                            }

                            knockedPins = firstBowlRoll + secondBowlRoll + thirdBowlRoll;
                            bowlingFrames[i] = new string[] { firstRollSign, secondRollSign, thirdRollSign, $"{knockedPins}" };
                        }
                    }
                }

                //Calculating points
                pointsGained[i] = knockedPins;

                //For strikes, followed by either two strikes or one strike and a roll less than 10:
                if (i > 1 && bowlingFrames[i - 2][0] == "X" && bowlingFrames[i - 1][0] == "X")
                {
                    pointsGained[i - 2] = 10 + firstBowlRoll;
                }
                else if (i > 0 && bowlingFrames[i - 1][0] == "X" && firstBowlRoll != 10) //Strike followed by two rolls less than 10
                {
                    pointsGained[i - 1] += firstBowlRoll + secondBowlRoll;
                }
                else if (i > 0 && bowlingFrames[i - 1][1] == "/") //Spare followed by whatever
                {
                    pointsGained[i - 1] += firstBowlRoll;
                }
            }
            //The new total score for each frame ads and increases with each pointsGained

            for (int i = 0; i < frameScores.Length; i++)
            {
                scoreIncreaser += pointsGained[i];
                frameScores[i] = scoreIncreaser;
            }

            //Returning array after the rounds have been calculated
            return bowlingFrames;
        }
        static string CheckForSign(int value)
        {
            //Determining if the value should be represented by a "X" or "-"
            if (value == 10)
            {
                return "X";
            }
            else if (value == 0)
            {
                return "-";
            }
            else
            {
                return $"{value}";
            }
        }
    } 
} 
