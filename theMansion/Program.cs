using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.Common;
using System.Diagnostics;
using System.Diagnostics.Eventing.Reader;
using System.IO;
using System.Linq;
using System.Net.Configuration;
using System.Net.Http.Headers;
using System.Net.Mail;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Runtime.InteropServices.ComTypes;
using System.Runtime.Remoting.Metadata.W3cXsd2001;
using System.Security.Policy;
using System.Text;
using System.Threading.Tasks;
using static System.Net.Mime.MediaTypeNames;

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
            public string name;
            public bool fragile = false;
            public bool ruined = false;
            public string interactiveElement; //string variable for the name of the interactive element (items, NPCs, for example)
            public string mapName; //string variable for the name of the txt.file with the ASCII version of the room on it.
            public RoomType[] adjacentRooms;
            public string doors; //A line of text listing the location of the doors avaiable to the player to go through ("Leftward door", "Rightward door", "Downward door", and so on)
            public string strangerRiddle;
        }
        class Character
        {
            public int hp;
            public int strength;
            public bool slowedDown = false; // a slowed down character impacts their ability to move through ruined rooms, as it will take twice as long
            public List<string> inventory = new List<string>();
            public List<RoomType> alreadyVisitedRooms = new List<RoomType>(); //
            public RoomType Location = RoomType.EntrenceHall; //Both characters start in the Entrence Hall
            public RoomType PreviousLocation; //Mostly used for ghoul to make sure it does not revisit same room in one go
            public bool hidden = false; //Particular to the interactive pillars in the PillarRoom
        }
        static Random rnd = new Random();
        static int stormEscalation; // Increases with each new movement the player makes, or if the player hides behind the pillar
        //Some strings for formatting:
        static string inwardSpacingForText = "     ";
        static string inwardSpacingForTitles = "                                                       ";
        static string inwardSpacingForStatsDisplay = "                                                                            ";
        static Character player = new Character();
        static Character ghoul = new Character();
        static IDictionary<RoomType, Room> mansion = new Dictionary<RoomType, Room>();
        static RoomType[] potentialFragileRooms = { RoomType.RoomUnderConstruction, RoomType.DiningHall, RoomType.Sickroom, RoomType.Library, RoomType.PillarRoom, RoomType.OrganRoom, RoomType.LampRoom, RoomType.Bedroom, RoomType.PaintingRoom, RoomType.AquariumRoom, RoomType.Garden };
        static RoomType[] downstairsRooms = { RoomType.EntrenceHall, RoomType.RoomUnderConstruction, RoomType.DiningHall, RoomType.Pantry, RoomType.Sickroom, RoomType.RoomLeadingUpstairs, RoomType.Library, RoomType.PillarRoom, RoomType.OrganRoom, RoomType.LampRoom }; //Garden does not count
        static RoomType[] roomsCloseToOrganRoom = { RoomType.EntrenceHall, RoomType.RoomLeadingUpstairs, RoomType.Library, RoomType.PillarRoom, RoomType.LampRoom };
        static RoomType randomDownstairsRoom = downstairsRooms[rnd.Next(1, downstairsRooms.Length)]; //Intentionally excluding EntrenceHall
        static bool bootsAreNotEquipped = true;
        static bool playerIsCloseToOrgan = roomsCloseToOrganRoom.Contains(player.Location);
        static bool roomIsRuined; //for if else statements where the deciding bool identifies the state of a given Character.Location
        static bool playerAndGhoulAreInTheSameRoom = player.Location == ghoul.Location;
        static bool playerAndGhoulAreOneRoomApart;
        static bool ghoulIsCloseToAnOrgan = ghoul.Location == RoomType.OrganRoom || ghoul.PreviousLocation == RoomType.OrganRoom;
        static bool playerHasBeenWarnedAlready = false; // Player should not be warned over and over
        static bool stormHasNotYetEscalated = true; // When false, roughly half the rooms are ruined and the ghoul becomes a threat to the player.
        static bool pillIsTaken = false; //When the player swallows the drug from the sickroom, conditions and a "timer" are activated.  
        static List<RoomType> fragileRooms = new List<RoomType>(); //Rooms that could be ruined but are not always guaranteed to be.
        static void Main(string[] args)
        {

            IEnumerable<RoomType> roomTypes = Enum.GetValues(typeof(RoomType)).Cast<RoomType>();
            string[] names = File.ReadAllLines("names.txt");
            string[] interactiveElements = File.ReadAllLines("interactiveElements.txt");
            string[] mapNames = File.ReadAllLines("maps.txt");
            string[] doors = File.ReadAllLines("doors.txt");
            string[] strangerRiddles = File.ReadAllLines("strangerRiddles.txt");

            int line = 0;
            foreach (RoomType roomType in roomTypes)
            {
                mansion.Add(roomType, new Room());
                mansion[roomType].name = names[line];
                mansion[roomType].interactiveElement = interactiveElements[line];
                mansion[roomType].mapName = mapNames[line];
                mansion[roomType].adjacentRooms = AdjacentRooms(roomType);
                mansion[roomType].doors = doors[line];
                mansion[roomType].strangerRiddle = strangerRiddles[line]; line++;
            }

            playerAndGhoulAreOneRoomApart = mansion[player.Location].adjacentRooms.Contains(ghoul.Location);
            roomIsRuined = mansion[player.Location].ruined == true;

            GameStart();
        }

        //The following couple of methods specialize in printing generic pieces of text or preparing frameworks for formatting a string.
        static void PrintEmptyScreen()
        {
            for (int i = 0; i < 11; i++) { Console.WriteLine(); }
        }
        static void NotAnOption() //Generic text output for whenever the player input doesn't do anything
        {
            Console.Clear(); RoomPrintOut(); PrintEllipsis(false);
            PressEnterToContinue(); FormattingAndText(1, "I'm not sure what it is you want.");
            PressEnterToContinue(); Console.Clear();
        }
        static void ItemCannotBeUsed(string item)
        {
            Console.Clear(); RoomPrintOut(); PrintEllipsis(false);
            PressEnterToContinue(); FormattingAndText(1, "The " + item + " doesn't appear to be of much use right now. . .");
            PressEnterToContinue();
        }
        static void FormattingAndText(int amountOfSpace, string text) //Standard format for text output
        {
            for (int i = 0; i < amountOfSpace; i++) { Console.Write(inwardSpacingForText); }
            Console.WriteLine(text); Console.WriteLine();
        }
        static void PrintEllipsis(bool exclamationPoint)
        {
            Console.WriteLine();
            string ellipsis = ". . ."; if (exclamationPoint) { ellipsis = ". . .!"; }
            Console.WriteLine(inwardSpacingForText + ellipsis); Console.WriteLine();
        }
        static void PressEnterToContinue() //Halts the next screen unless the player presses enter
        {
            while (Console.ReadKey().Key != ConsoleKey.Enter) { }
        }
        static void PrintOutMap()
        {
            string txtDocForMap = "firstFloorMap.txt";
            string mapTitle = "FIRST FLOOR";

            char playerInput = '1';

            while (playerInput == '1')
            {
                Console.Clear(); Console.WriteLine();
                Console.WriteLine(inwardSpacingForTitles + mapTitle);

                foreach (string line in File.ReadAllLines(txtDocForMap))
                {
                    Console.WriteLine(inwardSpacingForText + inwardSpacingForText + inwardSpacingForText + line);
                }

                Console.WriteLine();
                FormattingAndText(3, "1 > View other floor");
                FormattingAndText(3, "0 > Exit the map");

                playerInput = Console.ReadKey().KeyChar;

                if (playerInput == '1')
                {
                    switch (mapTitle)
                    {
                        case "FIRST FLOOR":
                            txtDocForMap = "secondFloorMap.txt"; mapTitle = "SECOND FLOOR"; break;
                        case "SECOND FLOOR":
                            txtDocForMap = "firstFloorMap.txt"; mapTitle = "FIRST FLOOR"; break;

                    }
                }
            }
        }

        //The next couple of methods provide with setup before game starts
        static RoomType[] AdjacentRooms(RoomType roomType) //Applies adjacent rooms to each room.
        {
            RoomType[] specificAdjacentRooms = new RoomType[] { };

            switch (roomType)
            {
                case RoomType.Outside: specificAdjacentRooms = new[] { RoomType.EntrenceHall }; break;
                case RoomType.EntrenceHall: specificAdjacentRooms = new[] { RoomType.RoomUnderConstruction, RoomType.Outside, RoomType.LampRoom }; break;
                case RoomType.RoomUnderConstruction: specificAdjacentRooms = new[] { RoomType.DiningHall, RoomType.Garden, RoomType.EntrenceHall }; break;
                case RoomType.DiningHall: specificAdjacentRooms = new[] { RoomType.Pantry, RoomType.Sickroom, RoomType.RoomUnderConstruction }; break;
                case RoomType.Pantry: specificAdjacentRooms = new[] { RoomType.DiningHall }; break;
                case RoomType.Garden: specificAdjacentRooms = new[] { RoomType.Sickroom, RoomType.RoomUnderConstruction }; break;
                case RoomType.Sickroom: specificAdjacentRooms = new[] { RoomType.DiningHall, RoomType.Garden, RoomType.RoomLeadingUpstairs }; break;
                case RoomType.RoomLeadingUpstairs: specificAdjacentRooms = new[] { RoomType.Sickroom, RoomType.Library, RoomType.RoomLeadingDownstairs }; break;
                case RoomType.Library: specificAdjacentRooms = new[] { RoomType.RoomLeadingUpstairs, RoomType.OrganRoom, RoomType.PillarRoom }; break;
                case RoomType.PillarRoom: specificAdjacentRooms = new[] { RoomType.LampRoom, RoomType.Library }; break;
                case RoomType.OrganRoom: specificAdjacentRooms = new[] { RoomType.Library, RoomType.LampRoom }; break;
                case RoomType.LampRoom: specificAdjacentRooms = new[] { RoomType.EntrenceHall, RoomType.OrganRoom, RoomType.PillarRoom }; break;
                case RoomType.RoomLeadingDownstairs: specificAdjacentRooms = new[] { RoomType.ToyRoom, RoomType.StrangerRoom, RoomType.PipeRoom, RoomType.RoomLeadingUpstairs }; break;
                case RoomType.ToyRoom: specificAdjacentRooms = new[] { RoomType.Bedroom, RoomType.RoomLeadingDownstairs }; break;
                case RoomType.Bedroom: specificAdjacentRooms = new[] { RoomType.ToyRoom, RoomType.StrangerRoom }; break;
                case RoomType.StrangerRoom: specificAdjacentRooms = new[] { RoomType.Bedroom, RoomType.RoomLeadingDownstairs, RoomType.PaintingRoom }; break;
                case RoomType.PaintingRoom: specificAdjacentRooms = new[] { RoomType.StrangerRoom, RoomType.PipeRoom }; break;
                case RoomType.PipeRoom: specificAdjacentRooms = new[] { RoomType.RoomLeadingDownstairs, RoomType.PaintingRoom, RoomType.AquariumRoom, RoomType.HoleInTheFloorRoom }; break;
                case RoomType.HoleInTheFloorRoom: specificAdjacentRooms = new[] { RoomType.PipeRoom, randomDownstairsRoom }; break;
                case RoomType.AquariumRoom: specificAdjacentRooms = new[] { RoomType.PipeRoom }; break;
            }

            return specificAdjacentRooms;
        }
        static void DefaultCharacterStats()
        {
            player.hp = 2;
            player.strength = 1;
            player.slowedDown = false;
            player.inventory = null;
            player.alreadyVisitedRooms = null;
            player.hidden = false;
            player.Location = RoomType.EntrenceHall;
            player.PreviousLocation = RoomType.Outside;

            ghoul.slowedDown = false;
            ghoul.hidden = false;
            ghoul.Location = RoomType.EntrenceHall;
            ghoul.PreviousLocation = RoomType.Outside;

        }
        static void Ruins() //This method determines which rooms will have a "fragile status". After the storm escalation, unless otherwise is specified, rooms with a positive fragile status become ruined, which impacts player speed and the printout of the room. 
        {
            //Fisher-Yates shuffle
            int totalForShuffle = potentialFragileRooms.Length;
            while (totalForShuffle > 1)
            {
                int rndForShuffle = rnd.Next(totalForShuffle--);
                RoomType temp = potentialFragileRooms[totalForShuffle];
                potentialFragileRooms[totalForShuffle] = potentialFragileRooms[rndForShuffle];
                potentialFragileRooms[rndForShuffle] = temp;
            }

            //Picking the first 6 to be fragile
            for (int i = 0; i < 6; i++)
            {
                mansion[potentialFragileRooms.ElementAt(i)].fragile = true;
                fragileRooms.Add(potentialFragileRooms.ElementAt(i));
            }

            mansion[RoomType.PipeRoom].fragile = true; //Pipe room always starts off as fragile. Can only be prevented from ruin if wrench is found and used in time
            fragileRooms.Add(RoomType.PipeRoom);
        }
        static void Prologue()
        {
            for (int i = 0; i < 5; i++) { Console.WriteLine(); }
            Console.WriteLine(inwardSpacingForTitles + "THE MANSION"); for (int i = 0; i < 5; i++) { Console.WriteLine(); }

            Console.WriteLine(); FormattingAndText(1, "Unless otherwise is specified :");
            FormattingAndText(3, "pressing enter is the default way to progress through screens. . .");

            PressEnterToContinue(); Console.Clear(); PrintEmptyScreen(); PrintEllipsis(false);
            PressEnterToContinue(); FormattingAndText(1, "With worn out knees and freezing hands,");
            PressEnterToContinue(); FormattingAndText(3, "you wander through a storm that has only intensified since noon.");
            PressEnterToContinue(); Console.Clear(); PrintEmptyScreen(); PrintEllipsis(false);
            PressEnterToContinue(); Console.Clear(); PrintEmptyScreen(); PrintEllipsis(true);
            PressEnterToContinue(); FormattingAndText(1, "While standing on a cliff,");
            PressEnterToContinue(); FormattingAndText(1, "you immediately lay your eyes on a mansion.");
            PressEnterToContinue(); FormattingAndText(3, "Lying all alone,");
            PressEnterToContinue(); FormattingAndText(6, "surrounded by an open field.");
            PressEnterToContinue(); Console.Clear(); PrintEmptyScreen(); PrintEllipsis(false);
            PressEnterToContinue(); FormattingAndText(1, "It appears worn out, even from where you're standing.");
            PressEnterToContinue(); Console.Clear(); PrintEmptyScreen(); PrintEllipsis(false);
            PressEnterToContinue(); FormattingAndText(1, "Desperate for shelter, you nonetheless approach it.");
            PressEnterToContinue(); Console.Clear();
        }
        //Gameplay methods
        static void GameStart()
        {
            bool retry = true;
            while (retry)
            {
                DefaultCharacterStats();
                Ruins(); //Determines which rooms will be fragile or potentially ruined
                Prologue();

                stormHasNotYetEscalated = true; stormEscalation = 0;
                player.Location = RoomType.EntrenceHall;
                ghoul.Location = RoomType.EntrenceHall;
                bool playerIsInside = player.Location != RoomType.Outside;
                bool gameOver = player.hp < 1;
                int pillTimer = 3;

                while (playerIsInside && gameOver == false)
                {
                    if (stormHasNotYetEscalated)
                    {
                        int stormCheck = stormEscalation * rnd.Next(0, 3);
                        bool stormHasEscalated = stormCheck > 13;
                        bool stormWarning = stormCheck > 5;
                        if (stormHasEscalated)
                        {
                            stormHasNotYetEscalated = false;
                            foreach (RoomType roomType in fragileRooms)
                            {
                                mansion[roomType].ruined = true;                    //Fragile rooms are now ruined
                                mansion[roomType].interactiveElement = "null";      //Their interactive elements are inaccessible
                                player.alreadyVisitedRooms.Remove(roomType);
                            }      //As they now produce a new room description and not in the same state, descriptions go back to being autoplayed for them.

                            StormExcalationPhaseBeginsText();
                        }
                        else if (stormWarning)
                        {
                            StormWarning();
                        }
                        stormEscalation++;
                    }

                    if (pillIsTaken)
                    {
                        pillTimer--;
                        if (pillTimer == 0)
                        {
                            player.hp = 1;
                            player.strength = 1;
                        }
                    }

                    GameplayLoop();
                    playerIsInside = player.Location != RoomType.Outside;
                    gameOver = player.hp < 1;
                    Console.Clear();
                }
                GameEnd();
                retry = TryAgain(retry);
            }
        }
        static void StormExcalationPhaseBeginsText()
        {
            PrintEmptyScreen(); FormattingAndText(1, "! ! !");

            PressEnterToContinue(); FormattingAndText(1, "The screeches from the windows have managed to pierce the glass!");
            PressEnterToContinue(); FormattingAndText(1, "You immediately fall to the ground!");
            PressEnterToContinue(); FormattingAndText(1, "All around you, you hear floors creaking,");
            FormattingAndText(3, "walls struggling.");
            PressEnterToContinue(); Console.Clear(); PrintEmptyScreen(); PrintEllipsis(true);
            PressEnterToContinue(); FormattingAndText(1, "It is definitely time to leave. . .");
            PressEnterToContinue(); Console.Clear(); PrintEmptyScreen(); Console.WriteLine();
            FormattingAndText(1, "And with the building slowly tearing apart, the matter of your health makes itself known");
            PressEnterToContinue(); Console.Clear();
        }
        static void StormWarning()
        {
            if (playerHasBeenWarnedAlready) { }
            else
            {
                PrintEmptyScreen(); PrintEllipsis(true);

                PressEnterToContinue(); FormattingAndText(1, "The winds are shrieking through the windows, and even moreso than before!");
                PressEnterToContinue(); Console.Clear(); PrintEmptyScreen(); PrintEllipsis(false);
                PressEnterToContinue(); Console.Clear(); PrintEmptyScreen(); Console.WriteLine();
                FormattingAndText(1, "Just how much wear and tear. . .");
                PressEnterToContinue(); FormattingAndText(3, ". . .can this wrecked old place. . .");
                PressEnterToContinue(); FormattingAndText(6, ". . .afford to stomach?");
                PressEnterToContinue(); Console.Clear();
            }

            playerHasBeenWarnedAlready = true;
        }
        static void GameplayLoop()
        {
            if (stormHasNotYetEscalated == false)
            {
                ghoul.Location = NewGhoulLocation();
            }

            RoomPrintOut();
            RoomDescription(false);
            GameplayOptions();
        }
        static RoomType NewGhoulLocation()
        {
            RoomType currentLocation = ghoul.Location;
            ghoul.PreviousLocation = currentLocation;

            int totalAdjacentRooms = mansion[ghoul.Location].adjacentRooms.Length;
            RoomType randomAdjacentRoomToGhoul = mansion[ghoul.Location].adjacentRooms[rnd.Next(0, totalAdjacentRooms)];

            if (ghoul.slowedDown == false)
            {
                if (ghoul.hidden)
                {
                    return RoomType.PillarRoom;
                }
                else if (player.hidden && ghoul.PreviousLocation == RoomType.PillarRoom)
                { //Particular setup for hidings in pillar room
                    bool ghoulSeesPlayer = rnd.Next(0, 6) == 0;
                    if (ghoulSeesPlayer)
                    {
                        ghoul.hidden = true;
                        return RoomType.PillarRoom;
                    }
                    else
                    {
                        return randomAdjacentRoomToGhoul;
                    }
                }
                else if (player.hidden)
                {
                    return randomAdjacentRoomToGhoul;
                }

                else
                { //Default code determing new ghoul.Location

                    int adjacentRoomIndex = 0;

                    bool playerIsOneRoomAway;
                    bool playerIsTwoRoomsAway;

                    if (playerAndGhoulAreInTheSameRoom)
                    {
                        return player.Location;
                    }
                    else
                    {
                        for (int i = adjacentRoomIndex; i < totalAdjacentRooms; i++)
                        {

                            playerIsOneRoomAway = mansion[ghoul.Location].adjacentRooms[adjacentRoomIndex] == player.Location;
                            if (playerIsOneRoomAway)
                            {
                                return player.Location;
                            }
                            adjacentRoomIndex++;
                        }

                        adjacentRoomIndex = 0;

                        for (int i = adjacentRoomIndex; i < totalAdjacentRooms; i++)
                        {

                            playerIsTwoRoomsAway = mansion[player.Location].adjacentRooms.Contains(mansion[ghoul.Location].adjacentRooms[adjacentRoomIndex]);
                            RoomType aRoomNextDoor = mansion[ghoul.Location].adjacentRooms[adjacentRoomIndex];

                            if (playerIsTwoRoomsAway)
                            {
                                return aRoomNextDoor;
                            }
                            adjacentRoomIndex++;
                        }

                        RoomType chosenRoom = new RoomType();

                        for (int i = 1; i > 0; i--)
                        {
                            int ghoulAdjacentMax = mansion[ghoul.Location].adjacentRooms.Length;

                            RoomType oneRoomOver = mansion[ghoul.Location].adjacentRooms[rnd.Next(0, ghoulAdjacentMax)];

                            int oneRoomOverAdjacentMax = mansion[oneRoomOver].adjacentRooms.Length;
                            
                            RoomType twoRoomsOver = mansion[oneRoomOver].adjacentRooms[rnd.Next(oneRoomOverAdjacentMax)];

                            if (twoRoomsOver != ghoul.Location)
                            {
                                chosenRoom = twoRoomsOver;
                            }
                            else
                            {
                                i++;
                            }
                        }

                        return chosenRoom;
                    }
                }
            }
            else
            {
                return ghoul.Location;
            }
        }
        static void RoomPrintOut() //Prints out map of player.Location
        {
            //Local variables:
            int skipVar = 0; //skipVar and takeVar determines where in the specified txt.file to start File.ReadLines(), 
            int takeVar = 5; //since each document usually includes up to four different maps for different scenarios.
            int verticalFormattingForMap = 3;
            int horizontalFormattingForMap = 52;

            roomIsRuined = mansion[player.Location].ruined;
            playerAndGhoulAreInTheSameRoom = player.Location == ghoul.Location;

            bool ghoulIsNotHere = playerAndGhoulAreInTheSameRoom == false;
            bool roomIsNotRuined = roomIsRuined == false;
            bool pipeRoomIsFragileButNotRuined = player.Location == RoomType.PipeRoom && fragileRooms.Contains(RoomType.PipeRoom) && mansion[RoomType.PipeRoom].ruined == false;

            RoomType[] tallRooms = { RoomType.EntrenceHall, RoomType.DiningHall, RoomType.RoomLeadingUpstairs, RoomType.PillarRoom, RoomType.RoomLeadingDownstairs };
            RoomType[] wideRooms = { RoomType.Sickroom, RoomType.Library };

            //Replacing values depending on format of room:
            if (tallRooms.Contains(player.Location))
            {
                takeVar = 9;
                verticalFormattingForMap = 1;
            }
            else if (wideRooms.Contains(player.Location))
            {
                horizontalFormattingForMap = 49;
            }

            //Replacing values determining the print depending either on more general variables (Is the room ruined? Is the ghoul present?) but also more particular cases (Is pipe-room fixed by the wrench? Is ghoul hiding behind the pillar?)
            if (ghoul.hidden) { }
            else if (pipeRoomIsFragileButNotRuined)
            {
                skipVar = 40;
            }
            else if (roomIsNotRuined && playerAndGhoulAreInTheSameRoom)
            {
                skipVar = 10;
            }
            else if (roomIsRuined && ghoulIsNotHere)
            {
                skipVar = 20;
            }
            else if (roomIsRuined && playerAndGhoulAreInTheSameRoom)
            {
                skipVar = 30;
            }

            if (ghoul.hidden) //specific if statement for whenever ghoul hides in pillar room
            {
                skipVar = 0;
            }

            //PrintOut:
            for (int i = 0; i < verticalFormattingForMap; i++)
            {
                Console.WriteLine();
            }
            for (int i = 0; i < takeVar; i++)
            {
                for (int j = 0; j < horizontalFormattingForMap; j++)
                {
                    Console.Write(" ");
                }
                string playerLocationPrintOutLine = File.ReadLines(mansion[player.Location].mapName).Skip(skipVar).Take(1).First();
                Console.WriteLine(inwardSpacingForText + playerLocationPrintOutLine);
                skipVar++;
            }
            for (int i = 0; i < verticalFormattingForMap; i++)
            {
                Console.WriteLine();
            }
        }
        static void GameplayOptions()
        {
            RoomType sameRoomAsBefore = player.Location; RoomType newRoom = player.Location;
            bool playerStaysInRoom = sameRoomAsBefore == newRoom;


            while (playerStaysInRoom)
            {
                Console.Clear(); RoomPrintOut(); Console.WriteLine();
                FormattingAndText(1, "What now?");
                Console.WriteLine();
                FormattingAndText(3, "1 > Head your way to adjacent room");
                FormattingAndText(3, "2 > Use item");

                bool roomHasInteractiveElement = mansion[player.Location].interactiveElement != "null" && ghoul.Location != RoomType.StrangerRoom;
                if (roomHasInteractiveElement)
                {
                    FormattingAndText(3, "3 > Inspect the " + mansion[player.Location].interactiveElement);
                }

                if (stormHasNotYetEscalated == false)
                {
                    PrintPlayerStats();
                }
                else
                {
                    for (int i = 0; i < 4; i++) { Console.WriteLine(); }
                }

                FormattingAndText(3, "0 > Get description of room again");

                char playerChoice = Console.ReadKey().KeyChar;
                switch (playerChoice)
                {
                    case '1': Console.Clear(); RouteForNewPlayerLocation(); break;
                    case '2': Console.Clear(); AccessInventory(); break;
                    case '3':
                        Console.Clear();
                        if (roomHasInteractiveElement)
                        {
                            InteractiveElement();
                        }
                        else { NotAnOption(); }
                        break;
                    case '0': Console.Clear(); RoomPrintOut(); RoomDescription(true); break;
                    default: NotAnOption(); break;
                }
                newRoom = player.Location;
                playerStaysInRoom = sameRoomAsBefore == newRoom;
            }
        }
        static void PrintPlayerStats() //Is first printed out when storm is escalating, and the player character becomes more concerned about their health
        {
            string[] playerStatsDisplay = File.ReadAllLines("PrintPlayerStats.txt");

            Console.WriteLine(inwardSpacingForStatsDisplay + playerStatsDisplay[0]);
            Console.WriteLine(inwardSpacingForStatsDisplay + playerStatsDisplay[1] + player.hp + "  │");
            Console.WriteLine(inwardSpacingForStatsDisplay + playerStatsDisplay[2] + player.strength + "  │");
            Console.WriteLine(inwardSpacingForStatsDisplay + playerStatsDisplay[3]);
        }
        static void RouteForNewPlayerLocation()
        {
            RoomPrintOut(); Console.WriteLine();
            FormattingAndText(1, "Which way to go?"); Console.WriteLine();

            string[] splitDoors = mansion[player.Location].doors.Split('|'); int choiceNumber = 1;

            foreach (string door in splitDoors) { FormattingAndText(3, choiceNumber + " > " + door); choiceNumber++; }

            FormattingAndText(3, "0 > Stay here"); //Staying is always an option

            char chosenRoom = Console.ReadKey().KeyChar; //Player input
            if (chosenRoom == '0')
            {
                if (player.Location == RoomType.HoleInTheFloorRoom) { NotAnOption(); }
                else { }
            }
            else
            {
                int chosenRoomIndex = chosenRoom - '1';
                Console.WriteLine(chosenRoomIndex);

                bool oneOfTheOptions = chosenRoomIndex >= 0 && chosenRoomIndex < splitDoors.Length;
                if (oneOfTheOptions)
                {
                    if (mansion[player.Location].ruined)
                    {
                        LeavingRuinedRoom();
                    }
                    else if (stormHasNotYetEscalated == false)
                    {
                        CheckForGhoulAttack();
                    }
                    player.Location = mansion[player.Location].adjacentRooms[chosenRoomIndex];
                }
                else
                {
                    NotAnOption();
                }
            }
            Console.Clear();
        }
        static void CheckForGhoulAttack()
        {
            Console.Clear(); RoomPrintOut();
            int attackSuccess = rnd.Next(0, 3);
            playerAndGhoulAreInTheSameRoom = player.Location == ghoul.Location;
            if (playerAndGhoulAreInTheSameRoom && ghoul.slowedDown == false)
            {
                FormattingAndText(1, "The ghoul reaches out for a strike with its sword!");
                PressEnterToContinue();
                switch (attackSuccess)
                {
                    case 2:
                        FormattingAndText(3, "and lands a brutal hit on you!");
                        if (player.hp == 1) { player.hp = 0; }
                        else { player.hp = player.hp - 2; }
                        break;
                    case 1: FormattingAndText(3, "and lands a hit on you!"); player.hp = player.hp - 1; break;
                    case 0: FormattingAndText(3, "and just barely misses!"); break;
                }
                PressEnterToContinue();
            }
        }
        static void AccessInventory()
        {
            Console.Clear(); RoomPrintOut();
            if (!player.inventory.Any())
            {
                PrintEllipsis(false);
                PressEnterToContinue(); FormattingAndText(1, "You don't carry any items right now.");
                PressEnterToContinue();
            }
            else
            {
                int itemNumber = 1;

                FormattingAndText(1, "Your inventory currently consists of:");
                Console.WriteLine();
                foreach (string item in player.inventory)
                {
                    FormattingAndText(3, itemNumber + " > " + item);
                    itemNumber++;
                }
                if (stormHasNotYetEscalated == false)
                {
                    PrintPlayerStats();
                }
                else
                {
                    for (int i = 0; i < 4; i++) { }
                    Console.WriteLine();
                }
                Console.WriteLine(); FormattingAndText(1, "0 > Exit inventory");

                char chosenItemChar = Console.ReadKey().KeyChar; bool exitInventory = chosenItemChar == '0';
                if (exitInventory) { }
                else
                {
                    int chosenItemIndex = chosenItemChar - '1';
                    string chosenItem = player.inventory.ElementAt(chosenItemIndex);
                    Console.Clear(); RoomPrintOut();
                    FormattingAndText(1, "Use the " + chosenItem + "?"); Console.WriteLine();
                    FormattingAndText(3, "1 > Yes");
                    FormattingAndText(3, "2 > No");

                    char confirmation = Console.ReadKey().KeyChar; bool confirmedForUse = confirmation == '1';
                    if (confirmedForUse)
                    {
                        UsingItem(chosenItem);
                    }
                }
            }
        }
        static void LeavingRuinedRoom()
        {
            Console.Clear(); RoomPrintOut();
            FormattingAndText(1, "This room is a mess, and a bit difficult to get through. . !");
            PressEnterToContinue();

            if (bootsAreNotEquipped)
            {
                ghoul.Location = NewGhoulLocation();
                PressEnterToContinue(); Console.Clear(); RoomPrintOut();
                playerAndGhoulAreInTheSameRoom = player.Location == ghoul.Location;
                if (playerAndGhoulAreInTheSameRoom)
                {
                    if (player.Location != ghoul.PreviousLocation)
                    {
                        FormattingAndText(1, "! ! !");
                        PressEnterToContinue(); FormattingAndText(1, "An armored ghoul is in the room with you!");
                    }
                    CheckForGhoulAttack();
                }
            }
            if (player.hp > 0)
            {
                FormattingAndText(1, "But you manage to get out of there!");
            }
            PressEnterToContinue();
        }
        static void UsingItem(string chosenItem) //Executes effect based on what item it is
        {
            bool playerIsReadyToFixThePipes = player.Location == RoomType.PipeRoom && mansion[RoomType.PipeRoom].ruined == false && mansion[RoomType.PipeRoom].fragile;
            bool paintingAlreadyDestroyed = mansion[RoomType.PaintingRoom].interactiveElement == "null" && player.Location != RoomType.PaintingRoom;
            playerAndGhoulAreInTheSameRoom = player.Location == ghoul.Location;

            switch (chosenItem)
            {

                case "wrench":
                    if (playerIsReadyToFixThePipes)
                    {
                        mansion[RoomType.PipeRoom].fragile = false;
                        fragileRooms.Remove(RoomType.PipeRoom);
                        Console.Clear(); RoomPrintOut(); PressEnterToContinue();
                        FormattingAndText(1, "You managed to fix the pipes!");
                        PressEnterToContinue();
                    }

                    else if (playerAndGhoulAreInTheSameRoom)
                    {  //Low chance of slowing down the ghoul
                        PressEnterToContinue(); Console.Clear(); RoomPrintOut();
                        PressEnterToContinue(); FormattingAndText(1, "You threw the wrench at the ghoul!");
                        if (rnd.Next(0, 10) == 9)
                        {
                            ghoul.slowedDown = true;
                            FormattingAndText(3, "And you managed to hit it!");
                        }
                        else
                        {
                            FormattingAndText(3, ". . . But your aim is poor. . .");
                        }

                        player.inventory.Remove("wrench");
                        PressEnterToContinue();
                    }

                    else { ItemCannotBeUsed("wrench"); }
                    break;

                case "can of beans":

                    player.hp++; player.strength++;
                    Console.Clear(); RoomPrintOut();
                    FormattingAndText(1, "You ate some of the beans.");
                    player.inventory.Remove("can of beans"); break;

                case "pill bottle":

                    Console.Clear(); RoomPrintOut();
                    pillIsTaken = true;
                    player.strength = 2;
                    player.hp = 4;

                    FormattingAndText(1, "You gulped down one of the pills.");
                    PressEnterToContinue(); Console.Clear(); RoomPrintOut(); PrintEllipsis(false);
                    PressEnterToContinue(); Console.Clear(); RoomPrintOut();
                    FormattingAndText(1, "Okay, maybe more than one. . .");
                    PressEnterToContinue();
                    player.inventory.Remove("pill bottle"); break;

                case "map": PrintOutMap(); break;

                case "working boots":

                    Console.Clear(); RoomPrintOut(); Console.WriteLine();
                    player.inventory.Remove("working boots"); bootsAreNotEquipped = false;
                    FormattingAndText(1, "You equipped the boots!");
                    PressEnterToContinue(); break;

                case "baseball bat":
                    if (playerAndGhoulAreInTheSameRoom && paintingAlreadyDestroyed)
                    {

                        FormattingAndText(1, "You go for an offensive swing with the bat. . .!");

                        if (player.strength > 1 && rnd.Next(0, 10) > 2 || player.strength == 1 && rnd.Next(0, 5) > 2)
                        {

                            ghoul.slowedDown = true;
                            PressEnterToContinue(); Console.Clear(); RoomPrintOut(); PrintEllipsis(false);
                            FormattingAndText(1, "You hit the ghoul!");
                            PressEnterToContinue(); FormattingAndText(1, "It appears to be distracted for now. . .");
                            PressEnterToContinue(); Console.Clear(); RoomPrintOut(); PrintEllipsis(false);
                            PressEnterToContinue(); Console.Clear(); RoomPrintOut();
                            FormattingAndText(1, "But for how long?");
                        }
                        else
                        {
                            PressEnterToContinue(); FormattingAndText(1, ". . . and you missed!");
                        }
                        if (player.strength == 1 && rnd.Next(0, 6) > 2)
                        {
                            player.inventory.Remove("baseball bat");
                            PressEnterToContinue(); Console.Clear(); RoomPrintOut(); PrintEllipsis(true);
                            FormattingAndText(1, "You trembled and dropped the bat!");
                            PressEnterToContinue();
                        }
                    }
                    else if (player.Location == RoomType.PaintingRoom)
                    {
                        FormattingAndText(1, "You go for a swing against the painting!");
                        FormattingAndText(3, "It fell to the floor!");

                        mansion[RoomType.PaintingRoom].interactiveElement = "null";
                        mansion[RoomType.PaintingRoom].ruined = true;
                        mansion[RoomType.DiningHall].fragile = false;
                    }
                    else
                    {
                        ItemCannotBeUsed(chosenItem);
                    }
                    break;

                case "teddy bear":
                    FormattingAndText(1, "It is as though this little bear is stuck to you.");
                    PressEnterToContinue(); break;
            }
        }
        static void InteractiveElement() //Covers grabable items not yet picked up, things to inspect or interact with characters to speak to. Mainly prints out descriptions but also refers to related methods further below
        {
            Console.Clear(); RoomPrintOut();
            string interactiveElement = mansion[player.Location].interactiveElement;
            switch (interactiveElement)
            {
                case "armor":
                    PrintEllipsis(false);
                    PressEnterToContinue(); FormattingAndText(1, "While this abode in general seems old-timey,");
                    PressEnterToContinue(); FormattingAndText(1, "it doesn't make this suit of armor feel less out of place.");
                    PressEnterToContinue(); FormattingAndText(1, "Why is this here?");
                    PressEnterToContinue(); Console.Clear(); RoomPrintOut(); PrintEllipsis(false);
                    PressEnterToContinue(); Console.Clear(); RoomPrintOut(); Console.WriteLine();
                    FormattingAndText(1, "Isn't this a pretty forboading way. . .");
                    PressEnterToContinue(); FormattingAndText(3, ". . . of saying 'welcome'?"); break;

                case "ladder":
                    Console.WriteLine();
                    FormattingAndText(1, "You find a wrench balancing on one of the steps. It's very rusty but could still be of use.");
                    PressEnterToContinue(); Console.Clear(); RoomPrintOut();
                    PickedUp("wrench"); break;

                case "table cloth":
                    Console.WriteLine();
                    FormattingAndText(1, "Despite the dust that the tablecloth has collected, ");
                    PressEnterToContinue(); FormattingAndText(1, "you manage to spot a scribble and start reading it.");
                    PressEnterToContinue(); Console.Clear(); RoomPrintOut(); PrintEllipsis(false);
                    PressEnterToContinue(); Console.Clear(); RoomPrintOut();
                    FormattingAndText(1, "“If I pass,");
                    PressEnterToContinue(); FormattingAndText(3, "it is the man in the hat.");
                    PressEnterToContinue(); FormattingAndText(1, "Break his spirit,");
                    PressEnterToContinue(); FormattingAndText(3, "and this room...");
                    PressEnterToContinue(); FormattingAndText(6, "...shall stand.”"); break;

                case "shelf":
                    Console.WriteLine();
                    FormattingAndText(1, "While other pieces of exposed rations have been gnawed at already,");
                    PressEnterToContinue(); FormattingAndText(3, "there are also cans of beans in tomato sauce that still remain untouched.");
                    PressEnterToContinue(); Console.Clear(); RoomPrintOut();
                    PickedUp("can of beans"); break;

                case "plum tree":
                    Console.WriteLine();
                    FormattingAndText(1, "Towering over everything else is a plum tree,");

                    if (mansion[player.Location].fragile)
                    {
                        PressEnterToContinue(); FormattingAndText(3, " fragile and hollow-looking.");
                        PressEnterToContinue(); FormattingAndText(1, "It looks like its entire base could snap and fall any second now.");
                    }
                    else
                    {
                        PressEnterToContinue(); FormattingAndText(3, " grand and sturdy-looking.");
                        PressEnterToContinue(); FormattingAndText(1, "Despite the heavy storm, it remains remarkably still.");
                        PressEnterToContinue(); FormattingAndText(1, "If only it was plum season. There are no fruits to be found.");
                    }
                    break;

                case "medicine cabinet":
                    Console.WriteLine();
                    FormattingAndText(1, "Every container you find appears completely empty, aside from this one bottle of pills.");
                    PressEnterToContinue(); FormattingAndText(1, "On its label you read:");
                    PressEnterToContinue(); FormattingAndText(3, @"“With the highest highs. . .");
                    PressEnterToContinue(); FormattingAndText(6, @". . .come the lowest lows”.");
                    PressEnterToContinue(); Console.Clear(); RoomPrintOut();
                    PickedUp("pill bottle"); break;

                case "paper scroll":
                    Console.WriteLine();
                    FormattingAndText(1, "Lying against the books under the section with local literature. . .");
                    PressEnterToContinue(); FormattingAndText(3, ". . . you find a rolled up paper scroll, held beautifully together. . .");
                    PressEnterToContinue(); FormattingAndText(6, " by an emerald-colored string.");
                    PressEnterToContinue(); Console.Clear(); RoomPrintOut();
                    FormattingAndText(1, "You release the carefully constructed knot,");
                    PressEnterToContinue(); FormattingAndText(3, "(and mournfully so)");
                    PressEnterToContinue(); FormattingAndText(1, "to see what is printed on the inside. . .");
                    PressEnterToContinue(); Console.Clear(); RoomPrintOut(); PrintEllipsis(false);
                    PressEnterToContinue(); Console.Clear(); RoomPrintOut(); PrintEllipsis(true);
                    PressEnterToContinue(); FormattingAndText(1, "It's a map! Of the mansion? It must be. . .");
                    PressEnterToContinue(); Console.Clear(); RoomPrintOut();
                    PickedUp("map"); break;

                case "pillars":
                    Console.WriteLine();
                    FormattingAndText(1, "The two concrete pillars are excessively large");
                    PressEnterToContinue(); FormattingAndText(3, "to the point of being distracting. . .");
                    if (stormHasNotYetEscalated == false)
                    {
                        PressEnterToContinue(); FormattingAndText(1, "You could probably hide behind one of them!");
                        PressEnterToContinue(); HideBehindPillar();
                    }
                    break;

                case "organ":
                    Console.WriteLine();
                    FormattingAndText(1, "You press down some keys on the organ. . .");
                    PressEnterToContinue(); Console.Clear(); RoomPrintOut();
                    foreach (string line in File.ReadAllLines("musicNotes.txt"))
                    {
                        FormattingAndText(1, line);
                    }
                    PressEnterToContinue(); Console.Clear(); RoomPrintOut(); PrintEllipsis(false);
                    PressEnterToContinue(); Console.Clear(); RoomPrintOut();
                    FormattingAndText(1, "It's still in tune."); break;
                case "cupboard":
                    Console.WriteLine();
                    FormattingAndText(1, "There's a small cupboard on the floor.");
                    PressEnterToContinue(); FormattingAndText(1, "Curious about its contents, you open and take a look inside. . .");
                    PressEnterToContinue(); Console.Clear(); RoomPrintOut(); PrintEllipsis(false);
                    PressEnterToContinue(); FormattingAndText(1, "There is a pair of working boots in here. . .");
                    PressEnterToContinue(); FormattingAndText(3, "quite sturdy. . .");
                    PressEnterToContinue(); FormattingAndText(1, "And appropriate for messy terrains");
                    PressEnterToContinue(); Console.Clear(); RoomPrintOut();
                    PickedUp("working boots"); break;

                case "balcony":
                    Console.WriteLine();
                    FormattingAndText(1, "You take a couple steps closer. . .");
                    PressEnterToContinue(); FormattingAndText(3, ". . . and take a glance . . .");
                    PressEnterToContinue(); FormattingAndText(6, ". . . over the balcony edge . . .");
                    PressEnterToContinue(); PrintEllipsis(false);
                    PressEnterToContinue(); Console.Clear();

                    if (BalconyView())
                    {
                        PrintEllipsis(true);
                        PressEnterToContinue(); FormattingAndText(1, "You see an armored ghoul, wandering about downstairs!");
                    }
                    else PressEnterToContinue(); FormattingAndText(1, "Pretty unnoteworthy, that room downstairs. . .");
                    PressEnterToContinue(); FormattingAndText(3, ". . .aside from the massive staircase. I guess."); break;

                case "toy box":
                    Console.WriteLine();
                    FormattingAndText(1, "Immediately, you see a wooden baseball bat laying inside the box");
                    PressEnterToContinue(); FormattingAndText(3, "No doubt, it's capable of causing some great damage");
                    PressEnterToContinue(); Console.Clear(); RoomPrintOut();
                    PickedUp("baseball bat"); break;

                case "teddy bear":
                    PrintEllipsis(false);
                    PressEnterToContinue(); FormattingAndText(1, "There's a teddy bear laying on the ground floor bed");
                    PressEnterToContinue(); Console.Clear(); RoomPrintOut(); PrintEllipsis(false);
                    PressEnterToContinue(); Console.Clear(); RoomPrintOut();
                    FormattingAndText(1, "It is weirdly intimidating. . .");
                    PressEnterToContinue(); Console.Clear(); RoomPrintOut();
                    PickedUp("teddy bear");

                    if (player.inventory.Contains("teddy bear"))
                    {

                        foreach (RoomType roomType in potentialFragileRooms)
                        {
                            mansion[roomType].ruined = true;
                        }

                        mansion[RoomType.PipeRoom].ruined = true;

                        if (stormHasNotYetEscalated)
                        {
                            stormHasNotYetEscalated = false;
                            StormExcalationPhaseBeginsText();
                            Console.Clear(); RoomPrintOut(); PrintEllipsis(true);
                        }
                        else
                        {
                            Console.Clear(); RoomPrintOut(); PrintEllipsis(true);
                            PressEnterToContinue(); FormattingAndText(1, "The windows shriek even further!");
                            PressEnterToContinue(); FormattingAndText(1, "It is as though the bedroom has been turned upside down from the storm!");
                        }

                        player.hp++;
                        player.strength++;
                    }
                    break;

                case "stranger in the chair": StrangerMonologue(); break;
                case "painting":
                    PrintEllipsis(false);
                    PressEnterToContinue(); FormattingAndText(1, "There's a painting on the wall, depicting a man, ");
                    PressEnterToContinue(); FormattingAndText(3, "dressed in a large black coat");
                    PressEnterToContinue(); FormattingAndText(6, "and a tall hat.");
                    PressEnterToContinue(); Console.Clear(); RoomPrintOut();
                    PressEnterToContinue(); FormattingAndText(1, "Hmm. . ."); break;
                case "hole":
                    PrintEllipsis(false);
                    PressEnterToContinue(); FormattingAndText(1, "You try to get a glance of what's beneath the hole,");
                    PressEnterToContinue(); FormattingAndText(1, "but the craggled teardown of the floor obstructs your view.");
                    PressEnterToContinue(); Console.Clear(); RoomPrintOut();
                    FormattingAndText(1, "No doubt, if you were to force yourself through, it would hurt you!"); break;
                case "aquarium":
                    PrintEllipsis(false);
                    PressEnterToContinue(); Console.Clear(); RoomPrintOut();
                    FormattingAndText(1, "It's an aquarium.");
                    PressEnterToContinue(); Console.Clear(); RoomPrintOut(); PrintEllipsis(false);
                    PressEnterToContinue(); Console.Clear(); RoomPrintOut();
                    FormattingAndText(1, "Why."); break;
            }
            PressEnterToContinue();
        }
        static void PickedUp(string item) //Generic code for picking up items for the player's inventory
        {
            Console.WriteLine(); FormattingAndText(1, "Pick up " + item + "?");
            Console.WriteLine(); FormattingAndText(3, "1 > Yes");
            FormattingAndText(3, "2 > No");

            if (Console.ReadKey().KeyChar == '1')
            {
                player.inventory.Add(item);
                mansion[player.Location].interactiveElement = "null";

                Console.Clear(); RoomPrintOut(); Console.WriteLine();
                FormattingAndText(1, "You added the " + item + " to your inventory.");
            }
            else
            {
                Console.Clear(); RoomPrintOut();
                FormattingAndText(1, "You leave the " + item + " behind.");
            }
        }

        //The following couple of methods going forward have more specialized codes for more specific element interactions
        static void HideBehindPillar()
        {
            FormattingAndText(1, "1 > Let's hide!");
            FormattingAndText(1, "2 > Let's not");
            char playerInput = Console.ReadKey().KeyChar;

            if (playerInput == '1')
            {
                player.hidden = true;
                while (player.hidden)
                {
                    ghoul.Location = NewGhoulLocation();
                    Console.Clear(); RoomPrintOut(); PrintEllipsis(false);

                    PressEnterToContinue(); Console.Clear(); RoomPrintOut(); Console.WriteLine();
                    FormattingAndText(1, "Continue hiding?");
                    FormattingAndText(3, "1 > Yes");
                    FormattingAndText(3, "2 > No");

                    playerInput = Console.ReadKey().KeyChar;
                    if (playerInput == '2') { player.hidden = false; }
                    else { ghoul.Location = NewGhoulLocation(); }
                    Console.Clear(); RoomPrintOut(); PressEnterToContinue();
                }
                if (ghoul.hidden)
                {
                    ghoul.hidden = false;
                    Console.Clear(); RoomPrintOut(); Console.WriteLine(inwardSpacingForText + "! ! !");
                    FormattingAndText(1, "The ghoul arrives from behind the other pillar!");
                    PressEnterToContinue();
                }
            }
        }
        static bool BalconyView()
        {
            bool ghoulIsBelow = ghoul.Location == RoomType.RoomLeadingUpstairs;

            int skipVar = 0; int takeVar = 9; //takeVar is always 4 here, because RoomLeadingUpstairs is a tall room
            int verticalFormattingForMap = 1;
            int horizontalFormattingForMap = 52;

            if (ghoulIsBelow)
            {
                skipVar = 10;
            }

            //For printing out specific room
            for (int i = 0; i < verticalFormattingForMap; i++) { Console.WriteLine(); }

            for (int i = 0; i < takeVar; i++)
            {
                for (int j = 0; j < horizontalFormattingForMap; j++) { Console.Write(" "); }
                string balconyView = File.ReadLines(mansion[RoomType.RoomLeadingUpstairs].mapName).Skip(skipVar).Take(1).First();
                Console.WriteLine(inwardSpacingForText + balconyView);
                skipVar++;
            }
            for (int i = 0; i < verticalFormattingForMap; i++)
            {
                Console.WriteLine();
            }
            return ghoulIsBelow;
        }
        static void StrangerMonologue() //“”
        {
            if (player.inventory.Contains("teddy bear"))
            {
                Console.WriteLine();
                FormattingAndText(1, "“AAAAAAAAAGHHH!!”");
                PressEnterToContinue(); Console.Clear(); RoomPrintOut(); Console.WriteLine();
                                        FormattingAndText(1, "You try to reach out to the stranger in the chair. . .");
                PressEnterToContinue(); Console.Clear(); RoomPrintOut(); Console.WriteLine(); FormattingAndText(1, "But he's bust screaming his lungs out!");
                PressEnterToContinue(); 
            }
            else
            {
                string[] strangerRiddle = new string[3];
                Console.WriteLine();
                FormattingAndText(1, "You manage to get the attention of the stranger in the rustic looking chair.");
                PressEnterToContinue(); Console.Clear(); RoomPrintOut(); Console.WriteLine();
                FormattingAndText(1, "“What in the name of Deligny-”");
                PressEnterToContinue(); Console.Clear(); RoomPrintOut(); Console.WriteLine(); FormattingAndText(1, "“. . .”");
                PressEnterToContinue(); Console.Clear(); RoomPrintOut(); Console.WriteLine();
                FormattingAndText(1, "“Some young morons really have too much time on their hands huh?”");
                PressEnterToContinue(); FormattingAndText(3, "“Walking around in a place like this...”");
                PressEnterToContinue(); Console.Clear(); RoomPrintOut(); Console.WriteLine(); FormattingAndText(1, ". . .");
                PressEnterToContinue(); Console.Clear(); RoomPrintOut(); Console.WriteLine();
                FormattingAndText(1, "“Though to be frank,”");
                PressEnterToContinue(); FormattingAndText(3, "“and Frank's my name. . .”");
                PressEnterToContinue(); FormattingAndText(1, "“I'd leave if I were you.”");
                PressEnterToContinue(); Console.Clear(); RoomPrintOut(); Console.WriteLine();
                FormattingAndText(1, "“This mansion in particular is dangerous.”");
                PressEnterToContinue(); FormattingAndText(1, "“I grow familiar with its ailements like I do my own. . .”");
                PressEnterToContinue(); Console.Clear(); RoomPrintOut(); Console.WriteLine();
                FormattingAndText(1, "“Listen here, and do so with care,”");

                foreach (RoomType roomType in fragileRooms)
                {
                    strangerRiddle = mansion[roomType].strangerRiddle.Split(',');

                    Console.Clear(); RoomPrintOut(); Console.WriteLine();

                    FormattingAndText(1, "“" + strangerRiddle[0] + "”");
                    PressEnterToContinue(); FormattingAndText(3, "“" + strangerRiddle[1] + "”");
                    PressEnterToContinue(); FormattingAndText(6, "“" + strangerRiddle[2] + "”");
                    PressEnterToContinue();
                }


                Console.Clear(); RoomPrintOut(); PrintEllipsis(false);
                PressEnterToContinue(); Console.Clear(); RoomPrintOut(); Console.WriteLine();
                FormattingAndText(1, "“Now scram!”");
                PressEnterToContinue(); FormattingAndText(1, "“A monster resides in this very house!”");
                PressEnterToContinue();
            }
        }
        static void GameEnd()
        {
            PrintEmptyScreen();

            if (player.hp == 0)
            {
                FormattingAndText(1, "Game over.");
                PressEnterToContinue();
            }
            else
            {
                if (player.inventory.Contains("teddy bear"))
                {
                    FormattingAndText(1, "You manage to escape the mansion in time!");
                    PressEnterToContinue(); Console.Clear(); PrintEmptyScreen();
                    FormattingAndText(1, "Never intending on returning, you manage to find another place to stay for the night anyhow!");
                    PressEnterToContinue(); Console.Clear(); PrintEmptyScreen();
                    FormattingAndText(1, "Quite rundown, ");
                    PressEnterToContinue(); FormattingAndText(3, "very obscured from afar");
                    PressEnterToContinue(); FormattingAndText(6, "and yet more than servicable. . .");
                    PressEnterToContinue(); Console.Clear(); PrintEmptyScreen(); PrintEllipsis(false);
                    PressEnterToContinue(); Console.Clear(); PrintEmptyScreen();
                    FormattingAndText(1, "The next morning. . .");
                    PressEnterToContinue(); FormattingAndText(3, "You wake up");
                    PressEnterToContinue(); FormattingAndText(6, "To a raspy, struggling voice. . .");
                    PressEnterToContinue(); Console.Clear(); PrintEmptyScreen();
                    FormattingAndText(1, "“. . .Where in the name of Deligny have you brought me!?”");
                    PressEnterToContinue(); Console.Clear(); PrintEmptyScreen(); PrintEllipsis(true);
                    PressEnterToContinue(); Console.Clear(); PrintEmptyScreen();
                    FormattingAndText(1, "The teddy bear!");
                    PressEnterToContinue(); FormattingAndText(1, "It's speaking!");
                    PressEnterToContinue();
                }
                else
                {
                    if (stormHasNotYetEscalated)
                    {
                        FormattingAndText(1, "Despite the severity of the storm, the mansion leaves you suspicous enough to get out of there. . .");
                        PressEnterToContinue(); FormattingAndText(1, "You head out early,");
                    }
                    else
                    {
                        FormattingAndText(1, "After struggling for some time, you finally head out the entrence door!");
                        PressEnterToContinue(); FormattingAndText(1, "The storm has calmed down by now. . .");
                        PressEnterToContinue();
                        PressEnterToContinue(); FormattingAndText(1, "You head out,");
                    }

                    PressEnterToContinue(); FormattingAndText(1, "in hope of finding somewhere else to stay for the night. . .");
                    PressEnterToContinue(); Console.Clear(); PrintEmptyScreen(); PrintEllipsis(false);
                    PressEnterToContinue(); Console.Clear(); PrintEmptyScreen();
                    FormattingAndText(1, "with no such luck. . .");
                }
            }

            PressEnterToContinue(); FormattingAndText(1, "Never again will you visit that wretched house!");
            PressEnterToContinue(); Console.Clear(); PrintEmptyScreen(); PrintEllipsis(false);
            PressEnterToContinue();
        }
        static bool TryAgain(bool retry)
        {
            string tryAgain = "Try Again?";

            if (player.hp > 0) { tryAgain = "Surely not?"; }

            Console.Clear(); PrintEmptyScreen();

            FormattingAndText(1, tryAgain);
            FormattingAndText(3, "1 > Let's not try again");
            FormattingAndText(3, "2 > Let's try again!");


            int playerInt = 3;
            bool notanOption = playerInt > 2 || playerInt < 0;

            while (notanOption)
            {
                char playerInput = Console.ReadKey().KeyChar;
                playerInt = playerInput - '0';
                notanOption = playerInt > 2 && playerInt < 1;

                switch (playerInput)
                {
                    case '1': retry = false; break;
                    case '2': retry = true; Console.Clear(); break;
                    default: break;
                }
            }
            return retry;
        }
        static void RoomDescription(bool playerWantsDescription) // (For specific room descriptions, see the very bottom of this project file's code)
        {
            bool playerHasAlreadyBeenHere = player.alreadyVisitedRooms.Contains(player.Location);

            if (playerHasAlreadyBeenHere == false || playerHasAlreadyBeenHere && playerWantsDescription)
            {
                player.alreadyVisitedRooms.Add(player.Location);

                if (mansion[player.Location].ruined && player.Location != RoomType.Garden)
                {    //Print out ". . .!" for ruined rooms. Garden is excluded here, as this Ellipsis is printed no matter what
                    PrintEllipsis(true);
                }

                switch (player.Location)
                {
                    case RoomType.Outside: break;
                    case RoomType.EntrenceHall: EntrenceHall(); break;
                    case RoomType.RoomUnderConstruction: RoomUnderConstruction(); break;
                    case RoomType.DiningHall: DiningHall(); break;
                    case RoomType.Pantry: Pantry(); break;
                    case RoomType.Garden: Garden(); break;
                    case RoomType.Sickroom: Sickroom(); break;
                    case RoomType.RoomLeadingUpstairs: RoomLeadingUpstairs(); break;
                    case RoomType.Library: Library(); break;
                    case RoomType.PillarRoom: PillarRoom(); break;
                    case RoomType.OrganRoom: OrganRoom(); break;
                    case RoomType.LampRoom: LampRoom(); break;
                    case RoomType.RoomLeadingDownstairs: RoomLeadingDownstairs(); break;
                    case RoomType.ToyRoom: ToyRoom(); break;
                    case RoomType.Bedroom: Bedroom(); break;
                    case RoomType.StrangerRoom: StrangerRoom(); break;
                    case RoomType.PaintingRoom: PaintingRoom(); break;
                    case RoomType.PipeRoom: PipeRoom(); break;
                    case RoomType.HoleInTheFloorRoom: HoleInTheFloorRoom(); break;
                    case RoomType.AquariumRoom: AquariumRoom(); break;
                }
            }
            else
            {
                Console.WriteLine();
                FormattingAndText(1, "You are back in the " + mansion[player.Location].name + ".");
                PressEnterToContinue();
            }

            if (playerAndGhoulAreInTheSameRoom && stormHasNotYetEscalated == false)
            {
                Console.Clear(); RoomPrintOut();
                FormattingAndText(1, "! ! !");
                PressEnterToContinue(); FormattingAndText(1, "An armored ghoul is in the room with you!");
                PressEnterToContinue();
            }
            else if (ghoulIsCloseToAnOrgan && playerAndGhoulAreInTheSameRoom == false)
            {
                Console.Clear(); RoomPrintOut();
                PressEnterToContinue(); PrintEllipsis(true);
                PressEnterToContinue(); FormattingAndText(1, "You hear a dreary melody being played.");
                PressEnterToContinue(); FormattingAndText(1, "The layered tones, the dramatic sound. . . No doubt about it. . .");
                PressEnterToContinue(); FormattingAndText(1, "that is the sound of an organ being played!");
                PressEnterToContinue();

                if (playerIsCloseToOrgan)
                {
                    PressEnterToContinue(); FormattingAndText(1, "It's quite loud. It has got to be coming from somewhere nearby. . .");
                    PressEnterToContinue();
                }
            }

            Console.Clear();
        }
        // (!) Every method following this one are of particular text out puts for room descriptions that are printed out whenever RoomDescription() is executed. 
        static void EntrenceHall()
        {
            if (stormHasNotYetEscalated)
            {
                PrintEllipsis(true);
                PressEnterToContinue(); FormattingAndText(1, "After stepping inside,");
                PressEnterToContinue(); FormattingAndText(1, "you’re immediately greeted by a suit of armor");
                PressEnterToContinue(); FormattingAndText(1, "standing upright and still towards the wall furthest away.");
                if (stormEscalation == 0)
                {
                    PressEnterToContinue(); Console.Clear(); RoomPrintOut(); PrintEllipsis(false);
                    PressEnterToContinue(); FormattingAndText(1, "Behind you is the massive entrence door.");
                    PressEnterToContinue(); FormattingAndText(1, "Two wooden doors. . .");
                    PressEnterToContinue(); FormattingAndText(3, "one to the left. . .");
                    PressEnterToContinue(); FormattingAndText(6, "and another to the right. . .");
                    PressEnterToContinue();
                }
            }
            else
            {
                PrintEllipsis(true);
                PressEnterToContinue(); FormattingAndText(1, "The room is surprisingly intact.");
                PressEnterToContinue();
            }

            Console.Clear();
        }
        static void RoomUnderConstruction()
        {

            if (roomIsRuined)
            {
                PressEnterToContinue(); FormattingAndText(1, "After stepping inside, you find a ladder lying across the room.");
                PressEnterToContinue(); FormattingAndText(1, "Many of the wooden floor panels have erupted from the ground,");
                PressEnterToContinue(); FormattingAndText(1, "and inbetween them are what appear to be some tools specialized for carpentry.");
                PressEnterToContinue();
            }
            else
            {
                PressEnterToContinue(); Console.WriteLine();
                FormattingAndText(1, "You find yourself in front of a small hall with a ladder resting on one of its walls.");
                PressEnterToContinue(); Console.Clear(); RoomPrintOut(); Console.WriteLine();
                FormattingAndText(1, "Splints of wood lay across the floor, along with many specialized tools,");
                PressEnterToContinue(); FormattingAndText(3, "Junk that you're just not familiar with. . .");
                PressEnterToContinue(); FormattingAndText(1, "Surely, something was in the process of being fixed,");
                PressEnterToContinue(); FormattingAndText(3, ". . .  though you're clueless as to what.");
                PressEnterToContinue();
            }
        }
        static void DiningHall()
        {
            if (roomIsRuined)
            {
                Console.Clear(); RoomPrintOut();
                FormattingAndText(1, "Pieces of glass crashed about, all across the floor.");
                PressEnterToContinue(); FormattingAndText(1, "Two metal bodies for chandeliers have dropped from the failing ceiling. . .");
                PressEnterToContinue(); FormattingAndText(3, "and onto the tables below.");
                PressEnterToContinue(); Console.Clear(); RoomPrintOut();
                FormattingAndText(1, "Chairs lie down,");
                PressEnterToContinue(); FormattingAndText(3, "plates are broken.");
                PressEnterToContinue(); FormattingAndText(6, "A total mess!");
                PressEnterToContinue();
            }
            else
            {
                PressEnterToContinue(); FormattingAndText(1, "As you enter, a green and blue tapestry,");
                PressEnterToContinue(); FormattingAndText(3, "made more vivid by the radiant chandeliers,");
                PressEnterToContinue(); FormattingAndText(1, "invite you in.");
                PressEnterToContinue(); Console.Clear(); RoomPrintOut(); Console.WriteLine();
                FormattingAndText(1, "There are tables, already set for a dinner meal.");
                PressEnterToContinue(); FormattingAndText(1, "With sets of chairs surrounding them.");
                PressEnterToContinue(); Console.Clear(); RoomPrintOut(); Console.WriteLine();
                FormattingAndText(1, "With only so many chairs,");
                PressEnterToContinue(); FormattingAndText(3, "you’d think they’d share one large table altogether.");
                PressEnterToContinue(); Console.Clear(); RoomPrintOut(); Console.WriteLine();
                FormattingAndText(1, "Maybe the separation is intentional somehow. . .");
                PressEnterToContinue();
            }
        }
        static void Pantry()
        {
            PrintEllipsis(true);
            PressEnterToContinue(); FormattingAndText(1, "As you walk in, you immediately hear a scurry.");
            PressEnterToContinue(); FormattingAndText(1, "A stench of abandoned food immediately invites you in.");
            PressEnterToContinue(); FormattingAndText(1, "Your eye manages to catch a glance at a fat rat, struggling to hide away from the surprise guest.");
            PressEnterToContinue();
        }
        static void Garden()
        {
            PrintEllipsis(true);
            PressEnterToContinue(); FormattingAndText(1, "You struggle to open the door, as the intensifying storm pushes you back!");
            PressEnterToContinue(); FormattingAndText(1, "After struggling some more against the door, you find yourself in an enclosed garden area.");
            PressEnterToContinue();

            if (roomIsRuined)
            {
                FormattingAndText(1, "A massive tree has fallen over from the impact of the storm!");
                PressEnterToContinue(); FormattingAndText(1, "There appear to be some wooden crates for plants right beneath it,");
                PressEnterToContinue(); FormattingAndText(3, "crushed from the impact of the tree, no doubt.");
                PressEnterToContinue();
            }
            else
            {
                FormattingAndText(1, "Wooden crates with soil can be found on the ground,");
                PressEnterToContinue(); FormattingAndText(3, "but with overgrown grass and nestles growing. . .");
                PressEnterToContinue(); FormattingAndText(6, ". . .where greens and vegetables once did.");
                PressEnterToContinue();
            }
        }
        static void Sickroom()
        {
            if (roomIsRuined)
            {
                FormattingAndText(1, "The ceiling appears to have collapsed from the inside,");
                PressEnterToContinue(); FormattingAndText(3, "Turquoise curtains dangle from bead chains that tangle in one another.");
                PressEnterToContinue(); FormattingAndText(6, "An entire cabinet is planted face first onto the floor!");
                PressEnterToContinue();
            }
            else
            {
                FormattingAndText(1, "While the walls are bright white, the lights are very dim.");
                PressEnterToContinue(); FormattingAndText(1, "Still, you can identify much of the surroundings. . .");
                PressEnterToContinue(); Console.Clear(); RoomPrintOut(); Console.WriteLine();
                FormattingAndText(1, "Headlights all across the ceiling. . .");
                PressEnterToContinue(); FormattingAndText(1, "beds lie on a row,");
                PressEnterToContinue(); FormattingAndText(3, "with sets of curtains surrounding them.");
                PressEnterToContinue(); FormattingAndText(1, "Along one wall stands a cabinet.");
                PressEnterToContinue();
            }
        }
        static void RoomLeadingUpstairs()
        {
            FormattingAndText(1, "Before you is a large staircase making its way to the second floor.");
            PressEnterToContinue();
        }
        static void Library()
        {
            if (roomIsRuined)
            {
                FormattingAndText(1, "You find yourself in front of a giant hodgepodge,");
                PressEnterToContinue(); FormattingAndText(3, ". . .of disheveled wooden shelves. . .");
                PressEnterToContinue(); FormattingAndText(6, ". . . and torn paper.");
                PressEnterToContinue();
            }
            else
            {
                Console.WriteLine(); FormattingAndText(1, "Immediately you are surrounded by towering bookcases, ones stacked with all kinds of works,");
                PressEnterToContinue(); Console.Clear(); RoomPrintOut(); Console.WriteLine();
                FormattingAndText(1, "Scientific journal and essay collections,");
                PressEnterToContinue(); FormattingAndText(3, "fictional works, biographies,");
                PressEnterToContinue(); FormattingAndText(6, "foundational philosophical works.");
                PressEnterToContinue(); Console.Clear(); RoomPrintOut(); Console.WriteLine();
                FormattingAndText(1, "All well organized.");
                PressEnterToContinue();
            }
        }
        static void PillarRoom()
        {
            if (roomIsRuined)
            {
                Console.WriteLine(); FormattingAndText(1, "Large pieces of crushed concrete are laying about on the floor.");
                PressEnterToContinue(); Console.Clear(); RoomPrintOut(); Console.WriteLine();
                PressEnterToContinue(); FormattingAndText(1, "You can roughly make out what they once were. . .");
                PressEnterToContinue(); FormattingAndText(3, "large horizontal structures. . .");
                PressEnterToContinue(); FormattingAndText(6, "ones tall enough to reach the ceiling.");
                PressEnterToContinue();
            }
            else
            {
                Console.WriteLine(); FormattingAndText(1, "In here, the walls are painted with a subtle red hue");
                PressEnterToContinue(); Console.Clear(); RoomPrintOut(); Console.WriteLine();
                PressEnterToContinue(); FormattingAndText(1, "Two giant pillars stand towards the center, ");
                PressEnterToContinue(); FormattingAndText(3, "reaching all the way to the ceiling.");
                PressEnterToContinue();
            }
        }
        static void OrganRoom()
        {
            if (roomIsRuined)
            {
                Console.WriteLine(); FormattingAndText(1, "One of the walls appears to have caved in, crushing the structure of an organ.");
                PressEnterToContinue(); Console.Clear(); RoomPrintOut(); Console.WriteLine();
                FormattingAndText(1, "Organ pipes have been flung from the impact, and the pedals and keys lie all over the room.");
            }
            else
            {
                Console.WriteLine(); FormattingAndText(1, "You find yourself in front of a small set of stairs,");
                PressEnterToContinue(); FormattingAndText(3, "leading to a plateau. . .");
                PressEnterToContinue(); FormattingAndText(6, "on which an organ is set.");
                PressEnterToContinue(); Console.Clear(); RoomPrintOut(); Console.WriteLine();
                PressEnterToContinue(); FormattingAndText(1, "The organ appears taller than it is wide, with the pipes almost reaching a ceiling beam.");
                PressEnterToContinue(); FormattingAndText(1, "The buttons and pedals look disjointed.");
                PressEnterToContinue(); FormattingAndText(3, "Maybe they are supposed to?");
                PressEnterToContinue();
            }
        }
        static void LampRoom()
        {
            if (roomIsRuined)
            {
                FormattingAndText(1, "The ceiling has deteriorated, and the lamp has gone loose from its mount,");
                PressEnterToContinue(); FormattingAndText(3, "and its cord entangles the already small space.");
                PressEnterToContinue();
            }
            else
            {
                PressEnterToContinue(); FormattingAndText(1, "A cold stone floor with much dust situated in the corners of the room.");
                PressEnterToContinue(); Console.Clear(); RoomPrintOut(); Console.WriteLine();
                FormattingAndText(1, "A ceiling lamp. . .");
                PressEnterToContinue(); FormattingAndText(3, "it flickers only slightly. . .");
                PressEnterToContinue(); FormattingAndText(1, "And a small cupboard.");
                PressEnterToContinue();
            }
        }
        static void RoomLeadingDownstairs()
        {
            PrintEllipsis(false);
            PressEnterToContinue(); FormattingAndText(1, "The handrails of the staircase lead up to an inside balcony. . .");
            PressEnterToContinue(); FormattingAndText(3, ". . .looming over the room on the first floor.");
        }
        static void ToyRoom()
        {
            PrintEllipsis(false);
            PressEnterToContinue(); FormattingAndText(1, "These wallpapers are unusually vivid in color for being apart of this dusty mansion");
            PressEnterToContinue(); FormattingAndText(1, "On the floor lie abandoned playthings for children");
            PressEnterToContinue(); Console.Clear(); RoomPrintOut(); Console.WriteLine();
            FormattingAndText(1, "Dolls whose stitches are falling apart. . .");
            PressEnterToContinue(); FormattingAndText(3, ". . .model cars whose wheels are missing. . .");
            PressEnterToContinue(); FormattingAndText(6, ". . .puzzle pieces who look like they are from completely different sets.");
            PressEnterToContinue();
        }
        static void Bedroom()
        {
            if (roomIsRuined)
            {
                FormattingAndText(1, "The floor is caving in,");
                PressEnterToContinue(); FormattingAndText(1, "a bunk bed has rolled over on its side.");
                PressEnterToContinue(); FormattingAndText(1, "Two of the legs are broken.");
                PressEnterToContinue(); Console.Clear(); RoomPrintOut(); Console.WriteLine();
                FormattingAndText(1, "Pillows,");
                PressEnterToContinue(); FormattingAndText(3, "and other textiles");
                PressEnterToContinue(); FormattingAndText(1, "have been torn apart.");
                PressEnterToContinue();
            }
            else
            {
                FormattingAndText(1, "A bunk bed is placed,");
                PressEnterToContinue(); FormattingAndText(3, "albeit not very neatly,");
                PressEnterToContinue(); FormattingAndText(1, "in one of the corners of the room.\r\n");
                PressEnterToContinue(); Console.Clear(); RoomPrintOut(); Console.WriteLine();
                FormattingAndText(1, "It’s definitely worn down,");
                PressEnterToContinue(); Console.Clear(); RoomPrintOut(); Console.WriteLine();
                FormattingAndText(1, "Only leaning your hand onto the lower bed causes it to creak with agony.");
                PressEnterToContinue(); FormattingAndText(3, "You let it be.");
                PressEnterToContinue(); Console.Clear(); RoomPrintOut(); Console.WriteLine();
                PressEnterToContinue(); Console.Clear(); RoomPrintOut();
                FormattingAndText(1, "There’s also a teddy bear, lying at the end of the bed frame.");
                PressEnterToContinue();
            }
        }
        static void StrangerRoom()
        {
            FormattingAndText(1, "While the room appears empty at first. . .");

            playerAndGhoulAreInTheSameRoom = player.Location == ghoul.Location;
            if (playerAndGhoulAreInTheSameRoom)
            {
                PressEnterToContinue(); FormattingAndText(1, "you notice an arm chair in one of the corners.");
                PressEnterToContinue(); Console.Clear(); RoomPrintOut(); PrintEllipsis(false);
                PressEnterToContinue(); Console.Clear(); RoomPrintOut();
                FormattingAndText(1, "There are imprints still left of someone sitting there. . .");
                PressEnterToContinue();
            }
            else
            {
                PressEnterToContinue(); FormattingAndText(1, "Not only is there something in here, ");
                PressEnterToContinue(); FormattingAndText(3, "But someone.");
                PressEnterToContinue(); Console.Clear(); RoomPrintOut(); Console.WriteLine();
                FormattingAndText(1, "A stranger in a dusty coat");
                PressEnterToContinue(); FormattingAndText(1, "is leaning his weight towards one of the arms of an arm chair");
                PressEnterToContinue(); FormattingAndText(1, "He's greatly hunched over, though the back of the chair leans backwards");
                PressEnterToContinue(); Console.Clear(); RoomPrintOut(); PrintEllipsis(false);
                PressEnterToContinue(); FormattingAndText(1, "Is he even aware of your presence?");
                PressEnterToContinue();
            }
        }
        static void PaintingRoom()
        {
            if (roomIsRuined && stormHasNotYetEscalated == false)
            {
                FormattingAndText(1, "The ceiling is caving in.");
                PressEnterToContinue();
            }
            if (roomIsRuined && stormHasNotYetEscalated)
            {
                FormattingAndText(1, "A massive mahogany frame is lying face down onto the ground.");
                PressEnterToContinue();
            }
            else
            {
                FormattingAndText(1, "Before you hangs a big oil painting surrounded by a mahogany frame.");
                PressEnterToContinue(); FormattingAndText(1, "It depicts a man dressed in black. It's probably an original work.");
                PressEnterToContinue(); FormattingAndText(3, "Maybe an associate to anyone who lived here?");
            }
            PressEnterToContinue();
        }
        static void PipeRoom()
        {
            if (roomIsRuined)
            {
                FormattingAndText(1, "As you step in, the floor is completely obstructed by pipe compartments.");
                PressEnterToContinue(); FormattingAndText(1, "A turn-pipe over here. . .");
                PressEnterToContinue(); FormattingAndText(3, "a straight extensive pipe piece over there. . .");
                PressEnterToContinue(); FormattingAndText(6, "yet another piece, a three-way connection pipe. . .");
                PressEnterToContinue(); FormattingAndText(1, "and on and on it goes.");
                PressEnterToContinue();
            }
            else if (mansion[RoomType.PipeRoom].fragile) //Fragile but not ruined
            {
                FormattingAndText(1, "As you step in, you find a pipe system that is awfully convoluted in its setup");
                PressEnterToContinue(); FormattingAndText(1, "It has all of these twists and turns. . .");
                PressEnterToContinue(); FormattingAndText(3, "and yet they don’t really appear to be bypassing much of anything. . . ");
                PressEnterToContinue(); FormattingAndText(6, "It’s just a continuous stream going nowhere!");
                PressEnterToContinue(); Console.Clear(); RoomPrintOut(); PrintEllipsis(false);
                PressEnterToContinue(); Console.Clear(); RoomPrintOut();
                FormattingAndText(1, "Something more of concern however, is the leak.");
                PressEnterToContinue(); FormattingAndText(3, "One of the bolts that helps tighten the structure is significantly loose.");
                PressEnterToContinue(); FormattingAndText(6, "It needs fixing!");
                PressEnterToContinue();
            }
            else
            {
                FormattingAndText(1, "The pipes have been fixed!");
                PressEnterToContinue(); Console.Clear(); RoomPrintOut(); PrintEllipsis(false);
                PressEnterToContinue(); Console.Clear(); RoomPrintOut();
                FormattingAndText(1, "The conveluted setup still bothers you though.");
                PressEnterToContinue();
            }
        }
        static void HoleInTheFloorRoom()
        {
            FormattingAndText(1, "! ! !");
            PressEnterToContinue(); FormattingAndText(1, "You are immediately greeted by a massive disturbance in the floor,");
            PressEnterToContinue(); FormattingAndText(1, "Whatever this room used to be, it is unrecognizable.");
            PressEnterToContinue(); FormattingAndText(1, "It has probably been like this for a long time as well, long before the storm. . .");
            PressEnterToContinue(); Console.Clear(); RoomPrintOut(); PrintEllipsis(false);
            PressEnterToContinue(); Console.Clear(); RoomPrintOut();
            FormattingAndText(1, "You see no way to remain in the room,");
            PressEnterToContinue(); FormattingAndText(3, "There's either heading back from where you came,");
            PressEnterToContinue(); FormattingAndText(6, "Or to let this disaster lead the way.");
            PressEnterToContinue();
        }
        static void AquariumRoom()
        {
            if (roomIsRuined)
            {
                FormattingAndText(1, "One of the barriers supporting the inner wall has completely broken down!");
                PressEnterToContinue(); FormattingAndText(1, "One of its new ends has dropped down onto an aquarium!");
                PressEnterToContinue(); Console.Clear(); RoomPrintOut();
                FormattingAndText(1, "An aquarium it was for certain, as there are fishes struggling on the ground.");
                PressEnterToContinue();
            }
            else
            {
                PrintEllipsis(false);
                FormattingAndText(1, "Aside from this giant aquarium. . .");
                PressEnterToContinue(); FormattingAndText(1, "There is nothing of note here.");
                PressEnterToContinue();
            }
        }
    }
}