
using System;

namespace MusicFestivalManagement.Data.Models
{
    // Represents a crew member working at the festival.
    public class Crew : Person
    {
        private decimal _hourlyRate;
        private string _employmentType = string.Empty;
        private int _weeklyHours;

        // Hourly payment rate.
        public decimal HourlyRate
        {
            get => _hourlyRate;
            set
            {
                if (value < 0)
                {
                    throw new ArgumentException(
                        "Hourly rate cannot be negative.");
                }

                _hourlyRate = value;
            }
        }

        // Employment type: FullTime or PartTime.
        public string EmploymentType
        {
            get => _employmentType;
            set
            {
                if (string.Equals(value, "FullTime",
                    StringComparison.OrdinalIgnoreCase))
                {
                    _employmentType = "FullTime";
                }
                else if (string.Equals(value, "PartTime",
                    StringComparison.OrdinalIgnoreCase))
                {
                    _employmentType = "PartTime";
                }
                else
                {
                    throw new ArgumentException(
                        "Employment type must be FullTime or PartTime.");
                }
            }
        }

        // Weekly working hours.
        public int WeeklyHours
        {
            get => _weeklyHours;
            set
            {
                if (value < 1 || value > 40)
                {
                    throw new ArgumentException(
                        "Weekly hours must be between 1 and 40.");
                }

                _weeklyHours = value;
            }
        }

        public override string Role => "Crew";

        // Checks hours according to employment type.
        public void ValidateWorkingHours()
        {
            if (EmploymentType == "FullTime" &&
                (WeeklyHours < 25 || WeeklyHours > 40))
            {
                throw new ArgumentException(
                    "FullTime employees must work 25-40 hours.");
            }

            if (EmploymentType == "PartTime" &&
                (WeeklyHours < 1 || WeeklyHours > 24))
            {
                throw new ArgumentException(
                    "PartTime employees must work 1-24 hours.");
            }

            if (string.IsNullOrEmpty(EmploymentType))
            {
                throw new ArgumentException(
                    "Employment type is required.");
            }
        }

        // Demonstrates polymorphism.
        public override string GetDetails()
        {
            return $"{base.GetDetails()} | " +
                   $"Hourly Rate: {HourlyRate:0.00} | " +
                   $"Employment: {EmploymentType} | " +
                   $"Weekly Hours: {WeeklyHours}";
        }
    }
}
