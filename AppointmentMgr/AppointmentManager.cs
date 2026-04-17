using System;
using System.Collections.Generic;

namespace AppointmentManager
{
    // Appointment Class
    public class Appointment
    {
        public string Title { get; set; }
        public string Description { get; set; }
        public DateTime Date { get; set; }

        
        public string GetDisplayText()
        {
            return $"[{Date.ToString("MM/dd/yyyy HH:mm")}] {Title}\n{Description}\n";
        }
    }

    class Program
    {
        // Main Data Structure
        static List<Appointment> appointments = new List<Appointment>();

        static void Main(string[] args)
        {
            bool isRunning = true;

            // Menu Loop
            while (isRunning)
            {
                Console.WriteLine("=================================");
                Console.WriteLine("      APPOINTMENT MANAGER");
                Console.WriteLine("=================================");
                Console.WriteLine("1. Add Appointment");
                Console.WriteLine("2. View All Appointments");
                Console.WriteLine("3. View Upcoming (Next 7 Days)");
                Console.WriteLine("4. Search Appointments");
                Console.WriteLine("5. Exit");
                Console.WriteLine("=================================");
                Console.Write("Select an option: ");

                string choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        AddAppointment();
                        break;
                    case "2":
                        ViewAllAppointments();
                        break;
                    case "3":
                        ViewUpcomingAppointments();
                        break;
                    case "4":
                        SearchAppointments();
                        break;
                    case "5":
                        isRunning = false;
                        Console.WriteLine("\nExiting program. Have a great day!");
                        break;
                    default:
                        Console.WriteLine("\nInvalid selection. Please choose a number from 1 to 5.\n");
                        break;
                }
            }
        }

        // Add Appointment logic
        static void AddAppointment()
        {
            Console.WriteLine("\n--- Add New Appointment ---");
            
            Console.Write("Title: ");
            string title = Console.ReadLine();

            Console.Write("Description: ");
            string description = Console.ReadLine();

            DateTime appointmentDate;
            
            // Validate date input
            while (true)
            {
                Console.Write("Date (MM/dd/yyyy HH:mm): ");
                string dateInput = Console.ReadLine();

                if (DateTime.TryParse(dateInput, out appointmentDate))
                {
                    break; // Exit loop if parsing is successful
                }
                
                Console.WriteLine("Invalid date format. Please try again.");
            }

            appointments.Add(new Appointment 
            { 
                Title = title, 
                Description = description, 
                Date = appointmentDate 
            });

            Console.WriteLine("Appointment successfully added!\n");
        }

        // View All Appointments
        static void ViewAllAppointments()
        {
            Console.WriteLine("\n--- All Appointments ---");

            if (appointments.Count == 0)
            {
                Console.WriteLine("No appointments scheduled.\n");
                return;
            }

            // Sorting by date (earliest first)
            appointments.Sort((a, b) => a.Date.CompareTo(b.Date));

            foreach (var appt in appointments)
            {
                Console.WriteLine(appt.GetDisplayText());
            }
        }

        // View Upcoming Week's Appointments
        static void ViewUpcomingAppointments()
        {
            Console.WriteLine("\n--- Upcoming Appointments (Next 7 Days) ---");
            
            DateTime now = DateTime.Now;
            DateTime nextWeek = now.AddDays(7);
            bool foundAny = false;

            // Ensure the list is sorted before displaying
            appointments.Sort((a, b) => a.Date.CompareTo(b.Date));

            foreach (var appt in appointments)
            {
                if (appt.Date >= now && appt.Date <= nextWeek)
                {
                    Console.WriteLine(appt.GetDisplayText());
                    foundAny = true;
                }
            }

            if (!foundAny)
            {
                Console.WriteLine("No upcoming appointments in the next 7 days.\n");
            }
        }

        // Search Appointments 
        static void SearchAppointments()
        {
            Console.WriteLine("\n--- Search Appointments ---");
            Console.Write("Enter search term: ");
            string keyword = Console.ReadLine()?.ToLower() ?? "";

            bool foundMatch = false;

            // Ensure the list is sorted before displaying
            appointments.Sort((a, b) => a.Date.CompareTo(b.Date));

            foreach (var appt in appointments)
            {
                // Case-insensitive comparison
                if (appt.Title.ToLower().Contains(keyword) || 
                    appt.Description.ToLower().Contains(keyword))
                {
                    Console.WriteLine("\n" + appt.GetDisplayText());
                    foundMatch = true;
                }
            }

            if (!foundMatch)
            {
                Console.WriteLine($"\nNo appointments found matching '{keyword}'.\n");
            }
        }
    }
}