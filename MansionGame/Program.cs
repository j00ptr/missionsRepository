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
        enum RoomType
        {
            Outside,
            EntrenceHall,
            RoomUnderConstruction,
            DiningHall,
            Pantry,
            Garden,
            Sickroom,
            RoomLeadingUpstairs,
            Library,
            PillarRoom,
            OrganRoom,
            LampRoom,
            RoomLeadingDownstairs,
            ToyRoom,
            Bedroom,
            StrangerRoom,
            PaintingRoom,
            PipeRoom,
            HoleInTheFloorRoom,
            AquariumRoom
        }
        class Room
        {
            public List<Room> AdjacentRooms = new List<Room>();
            public List<string> Descriptions = new List<string>();
            public List<string> RoomPrintOut = new List<string>(); 
        }
        static void Main(string[] args)
        {
            IDictionary<RoomType, Room> mansiontest = new Dictionary<RoomType, Room>();
            IEnumerable<RoomType> roomTypes = Enum.GetValues(typeof(RoomType)).Cast<RoomType>();

            foreach (RoomType roomType in roomTypes)
            {

                mansiontest.Add(roomType, new Room());
            }

            RoomType playerLocation = RoomType.Outside;

            bool isplayerInBedroom = playerLocation == RoomType.Bedroom;
            Room currentLocation = mansiontest[playerLocation];


            //Reflect on whether the following connection setup here is nessecary or if I should be able to just refer to adjacent rooms in 


            //Connecting adjacent rooms, downstairs + outside
            ConnectAdjacentRooms(RoomType.Outside, RoomType.EntrenceHall);
            ConnectAdjacentRooms(RoomType.EntrenceHall, RoomType.RoomUnderConstruction);
            ConnectAdjacentRooms(RoomType.EntrenceHall, RoomType.LampRoom);
            ConnectAdjacentRooms(RoomType.RoomUnderConstruction, RoomType.DiningHall);
            ConnectAdjacentRooms(RoomType.RoomUnderConstruction, RoomType.Garden);
            ConnectAdjacentRooms(RoomType.DiningHall, RoomType.Pantry);
            ConnectAdjacentRooms(RoomType.DiningHall, RoomType.Sickroom);
            ConnectAdjacentRooms(RoomType.Sickroom, RoomType.Garden);
            ConnectAdjacentRooms(RoomType.Sickroom, RoomType.RoomLeadingUpstairs);
            ConnectAdjacentRooms(RoomType.RoomLeadingUpstairs, RoomType.Library);
            ConnectAdjacentRooms(RoomType.Library, RoomType.PillarRoom);
            ConnectAdjacentRooms(RoomType.Library, RoomType.OrganRoom);
            ConnectAdjacentRooms(RoomType.PillarRoom, RoomType.LampRoom);
            ConnectAdjacentRooms(RoomType.OrganRoom, RoomType.LampRoom);

            //Staircase connection
            ConnectAdjacentRooms(RoomType.RoomLeadingUpstairs, RoomType.RoomLeadingDownstairs);

            //Connecting adjacent rooms, upstairs
            ConnectAdjacentRooms(RoomType.RoomLeadingDownstairs, RoomType.ToyRoom);
            ConnectAdjacentRooms(RoomType.RoomLeadingDownstairs, RoomType.StrangerRoom);
            ConnectAdjacentRooms(RoomType.RoomLeadingDownstairs, RoomType.PipeRoom);
            ConnectAdjacentRooms(RoomType.ToyRoom, RoomType.Bedroom);
            ConnectAdjacentRooms(RoomType.Bedroom, RoomType.StrangerRoom);
            ConnectAdjacentRooms(RoomType.StrangerRoom, RoomType.PaintingRoom);
            ConnectAdjacentRooms(RoomType.PaintingRoom, RoomType.PipeRoom);
            ConnectAdjacentRooms(RoomType.PipeRoom, RoomType.HoleInTheFloorRoom);
            ConnectAdjacentRooms(RoomType., RoomType.AquariumRoom);

            //Random first floor room connection to HoleInTheFloorRoom
            Random rnd = new Random();
            RoomType.HoleInTheFloorRoom.AdjacentRooms.Add(mansion[rnd.Next(1, 12)]);

            Prologue();
            GameStart(mansion);
        }
        static void ConnectAdjacentRooms(RoomType firstRoom, RoomType secondRoom)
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
//first false,
//adding bools inbefore each room entrence, switch whichever should be activated and
//then make sure to make previous active bool false and redo

/*
enum RoomType
{
    Corridor,
    MainRoom
...
}

Dictionary[RoomType, Room]

dictionary[RoomType.Corridor] => room content
*/

/*

    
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
 
*/