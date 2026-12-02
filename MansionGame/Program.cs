using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Configuration;
using System.Text;
using System.Threading.Tasks;

namespace MansionGame
{
    internal class Program
    {
        class Room
        {
            public List<Room> AdjacentRooms = new List<Room>();
            public List<string> Descriptions = new List<string>();
            public List<string> RoomPrintOut = new List<string>(); 
        }
        static void Main(string[] args)
        {
            Room[] mansion = new Room[20];

            //Outside
            Room Outside = new Room();
            mansion[0] = Outside;

            //Downstairs rooms
            Room EntrenceHall = new Room();
            mansion[1] = EntrenceHall;

            Room RoomUnderConstruction = new Room();
            mansion[2] = RoomUnderConstruction;

            Room DiningHall = new Room();
            mansion[3] = DiningHall;

            Room Pantry = new Room();
            mansion[4] = Pantry;

            Room Garden = new Room();
            mansion[5] = Garden;

            Room Sickroom = new Room();
            mansion[6] = Sickroom;

            Room RoomLeadingUpstairs = new Room();
            mansion[7] = RoomLeadingUpstairs;

            Room Library = new Room();
            mansion[8] = Library;

            Room PillarRoom = new Room();
            mansion[9] = PillarRoom;

            Room OrganRoom = new Room();
            mansion[10] = OrganRoom;

            Room LampRoom = new Room();
            mansion[11] = LampRoom;

            //Upstairs rooms
            Room RoomLeadingDownstairs = new Room();
            mansion[12] = RoomLeadingDownstairs;

            Room ToyRoom = new Room();
            mansion[13] = ToyRoom;

            Room Bedroom = new Room();
            mansion[14] = Bedroom;

            Room StrangerRoom = new Room();
            mansion[15] = StrangerRoom;

            Room PaintingRoom = new Room();
            mansion[16] = PaintingRoom;

            Room PipeRoom = new Room();
            mansion[17] = PipeRoom;

            Room HoleInTheFloorRoom = new Room();
            mansion[18] = HoleInTheFloorRoom;

            Room AquariumRoom = new Room();
            mansion[19] = AquariumRoom;

            //Connecting adjacent rooms, downstairs + outside
            ConnectAdjacentRooms(Outside, EntrenceHall);
            ConnectAdjacentRooms(EntrenceHall, RoomUnderConstruction);
            ConnectAdjacentRooms(EntrenceHall, LampRoom);
            ConnectAdjacentRooms(RoomUnderConstruction, DiningHall);
            ConnectAdjacentRooms(RoomUnderConstruction, Garden);
            ConnectAdjacentRooms(DiningHall, Pantry);
            ConnectAdjacentRooms(DiningHall, Sickroom);
            ConnectAdjacentRooms(Sickroom, Garden);
            ConnectAdjacentRooms(Sickroom, RoomLeadingUpstairs);
            ConnectAdjacentRooms(RoomLeadingUpstairs, Library);
            ConnectAdjacentRooms(Library, PillarRoom);
            ConnectAdjacentRooms(Library, OrganRoom);
            ConnectAdjacentRooms(PillarRoom, LampRoom);
            ConnectAdjacentRooms(OrganRoom, LampRoom);

            //Staircase connection
            ConnectAdjacentRooms(RoomLeadingUpstairs, RoomLeadingDownstairs);

            //Connecting adjacent rooms, upstairs
            ConnectAdjacentRooms(RoomLeadingDownstairs, ToyRoom);
            ConnectAdjacentRooms(RoomLeadingDownstairs, StrangerRoom);
            ConnectAdjacentRooms(RoomLeadingDownstairs, PipeRoom);
            ConnectAdjacentRooms(ToyRoom, Bedroom);
            ConnectAdjacentRooms(Bedroom, StrangerRoom);
            ConnectAdjacentRooms(StrangerRoom, PaintingRoom);
            ConnectAdjacentRooms(PaintingRoom, PipeRoom);
            ConnectAdjacentRooms(PipeRoom, HoleInTheFloorRoom);
            ConnectAdjacentRooms(PipeRoom, AquariumRoom);

            //Random first floor room connection to HoleInTheFloorRoom
            Random rnd = new Random();
            HoleInTheFloorRoom.AdjacentRooms.Add(mansion[rnd.Next(1, 12)]);

            Prologue();
            GameStart(mansion);
        }
        static void ConnectAdjacentRooms(Room firstRoom, Room secondRoom)
        {
            firstRoom.AdjacentRooms.Add(secondRoom);
            secondRoom.AdjacentRooms.Add(firstRoom);
        }
        static void Prologue()
        {
            Console.WriteLine("THE MANSION");
            Console.WriteLine();
            Console.WriteLine("(Press enter to continue. . .)");

            PressEnterToContinue();

            Console.Clear();
            Console.WriteLine(". . .");

            PressEnterToContinue();

            Console.WriteLine();
            Console.WriteLine("");

            PressEnterToContinue();
        }
        static void PressEnterToContinue()
        {
            while (Console.ReadKey().Key != ConsoleKey.Enter) { }
        }
        static void GameStart(Room[] mansion)
        {
            Random rnd = new Random();
            bool stormExcalation = false;
            int stormCheck = 0;
            Room currentLocation = mansion[1];

            while (currentLocation != mansion[0])
            {
                if (stormExcalation == false)
                {
                    if (stormCheck * rnd.Next(0, 3) > 9)
                    {
                        stormExcalation = true;
                    }
                }
                CurrentLocation(mansion, currentLocation, stormExcalation);
                stormCheck++;
            }

            GameEnd();
        }
        static Room CurrentLocation(Room[] mansion, Room currentLocation, bool stormExcalation)
        {

            if (stormExcalation == true)
            {
                newGhoulLocation();
            }
            GameplayOptions(currentLocation);
            return currentLocation;
        }
        static void GameEnd()
        {

        }
    }
}
