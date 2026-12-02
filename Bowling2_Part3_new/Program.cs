using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bowling2_Part3_new
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int totalFrames = 10;
            int bigFrame = 0;

            if (totalFrames == 10)
            {
                bigFrame = 2; //Ads space to the frameLayout for printing out the 10th frame
            }

            int[][] rolls = new int[totalFrames][]; //Generated rolls
            int[] score = new int[totalFrames]; //Total score count for each frame
            string[,] frameLayout = new string[5, totalFrames + bigFrame + 1]; //Frame layout

            GeneratingRolls(totalFrames, rolls);
            CalculatingScore(totalFrames, rolls, score); 
            PreparingFrameLayout(totalFrames, rolls, score, frameLayout);
            PrintOut(totalFrames, frameLayout); 
        }
        static int[][] GeneratingRolls(int totalFrames, int[][] rolls) //General method calculating total pins knocked and the resulting score. Returns score to main.
        {
            var random = new Random();

            for (int i = 0; i < totalFrames; i++)
            {
                int firstBowlRoll = random.Next(0, 11);

                switch (i)
                {
                    case 9:
                        TenthFrameRolls(rolls, i, firstBowlRoll);
                        break;
                    default:
                        RegularFrameRolls(rolls, i, firstBowlRoll);
                        break;
                }
            }
            return rolls;
        }
        static int[][] RegularFrameRolls(int[][] rolls, int frameNumber, int firstBowlRoll) //Generates rolls for all frames aside from number 10
        {
            var random = new Random();

            //Determining if it's a strike or not
            if (firstBowlRoll == 10)
            {
                rolls[frameNumber] = new int[] { firstBowlRoll };
            }
            else
            {
                int secondBowlRoll = random.Next(0, (11 - firstBowlRoll));
                rolls[frameNumber] = new int[] { firstBowlRoll, secondBowlRoll };
            }
            return rolls;
        }
        static int[][] TenthFrameRolls(int[][] rolls, int frameNumber, int firstBowlRoll) //Generates rolls for frame 10
        {
            var random = new Random();

            //Determining if the first roll is a strike or not
            if (firstBowlRoll == 10) //(A third roll is guaranteed)
            {
                int secondBowlRoll = random.Next(0, 11);

                //Determining if the second roll was a strike or not
                if (secondBowlRoll == 10)
                {
                    int thirdBowlRoll = random.Next(0, 11);
                    rolls[frameNumber] = new int[] { firstBowlRoll, secondBowlRoll, thirdBowlRoll };
                }
                else
                {
                    int thirdBowlRoll = random.Next(0, 11) - secondBowlRoll;
                    rolls[frameNumber] = new int[] { firstBowlRoll, secondBowlRoll, thirdBowlRoll };
                }
            }
            else
            {
                int secondBowlRoll = random.Next(0, (11 - firstBowlRoll));

                //Determining if the first and second roll make up a spare
                if (firstBowlRoll + secondBowlRoll == 10)
                {
                    int thirdBowlRoll = random.Next(0, 11); //A spare produces a third roll
                    rolls[frameNumber] = new int[] { firstBowlRoll, secondBowlRoll, thirdBowlRoll };
                }
                else //No third roll
                {
                    rolls[frameNumber] = new int[] { firstBowlRoll, secondBowlRoll };
                }
            }
            return rolls;
        }
        static int[] CalculatingScore(int totalFrames, int[][] rolls, int[] score)
        {
            int[] pointsGained = new int[totalFrames];
            int scoreIncreaser = 0; //a stable reference for score, that ads new pointsGained-values each loop without resetting
            score[0] = 0;

            for (int i = 0; i < totalFrames; i++)
            {
                if (i > 1 && rolls[i - 2][0] == 10 && rolls[i - 1][0] == 10) //For strikes, followed by either two strikes or one strike and a roll less than 10:
                {
                    pointsGained[i - 2] = 10 + rolls[i][0];
                }
                else if (i > 0 && rolls[i - 1][0] == 10 && rolls[i][0] != 10) //Strike followed by two rolls less than 10
                {
                    pointsGained[i - 1] += rolls[i][0] + rolls[i][1];
                }
                else if (i > 0 && rolls[i - 1][0] + rolls[i - 1][1] == 10 && rolls[i-1][0] != 10 && rolls[i-1][1] != 10) //Spare followed by whatever
                {
                    pointsGained[i - 1] += rolls[i][0];
                }
            }
            for (int i = 0; i < totalFrames; i++) //The new total score for each frame ads and increases with each pointsGained
            {
                scoreIncreaser += pointsGained[i] + rolls[i].Sum();
                score[i] = scoreIncreaser;
            }
            return score;
        }
        static string[,] PreparingFrameLayout(int totalFrames, int[][] rolls, int[] score, string[,] frameLayout)
        {
            int frameHeight = 5;
            int changeOne = 0;
            int changeTwo = 1;

            string greenLine = "+-----";
            List<string> yellowLine = new List<string>();
            string blueLine = "| ----";
            List<string> pinkLine = new List<string>();

            CheckForSign(totalFrames, rolls, yellowLine); //Changing out gutters, spares and strikes with their respective sign
            CheckForDigits(totalFrames, score, pinkLine); //Preparing the writeout for pinkline depending on the number of digits required to be written out

            for (int i = 0; i < totalFrames; i++)
            {
                if (i == 9)
                {
                    greenLine += "--";
                    blueLine += "--";
                }

                frameLayout.SetValue(greenLine, 0, i);

                //yellowline preperation
                switch (rolls[i].Length)
                {   case 3:
                        frameLayout.SetValue("| |" + yellowLine[18] + "|" + yellowLine[19] + "|" + yellowLine[20], 1, 9);
                        break;
                    default:
                        if (i == 9)
                        {
                            frameLayout.SetValue("| |" + yellowLine[changeOne] + "|" + yellowLine[changeTwo] + "| ", 1, i);
                        }
                        else
                        {
                            frameLayout.SetValue("| |" + yellowLine[changeOne] + "|" + yellowLine[changeTwo], 1, i);
                        }
                        break;
                }

                frameLayout.SetValue(blueLine, 2, i);
                frameLayout.SetValue(pinkLine[i], 3, i);
                frameLayout.SetValue(greenLine, 4, i);

                changeOne += 2;
                changeTwo += 2;
            }
                frameLayout.SetValue("+", 0, totalFrames);
                frameLayout.SetValue("+", 4, totalFrames);

            for (int i = 1; i < frameHeight-1; i++)
            {
                frameLayout.SetValue("|", i, totalFrames);
            }
            return frameLayout;
        }
        static List<string> CheckForSign(int totalFrames, int[][] rolls, List<string> yellowLine) //Changing out gutters, spares and strikes with their respective sign
        {
            for (int i = 0; i < totalFrames; i++)
            {
                for (int j = 0; j < rolls[i].Length; j++)
                {
                    switch (rolls[i][j]) //Identifying a gutter or a strike
                    {
                        case 10:
                            yellowLine.Add("X");
                            if (rolls[i].Length == 1) //Adding " " for frames that are not frame number 10
                            {
                                yellowLine.Add(" ");
                            }
                            break;
                        case 0:
                            yellowLine.Add("-");
                            break;
                        default:
                            yellowLine.Add($"{rolls[i][j]}");
                            break;
                    }
                    if (j > 0 && rolls[i][j] + rolls[i][j-1] == 10 && rolls[i][j] > 0)
                    {
                        yellowLine.RemoveAt(yellowLine.Count-1); //Removes the second roll value that produced the spare, so to replace it with "/"
                        yellowLine.Add("/");
                    }
                }
                if (i == 9 && rolls[i].Length == 2)
                {
                    yellowLine.Add(" ");
                }
            }
            return yellowLine;
        }
        static List<string> CheckForDigits(int totalFrames, int[] score, List<string> pinkLine) //Preparing the writeout for pinkline depending on the number of digits required to be written out
        {
            for (int i = 0; i < totalFrames; i++)
            {
                switch (i)
                {
                    case 9:
                        if (score[i] < 10)
                        {
                            pinkLine.Add($"|    {score[i]}  ");
                        }
                        else if (score[i] > 9 && score[i] < 100)
                        {
                            pinkLine.Add($"|   {score[i] }  ");
                        }
                        else
                        {
                            pinkLine.Add($"|  {score[i]}  ");
                        }
                        break;
                    default:
                        if (score[i] < 10)
                        {
                            pinkLine.Add($"|   {score[i]} ");
                        }
                        else if (score[i] > 9 && score[i] < 100)
                        {
                            pinkLine.Add($"|  {score[i]} ");
                        }
                        else
                        {
                            pinkLine.Add($"| {score[i]} ");
                        }
                        break;
                }
            }
            return pinkLine;
        }
        static void PrintOut(int totalFrames, string[,] frameLayout)
        {
            for (int i = 0; i < frameLayout.GetLength(0); i++)
            {
                for (int j = 0; j < frameLayout.GetLength(1); j++)
                {
                    Console.Write(frameLayout[i, j]);
                }
                Console.WriteLine();
            }
        }
    }
} 
