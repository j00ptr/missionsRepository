using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AlgoDesign3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Map(20, 60);
        }
        static void Map(int height, int width)
        {
            var map = new string[height, width];


            //BORDERS FOR FRAME:                (Could maybe formulate these into small methods)

            //Make more use of height and width for readability purposes. Don't simply use numbers in loops without explaining them


            //Vertical borders  
            for (int i = 1; i < height; i++)
            {
                map[i, 0] = "|";
                map[i, (width - 1)] = "|";
            }

            //Horizontal borders ("-")
            for (int i = 1; i < (width - 1); i++)
            {
                map[0, i] = "-";
                map[(height - 1), i] = "-";
            }

            //Corners
            map[0, 0] = "+";
            map[0, 59] = "+";
            map[19, 0] = "+";
            map[19, 59] = "+";

            //FOREST
            var random = new Random();
            List<string> forest = new List<string>();

            forest.Add("T");
            forest.Add("A");
            forest.Add("C");
            forest.Add("%");        //Figure out a way to reformulate this that works with your version of C#
            forest.Add("@");
            forest.Add("(");
            forest.Add(")");

            for (int i = 1; i < 20; i++)
            {
                for (int j = 1; j < 15; j++)
                {
                    if (random.Next(0,18) + j < 20)
                    {
                        map[i, j] = forest[random.Next(0,6)];
                    }
                }
            }

            //HORIZONTAL ROAD & BRIDGE  

            int horizontalRoad = random.Next(0, 19);
            int straightRoadStart = random.Next(43, 50);
            int bridgeRoad = 9;

            for (int i = 1; i < 60; i++)
            {
                map[horizontalRoad, i] = "#";

                if (i < straightRoadStart || i > straightRoadStart + bridgeRoad)
                {
                    horizontalRoad--;
                    horizontalRoad += random.Next(0, 3);

                    switch (horizontalRoad)
                    {
                        case 1:
                            horizontalRoad++;
                            break;
                        case 19:
                            horizontalRoad--;
                            break;
                    }
                }
                else //(BRIDGE)
                {
                    map[horizontalRoad + 1, i] = "=";
                    map[horizontalRoad - 1, i] = "=";
                }
            }

            //RIVER


            int riverStart = random.Next(45, 52);
            List<int> riverDirections = new List<int>();
            List<int> riverStarts = new List<int>();
            for (int a = 1; a < (height - 1); a++)
            {

                int riverDirection = random.Next(0, 3);
                riverDirections.Add(riverDirection);

                if (riverStart == 51 && riverDirection == 2)
                {
                    riverDirection--;
                }
                if (riverStart == 45 && riverDirection == 0)
                {
                    riverDirection++;
                }

                //For future, fix river print out here: 

                if (riverStart < )

                map[a, riverStart] = "";
                map[a, riverStart + 1] = "";
                map[a, riverStart + 2] = "";

                riverStart--; //This subtraction "defaults" the later direction to left. If riverDirection > 0, it's no longer left.
                riverStart += riverDirection; //Produces a new riverStart.
                riverStarts.Add(riverStart);
            }
        }
    }
}

/*
}
if (map[i, j + 3] == true && map[i, j + 4] == true && map[i, j + 5] == true)
{
    Console.Write("#");
}
*/