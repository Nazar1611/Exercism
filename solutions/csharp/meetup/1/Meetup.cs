using System;

public enum Schedule
{
    Teenth,
    First,
    Second,
    Third,
    Fourth,
    Last
}

public class Meetup
{
    private readonly int _month;
    private readonly int _year;

    public Meetup(int month, int year)
    {
        _month = month;
        _year = year;
    }

    public DateTime Day(DayOfWeek dayOfWeek, Schedule schedule)
    {
        switch (schedule)
        {
            case Schedule.Teenth:
                return FindFrom(13, dayOfWeek);

            case Schedule.Last:
                int lastDay = DateTime.DaysInMonth(_year, _month);
                var date = new DateTime(_year, _month, lastDay);
                // відступаємо назад до потрібного дня тижня
                int back = ((int)date.DayOfWeek - (int)dayOfWeek + 7) % 7;
                return date.AddDays(-back);

            default:
                // First = 1, Second = 2, Third = 3, Fourth = 4
                int week = (int)schedule;
                int startDay = 1 + (week - 1) * 7;
                return FindFrom(startDay, dayOfWeek);
        }
    }

    // Перший потрібний день тижня, починаючи з вказаного числа місяця
    private DateTime FindFrom(int startDay, DayOfWeek dayOfWeek)
    {
        var date = new DateTime(_year, _month, startDay);
        int forward = ((int)dayOfWeek - (int)date.DayOfWeek + 7) % 7;
        return date.AddDays(forward);
    }
}