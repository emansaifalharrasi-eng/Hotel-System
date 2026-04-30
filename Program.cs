using Hotel_System;
using System.Numerics;

namespace Hotel_System
{
    internal class Program
    {
       static Hotel hotel = new Hotel("Grand Azure Hotel");
       static List<Guest> guest = new List<Guest>();
       static List<Room> room = new List<Room>();
       static List<Booking> rooking = new List<Booking>();

        static void SeedData()
        {
            //Guests
            hotel.AddGuest("Ali", "111");
            hotel.AddGuest("Ahmed", "222");
            hotel.AddGuest("saif", "333");

            //Rooms
            hotel.AddRoom(100, "Standard");
            hotel.AddRoom(200, "Deluxe");
            hotel.AddRoom(300, "suite");


            //Bookings
            hotel.BookRoom("111", 100);
            hotel.BookRoom("222", 200);
            hotel.BookRoom("333", 300);
        }
        static public void DisplayMenu()
        {
            Console.WriteLine("===== Grand Azure Hotel System =====");
            Console.WriteLine("----------------------------------------");
            Console.WriteLine("1.  Add Guest");
            Console.WriteLine("2.  Add Room");
            Console.WriteLine("3.  Book a Room");
            Console.WriteLine("4.  Cancel Booking");
            Console.WriteLine("5.  Display Available Rooms");
            Console.WriteLine("6.  Display Booked Rooms");
            Console.WriteLine("7.  Search Guest by National ID");
            Console.WriteLine("8.  Show Hotel Statistics");
            Console.WriteLine("9.  Exit");

        }
        static void AddGuest()
        {
            Console.Write("Enter Guest Full Name: ");
            string name = Console.ReadLine();

            Console.Write("Enter National ID: ");
            string id = Console.ReadLine();

            hotel.AddGuest(name, id);
        }
        static void AddRoom()
        {
            Console.Write("Enter Room Number: ");
            int number = int.Parse(Console.ReadLine());

            Console.Write("Enter Room Type: ");
            string type = Console.ReadLine();

            hotel.AddRoom(number, type);
        }
        static void BookRoom()
        {
            Console.Write("Enter Guest National ID: ");
            string id = Console.ReadLine();

            Console.Write("Enter Room Number: ");
            int roomNumber = int.Parse(Console.ReadLine());

            hotel.BookRoom(id, roomNumber);
        }
        static void CancelBooking()
        {
            Console.Write("Enter Booking ID: ");
            int bookingId = int.Parse(Console.ReadLine());

            hotel.CancelBooking(bookingId);
        }
        static void DisplayAvailableRooms()
        {
            hotel.DisplayAvailableRooms();
        }

        static void DisplayBookedRooms()
        {
            hotel.DisplayBookedRooms();
        }

        static void SearchGuestbyNationalID()
        {
            Console.Write("Enter National ID: ");
            string id = Console.ReadLine();

            hotel.SearchGuestBookings(id);
        }
        static void ShowHotelStatistics()
        {
            hotel.DisplayStatistics();
        }
       
        static bool ExitSystem()
        {
            Console.Write("Exit? (true/false): ");
            string input = Console.ReadLine();

            return input.ToLower() == "true";
        }



        static void Main(string[] args)
        {
           
            SeedData();
            
            bool exit = false;

            while (!exit)
            {
                DisplayMenu();

                Console.WriteLine("choose option");
                int choice ;

                try
                {
                    choice = int.Parse((Console.ReadLine() ?? "").Trim());
                }
                catch (FormatException)
                {
                    Console.WriteLine("Invalid input. Please enter a number.");
                    continue;
                }

                switch (choice)
                {


                    case 1:
                        AddGuest();
                        break;

                    case 2: 
                        AddRoom();
                        break;

                    case 3:
                        BookRoom();
                        
                       break;

                    case 4: 
                        CancelBooking();
                        break;

                    case 5:
                        DisplayAvailableRooms();
                        break;

                    case 6: 
                        DisplayBookedRooms(); 
                        break;

                    case 7:
                        SearchGuestbyNationalID();
                        break;

                    case 8:
                        ShowHotelStatistics();
                        break;


                    case 9:
                        exit = ExitSystem();
                        break;




                    default:
                        Console.WriteLine("Invalid option");
                        break;
                }

                Console.WriteLine("\nPress key...");
                Console.ReadKey();
                Console.Clear();
            }
        }
    }
    //class Guest
       
public class Guest
    {
        // Static Field
        private static int totalGuestsCreated = 0;

        //  Instance Fields
        private string nationalID;
        private string fullName;

        // Properties

        // Read-only property
        public string NationalID
        {
            get { return nationalID; }
        }

        // Property with validation
        public string FullName
        {
            get { return fullName; }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                {
                    Console.WriteLine("Name cannot be empty!");
                }
                else
                {
                    fullName = value;
                }
            }
        }

        // Constructor
        public Guest(string name, string id)
        {
            FullName = name;     //  validation
            nationalID = id;

            totalGuestsCreated++; 
        }

        //Static Method
        public static int GetTotalGuestsCreated()
        {
            return totalGuestsCreated;
        }

        //Instance Method
        public void DisplayInfo()
        {
            Console.WriteLine($"Name: {fullName}, ID: {nationalID}");
        }
    }
}

        //class Room
public class Room
{
    // Fields (private)
    private int roomNumber;
    private string roomType;
    private bool isBooked;

    // Properties (Read-only)
    public int RoomNumber
    {
        get { return roomNumber; }
    }

    public string RoomType
    {
        get { return roomType; }
    }

    public bool IsBooked
    {
        get { return isBooked; }
    }

    // Constructor
    public Room(int number, string type)
    {
        roomNumber = number;
        roomType = type;
        isBooked = false; 
    }

    // Methods

    public bool Book()
    {
        if (IsBooked)
        {
            return false;
        }

        isBooked = true;
        return true;
    }

    public void CancelBooking()
    {
        isBooked = false;
    }

    public void DisplayInfo()
    {
        string status = isBooked ? "Booked" : "Available";

        Console.WriteLine($"Room: {roomNumber}, Type: {roomType}, Status: {status}");
    }
}

//class Booking
   
public class Booking
{
    // Static Field
    private static int nextBookingID = 1001;

    // Instance Fields
    private int bookingID;
    private Guest guest;
    private Room room;

    // Properties (Read-only)
    public int BookingID
    {
        get { return bookingID; }
    }

    public Guest Guest
    {
        get { return guest; }
    }

    public Room Room
    {
        get { return room; }
    }

    // Constructor
    public Booking(Guest guest, Room room)
    {
        bookingID = nextBookingID++;
        this.guest = guest;
        this.room = room;
    }

    // Method
    public void DisplayInfo()
    {
        Console.WriteLine("Booking ID: {bookingID}");
        Console.WriteLine("Guest: {guest.FullName}");
        Console.WriteLine("Room: {room.RoomNumber} ({room.RoomType})");
        Console.WriteLine("------------------------");
    }
}

//class Hotel
public class Hotel
{
    //Fields
    private List<Guest> guests;
    private List<Room> rooms;
    private List<Booking> bookings;

    private bool showMessages = true;

    // Property
    public string HotelName { get; }

    //Constructor
    public Hotel(string name)
    {
        HotelName = name;
        guests = new List<Guest>();
        rooms = new List<Room>();
        bookings = new List<Booking>();
    }

   
    // Guest Methods

    public void AddGuest(string name, string id)
    {
        if (guests.Exists(g => g.NationalID == id))
        {
            Console.WriteLine("Guest already exists!");
            return;
        }

        guests.Add(new Guest(name, id));
        Console.WriteLine("Guest added successfully.");
    }

    public Guest FindGuest(string nationalID)
    {
        return guests.Find(g => g.NationalID == nationalID);
    }

   
    // Room Methods
    

    public void AddRoom(int number, string type)
    {
        if (rooms.Exists(r => r.RoomNumber == number))
        {
            Console.WriteLine("Room already exists!");
            return;
        }

        rooms.Add(new Room(number, type));
        
            Console.WriteLine("Room added successfully.");
    }

    public void DisplayAvailableRooms()
    {
        foreach (var room in rooms)
        {
            if (!room.IsBooked)
                room.DisplayInfo();
        }
    }

    public void DisplayBookedRooms()
    {
        foreach (var booking in bookings)
        {
            booking.DisplayInfo();
        }
    }

    //Booking Methods
   

    public void BookRoom(string nationalID, int roomNumber)
    {
        var guest = FindGuest(nationalID);
        if (guest == null)
        {
            Console.WriteLine("Guest not found!");
            return;
        }

        var room = rooms.Find(r => r.RoomNumber == roomNumber);
        if (room == null)
        {
            Console.WriteLine("Room not found!");
            return;
        }

        if (!room.Book())
        {
            Console.WriteLine("Room already booked!");
            return;
        }

        Booking booking = new Booking(guest, room);
        bookings.Add(booking);

        
            Console.WriteLine("$Booking successful!");
    }

    public void CancelBooking(int bookingID)
    {
        var booking = bookings.Find(b => b.BookingID == bookingID);

        if (booking == null)
        {
            Console.WriteLine("$Booking not found!");
            return;
        }

        booking.Room.CancelBooking();

        bookings.RemoveAll(b => b.BookingID == bookingID);

        Console.WriteLine($"Booking cancelled.");
    }

    public void SearchGuestBookings(string nationalID)
    {
        var guest = FindGuest(nationalID);

        if (guest == null)
        {
            Console.WriteLine("Guest not found!");
            return;
        }

        foreach (var booking in bookings)
        {
            if (booking.Guest.NationalID == nationalID)
            {
                booking.DisplayInfo();
            }
        }
    }

 
    // Statistics
 

    public void DisplayStatistics()
    {
        int bookedRooms = rooms.Count(r => r.IsBooked);
        int availableRooms = rooms.Count - bookedRooms;

        Console.WriteLine("Hotel: {HotelName}");
        Console.WriteLine("Total Guests: {guests.Count}");
        Console.WriteLine("Total Rooms: {rooms.Count}");
        Console.WriteLine("Booked Rooms: {bookedRooms}");
        Console.WriteLine("Available Rooms: {availableRooms}");
        Console.WriteLine("Total Guests Ever Created: {Guest.GetTotalGuestsCreated()}");
    }
}
