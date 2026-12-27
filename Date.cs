using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DateApp
{
    public partial class Date : Form
    {
        public Date()
        {
            InitializeComponent();
        }
        void CalculateFullAge()
        {
            int years, months, days;
            DateTime Today = DateTime.Now;
            
            DateTime BirthDay = dateTimePicker1.Value.Date;
            
            years = Today.Year - BirthDay.Year;
            DateTime tempDate = BirthDay.AddYears(years);


            if (tempDate > Today)
            {
                years--;
                tempDate= BirthDay.AddYears(years);

            }
            months = 0;
            while(tempDate.AddMonths(1)<=Today)
            {
                tempDate = tempDate.AddMonths(1);
                months++;
            }
            days = (Today - tempDate).Days;

            lbFullYear.Text=years.ToString();
            lbFullMonth.Text=months.ToString();
            lbFullDay.Text=days.ToString();


        }
        private void dateTimePicker1_ValueChanged(object sender, EventArgs e)
        {
            DateTime Today=DateTime.Now;
            int Year, Month, Day,Hour,Minute,Secound;

            Year = Today.Year-dateTimePicker1.Value.Year;
            Month = Year * 12+Today.Month - dateTimePicker1.Value.Month;

            TimeSpan timeSpan = DateTime.Now - dateTimePicker1.Value;
            Day= timeSpan.Days;
            Hour = (int)timeSpan.TotalHours;
            Minute = (int)timeSpan.TotalMinutes;
            Secound = (int)timeSpan.TotalSeconds;


            lbYear.Text = Year.ToString();
            lbMonth.Text = Month.ToString();
            lbDay.Text = Day.ToString();
            lbHours.Text = Hour.ToString();
            lbMinutes.Text = Minute.ToString();
            lbSecounds.Text = Secound.ToString();

            CalculateFullAge();
        }
    }
}
