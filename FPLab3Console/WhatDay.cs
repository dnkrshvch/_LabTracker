using System;

internal class WhatDay
{
    public string GetDateManual(int year, int dayOfYear)
    {
        string[] months =
        {
            "January", "February", "March", "April", "May", "June",
            "July", "August", "September", "October", "November", "December"
        };

        int[] daysInMonth = { 31, 28, 31, 30, 31, 30, 31, 31, 30, 31, 30, 31 };

        if (DateTime.IsLeapYear(year))
            daysInMonth[1] = 29;

        int month = 0;
        int day = dayOfYear;

        foreach (int days in daysInMonth)
        {
            if (day > days)
            {
                day -= days;
                month++;
            }
            else
                break;
        }

        return $"{day} {months[month]} {year}";
    }

    public string GetDateAuto(int year, int dayOfYear)
    {
        DateTime date = new DateTime(year, 1, 1).AddDays(dayOfYear - 1);
        return date.ToString("dd MMMM yyyy");
    }
}
