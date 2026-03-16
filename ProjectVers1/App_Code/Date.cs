using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ProjectVers1.App_Code
{
    public class Date
    {
        #region Properties

        public int year;
        public int month;
        public int day;
        public int hour;
        public int minute;

        #endregion

        #region Constructors

        public Date() { }
        public Date (int year, int month)
        {
            this.year = year;
            this.month = month;
        }

        public Date(int year, int month, int day, int hour, int minute)
        {
            this.year = year;
            this.month = month;
            this.day = day;
            this.hour = hour;
            this.minute = minute;
        }
        #endregion
    }
}