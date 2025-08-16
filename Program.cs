using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Laboratory_Activity_3
{
    namespace FareCalculator
    {
        public class FareRule
        {
            public double BaseRate { get; set; }
            public double PeakMultiplier { get; set; }
            public double OffPeakMultiplier { get; set; }
            public double AdultMultiplier { get; set; }
            public double StudentMultiplier { get; set; }
            public double SeniorMultiplier { get; set; }

            public FareRule(double baseRate, double peak, double offPeak, double adult, double student, double senior)
            {
                BaseRate = baseRate;
                PeakMultiplier = peak;
                OffPeakMultiplier = offPeak;
                AdultMultiplier = adult;
                StudentMultiplier = student;
                SeniorMultiplier = senior;
            }
        }
        class Program
        {
            static double GetValidDouble(string prompt)
            {
                double value;
                while (true)
                {
                    Console.Write(prompt);
                    if (double.TryParse(Console.ReadLine(), out value) && value > 0)
                        return value;
                    Console.WriteLine("Invalid input. Enter a number greater than 0.");
                }
            }
            static string GetNonEmptyString(string prompt)
            {
                string value;
                do
                {
                    Console.Write(prompt);
                    value = Console.ReadLine().Trim();
                } while (string.IsNullOrEmpty(value));
                return value;
            }
            static void Main(string[] args)
            {
                FareRule rules = new FareRule(
                    baseRate: 2.0,     
                    peak: 1.5,         
                    offPeak: 1.0,      
                    adult: 1.0,       
                    student: 0.8,    
                    senior: 0.7        
                );

                double distance = GetValidDouble("Enter trip distance (km): ");

                string timeSlot;
                while (true)
                {
                    timeSlot = GetNonEmptyString("Enter time slot (peak/off-peak): ").ToLower();
                    if (timeSlot == "peak" || timeSlot == "off-peak") break;
                    Console.WriteLine("Invalid time slot. Type 'peak' or 'off-peak'.");
                }

                string category;
                while (true)
                {
                    category = GetNonEmptyString("Enter passenger type (adult/student/senior): ").ToLower();
                    if (category == "adult" || category == "student" || category == "senior") break;
                    Console.WriteLine("Invalid category. Type 'adult', 'student', or 'senior'.");
                }

                string couponInput = GetNonEmptyString("Enter coupon codes (comma-separated, or none): ").ToUpper();
                string[] coupons = couponInput.Split(',', (char)StringSplitOptions.RemoveEmptyEntries)
                                              .Select(c => c.Trim()).ToArray();

                Dictionary<string, double> couponDiscounts = new Dictionary<string, double>()
            {
                { "SAVE10", 0.10 },
                { "SAVE20", 0.20 },
                { "STUDENT5", 0.05 },
                { "SENIOR15", 0.15 }
            };

                double fare = rules.BaseRate * distance;

                fare *= (timeSlot == "peak") ? rules.PeakMultiplier : rules.OffPeakMultiplier;

                switch (category)
                {
                    case "adult":
                        fare *= rules.AdultMultiplier;
                        break;
                    case "student":
                        fare *= rules.StudentMultiplier;
                        break;
                    case "senior":
                        fare *= rules.SeniorMultiplier;
                        break;
                }

                double bestDiscount = 0;
                foreach (string code in coupons)
                {
                    if (couponDiscounts.ContainsKey(code))
                    {
                        if (couponDiscounts[code] > bestDiscount)
                            bestDiscount = couponDiscounts[code];
                    }
                }
                fare -= fare * bestDiscount;

                Console.WriteLine($"\nFinal Fare: {fare:F2}");
            }
        }
    }
}
            




