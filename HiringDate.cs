using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOP_3
{
    internal class HiringDate
    {
        public int Day {  get; set; }
        public int Month { get; set; }
        public int Year { get; set; }

        public HiringDate(int day , int month , int year )
        {
            Day = day;
            Month = month;
            Year = year;
        
        }

        public DateTime ConvertTODateTime()
        {
            return new DateTime(Year, Month, Day);
        }

        public override string ToString()
        {
            return $"{Day}/{Month}/{Year}";
        }
    }
}
