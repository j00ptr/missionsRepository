using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bowling2Part3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int totalFrames = 10;
            string[,] frameLayout = new string[5, totalFrames + 1];

            CalculatingScore(totalFrames);
            PreparingFrameLayout(frameLayout);
            PrintOut(frameLayout, totalFrames);
        }
        static int[][] CalculatingScore(int totalFrames)
        {
            
        }
        static string PreparingFrameLayout(string[][] frameLayout, int frameNumberIndex)
        {
            int frameHeight
            string greenLine = "+-----";
            string blueLine = "| ----";
            string pinkLine = "|     ";

                if (frameNumberIndex < 9)
                {
                    frameLayout.SetValue(greenLine, 0, i);

                    //(Generating results for yellowLine)
                    int firstRoll = random.Next(0, 11);
                    int secondRoll = random.Next(0, 11 - firstRoll);
                    frameLayout.SetValue(YellowLine(firstRoll, secondRoll), 1, i);

                    frameLayout.SetValue(blueLine, 2, i);
                    frameLayout.SetValue(pinkLine, 3, i);
                    frameLayout.SetValue(greenLine, 4, i);
                }
                else
                {
                    frameLayout.SetValue(greenLine + "--", 0, 9);
                    frameLayout.SetValue(YellowLine(firstRoll, secondRoll) + "| ", 1, 9);
                    frameLayout.SetValue(blueLine + "--", 2, 9);
                    frameLayout.SetValue(pinkLine + "  ", 3, 9);
                    frameLayout.SetValue(greenLine + "--", 4, 9);
                }
                frameLayout.SetValue("+", 0, totalFrames);
                frameLayout.SetValue("+", 4, totalFrames);
        }
        static string YellowLine(int firstBowlRoll, int secondBowlRoll)
        {
            string firstRollSign = ($"{firstBowlRoll}");
            string secondRollSign = ($"{secondBowlRoll}");

            if (firstBowlRoll == 10)
            {
                firstRollSign = "X";
                secondRollSign = " ";
            }
            else if (firstBowlRoll == 0 || secondBowlRoll == 0)
            {
                if (firstBowlRoll == 0)
                {
                    firstRollSign = "-";
                }
                else if (secondBowlRoll == 0)
                {
                    secondRollSign = "-";
                }
            }

            if (firstBowlRoll + secondBowlRoll == 10 && firstBowlRoll < 10)
            {
                secondRollSign = "/";
            }

            string returnResult = ("| |" + firstRollSign + "|" + secondRollSign);
            return returnResult;
        }
        static string PinkLine(int frameScores)
        {

        }
        static void PrintOut(string[,], int totalFrames)
        {
            var random = new Random();
            int frameHeight = 5;

            for (int i = 1; i < 4; i++)
            {
                frame.SetValue("|", i, totalFrames);
            }
            for (int i = 0; i < frame.GetLength(0); i++)
            {
                for (int j = 0; j < frame.GetLength(1); j++)
                {
                    Console.Write(frame[i, j]);
                }
                Console.WriteLine();
            }
        }
    }
}
