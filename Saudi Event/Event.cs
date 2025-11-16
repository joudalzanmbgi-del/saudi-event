using System.Collections.Generic;
namespace Saudi_Event
{
    public static class Data
    {
        public static List<Guest> attendances = new List<Guest>();

    }
    public class Event
    {
        public string Name
        {
            get; set;
        }
        public string Date
        {
            get; set;
        }
        public string Location
        {
            get; set;
        }
        public Event(string name, string date, string location)
        {
            Name = name;
            Date = date;
            Location = location;
        }
    }
    public class Guest
    {
        public string Name
        {
            get; set;

        }
        public string Id
        {
            get; set;
        }
        public string Email
        {
            get; set;
        }
        public string Number
        {
            get; set;
        }
        public string EventType
        {
            get; set;
        }
        public string Gender
        {
            get; set;
        }
        public Guest(string id, string name, string email, string number, string eventType, string gender)
        {
            Id = id;
            Name = name;
            Email = email;
            Number = number;
            EventType = eventType;
            Gender = gender;
        }
        public override string ToString()
        {
            return $"ID:{Id} | Name:{Name} | Event:{EventType}";
        }
    }
   
    }