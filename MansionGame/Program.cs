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
            public List<string> Descriptions = new List<string>();>
            public List<string> RoomPrintOut = new List<string>(); 
        }
        static void Main(string[] args)
        {
            Room[][] mansion = new Room[3][];

            MansionRoomsSetup(mansion);
            Prologue();
            GameStart(mansion);
        }
        static Room[][] MansionRoomsSetup(Room[][] mansion)
        {
            //Outside
                Room Outside = new Room();

            //Downstairs rooms
                Room RoomUnderConstruction = new Room();
                Room DiningHall = new Room();
                Room Pantry = new Room();
                Room Garden = new Room();
                Room Sickroom = new Room();
                Room RoomLeadingUpstairs = new Room();
                Room Library = new Room();
                Room PillarRoom = new Room();
                Room OrganRoom = new Room();
                Room LampRoom = new Room();

            //Upstairs rooms
                Room RoomLeadingDownstairs = new Room();
                Room ToyRoom = new Room();
                Room Bedroom = new Room();
                Room StrangerRoom = new Room();
                Room PaintingRoom = new Room();
                Room PipeRoom = new Room();
                Room HoleInTheFloorRoom = new Room();
                Room AquariumRoom = new Room();

            //Adjacent rooms, downstairs + outside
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

            //Adjacent rooms, upstairs
            ConnectAdjacentRooms(RoomLeadingDownstairs, ToyRoom);
            ConnectAdjacentRooms(RoomLeadingDownstairs, StrangerRoom);
            ConnectAdjacentRooms(RoomLeadingDownstairs, PipeRoom);
            ConnectAdjacentRooms(ToyRoom, Bedroom);
            ConnectAdjacentRooms(Bedroom, StrangerRoom);
            ConnectAdjacentRooms(StrangerRoom, PaintingRoom);
            ConnectAdjacentRooms(PaintingRoom, PipeRoom);
            ConnectAdjacentRooms(PipeRoom, HoleInTheFloorRoom);
            ConnectAdjacentRooms(PipeRoom, AquariumRoom);

            //PrintOuts for each room
            PrintOutRoom(Mansion);

            return Mansion;
        }
        static void Prologue() 
        {
            Console.WriteLine("");
        }
        static void WhatRoom()
        {
            bool insideMansion = true;
            while (insideMansion == true)
            {
            }
        }
        static void ConnectAdjacentRooms(Room firstRoom, Room secondRoom)
        {
            firstRoom.AdjacentRooms.Add(secondRoom);
            secondRoom.AdjacentRooms.Add(firstRoom);
        }
        static List<string> PrintOutRoom(Room[][] Mansion);
        {
            foreach Room in Mansion
        }
        static void GameStart(Room Mansion)
        {
            CurrentLocation();

            while (i > 0)


        }
        static CurrentLocation (Room currentLocation)
        {
            return currentLocation;
        }
    }
}
