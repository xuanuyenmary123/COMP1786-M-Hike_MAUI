using SQLite;
using System;
using System.Collections.Generic;
using System.Text;

namespace M_HIke.Models
{
    public class Hike
    {
        [PrimaryKey, AutoIncrement]
        public int Id { get; set; }

        public string Name { get; set; } = string.Empty;

        public string Location { get; set; } = string.Empty;

        public DateTime Date { get; set; }

        public bool ParkingAvailable { get; set; }

        public double Length { get; set; }

        public string Difficulty { get; set; } = string.Empty;

        public string Description { get; set; } = string.Empty;

        public string EstimatedDuration { get; set; } = string.Empty;

        public string Weather { get; set; } = string.Empty;

        /// <summary>
        /// Returns a formatted summary of the hike for the confirmation dialog.
        /// </summary>
        public string GetSummary()
        {
            return $"Name: {Name}\n" +
                   $"Location: {Location}\n" +
                   $"Date: {Date:dd/MM/yyyy}\n" +
                   $"Parking: {(ParkingAvailable ? "Yes" : "No")}\n" +
                   $"Length: {Length} km\n" +
                   $"Difficulty: {Difficulty}\n" +
                   $"Duration: {EstimatedDuration}\n" +
                   $"Weather: {Weather}\n" +
                   $"Description: {Description}";
        }
    }
}
