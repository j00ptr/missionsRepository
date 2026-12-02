using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bowling1Part1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int totalFrames = 10;

            BowlingFrame(totalFrames);
        }
        static void BowlingFrame(int totalFrames)
        {
            var random = new Random();
            int frameHeight = 5;
            string[,] frame = new string[frameHeight, totalFrames + 1];
            string greenLine = "+-----";
            string blueLine = "| ----";
            string pinkLine = "|     ";

            for (int i = 0; i < frame.GetLength(1); i++)
            {
                frame.SetValue(greenLine, 0, i);

                //(Generating results for yellowLine)
                int firstRoll = random.Next(0,11);
                int secondRoll = random.Next(0,11-firstRoll);
                frame.SetValue(YellowLine(firstRoll, secondRoll), 1, i);

                frame.SetValue(blueLine, 2, i);
                frame.SetValue(pinkLine, 3, i);
                frame.SetValue(greenLine, 4, i);
            }

            frame.SetValue("+", 0, totalFrames);
            frame.SetValue("+", 4, totalFrames);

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
    }
}





/*
            bool[,] frame = new bool[5, 1 + (totalFrames * 6)];

            //BOOLS 

            //Left row ("Purple")
            for (int i = 0; i < frame.GetLength; i++)
            {
                frame[i, 0] = true;
            }

            //Top row ("Green")
            for (int i = 1; i < frame.GetLength(1); i++)
            {
                frame[0, i] = true;

            }
            
            //Second row ("Yellow")

            for (int i = 1; i < frame.GetLength(1); i++)
            {
                i++; // +2 for each loop makes every other "true"
                frame[1, i] = true;

            }

            //Third row ("Blue")
            for (int i = 2; i < frame.GetLength(1); i++)
            {
                for (int j = 2; j < 4; j++)
                {
                 
                }
                i += j;
            }

            //Forth row ("Pink")*/
