using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AlgoDesign3_Part2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int height = 20;
            int width = 60;
            string[,] borderAndForest = new string[height, width];
            bool border = false;
            bool forest = false;

            for (int i = 0; i < borderAndForest.GetLength(0); i++)
            {
                for (int j = 0; j < borderAndForest.GetLength(1); j++)
                {
                    border = false;
                    forest = false;
                    border = AreWeOnTheBorder(i, j, borderAndForest, border);
                    forest = AreWeInTheForest(i, j, borderAndForest, forest);

                    if (border == true)
                    {
                        Console.Write(WriteBorderCharacter(i, j, borderAndForest));
                    }
                    else if (forest == true)
                    {
                        Console.Write(WriteForestCharacter(i, j, borderAndForest));
                    }
                    else if (border == false && forest == false)
                    {
                        Console.Write(" ");
                    }
                }
                Console.WriteLine();
            }
        }
        static bool AreWeOnTheBorder(int height, int width, string[,] borderAndForest, bool border)
        {
            int leftOrTopBorder = 0;
            int bottomBorder = borderAndForest.GetLength(1) - 1;
            int rightBorder = borderAndForest.GetLength(0) - 1;

            if (height == leftOrTopBorder || height == bottomBorder || width == leftOrTopBorder || width == rightBorder)
            {
                border = true;
            }
            return border;
        }
        static char WriteBorderCharacter(int height, int width, string[,] borderAndForest)
        {
            char borderCharacter = ' ';

            if (height == 0 || height == (borderAndForest.GetLength(0)-1))
            {
                if (width == 0 || width == (borderAndForest.GetLength(1)-1))
                {
                    borderCharacter = '+';
                }
                else
                {
                    borderCharacter = '-';
                }
            }
            else if (width == 0 || width == (borderAndForest.GetLength(1)-1))
            {
                Console.Write("|");
            }
            return borderCharacter;
        }
        static bool AreWeInTheForest(int height, int width, string[,] borderAndForest, bool forest)
        {
            var random = new Random();
            int probabilityTree = random.Next(0, width / 5);
            int mapLeftQuarter = width / 4;

            if (width < mapLeftQuarter && width > 0 && height < borderAndForest.GetLength(0))
            {
                 forest = true;
            }
            return forest;
        }
        static char WriteForestCharacter(int height, int width, string[,] borderAndForest)
        {
            var random = new Random();

            string treeCharacters = "TAC%@()";
            int indexOfRandomTree = random.Next(0, 6);
            char chosenTree = treeCharacters[indexOfRandomTree];

            return chosenTree;
        }
    }
}
