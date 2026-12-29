using Vulcanova.Uonet.Api.Common.Models;

namespace Vulcanova.Febe;

public static class Data
{
    public static class Subjects
    {
        public static readonly Subject It = new()
        {
            Id = 1,
            Key = Guid.Parse("fb0ea14e-1570-49fc-aa2c-a470fe6a8fff"),
            Kod = "informatyka",
            Name = "Informatyka",
            Position = 1
        };

        public static readonly Subject Literature = new()
        {
            Id = 2,
            Key = Guid.Parse("afff547e-8411-4268-a61d-73f2e490e169"),
            Kod = "j. polski",
            Name = "Język polski",
            Position = 2
        };

        public static readonly Subject SocialSkills = new()
        {
            Id = 3,
            Key = Guid.Parse("c3b2e7a1-9f44-4d8e-b1a5-6e2d8c9f3b14"),
            Kod = "ksopz",
            Name = "Kompetencje społeczne i organizacja pracy zespołów",
            Position = 3
        };
    }

    public static class Teachers
    {
        public static readonly Teacher Tutor = new()
        {
            DisplayName = "Tomasz Problem",
            Id = 1,
            Name = "Tomasz",
            Surname = "Problem"
        };

        public static readonly Teacher Literature = new()
        {
            DisplayName = "Izabela Łęcka",
            Id = 2,
            Name = "Izabela",
            Surname = "Łęcka"
        };
    }

    public static class Common
    {
        private static readonly DateTime ScheduleEpoch = new(2020, 1, 1);

        public static readonly DateTime BaseDate = new(2026, 9, 16);

        public static readonly Guid DefaultMessageBoxKey = Guid.Parse("ff282773-d4d5-420b-96bc-6010d8eae968");

        public static readonly ClassUnit Class = new()
        {
            DisplayName = "4XD",
            Id = 1,
            Key = "0a3aaa7d-d697-4c43-82ed-cc10936aa448",
            Symbol = "XD"
        };

        public static TimeSlot GetTimeSlot(int lessonNo)
        {
            var start = TimeOnly.Parse("08:00").AddMinutes(50 * Math.Max(0, lessonNo - 1));
            var end = start.AddMinutes(45);

            return new TimeSlot
            {
                Display = $"{start:HH:mm}-{end:HH:mm}",
                End = end.ToString("HH:mm"),
                Id = lessonNo,
                Position = lessonNo,
                Start = start.ToString("HH:mm")
            };
        }

        public static int GetScheduleId(DateTime date, int lessonNo)
            => (date.Date - ScheduleEpoch).Days * 10 + lessonNo;

        public static DateTime GetMonday(DateTime date)
        {
            var diff = ((int)date.DayOfWeek + 6) % 7;
            return date.Date.AddDays(-diff);
        }

        public static Guid CreateDeterministicGuid(int category, int id)
            => new(category, 0, 0, 0, 0, 0, 0,
                (byte)((id >> 24) & 0xFF),
                (byte)((id >> 16) & 0xFF),
                (byte)((id >> 8) & 0xFF),
                (byte)(id & 0xFF));

        public static DateTime GetWeekdayOrPrevious(DateTime date)
        {
            var candidate = date.Date;
            while (candidate.DayOfWeek is DayOfWeek.Saturday or DayOfWeek.Sunday)
            {
                candidate = candidate.AddDays(-1);
            }

            return candidate;
        }

        public static DateTime GetWeekdayOrNext(DateTime date)
        {
            var candidate = date.Date;
            while (candidate.DayOfWeek is DayOfWeek.Saturday or DayOfWeek.Sunday)
            {
                candidate = candidate.AddDays(1);
            }

            return candidate;
        }

        public static SchoolYear GetCurrentSchoolYear()
        {
            var startYear = BaseDate.Year;
            var yearStart = new DateTime(startYear, 9, 1);
            var firstPeriodEnd = new DateTime(startYear + 1, 1, 23);
            var secondPeriodStart = new DateTime(startYear + 1, 1, 24);
            var yearEnd = new DateTime(startYear + 1, 8, 31);

            return new SchoolYear(yearStart, firstPeriodEnd, secondPeriodStart, yearEnd, 1);
        }
    }

    public readonly record struct SchoolYear(
        DateTime YearStart,
        DateTime FirstPeriodEnd,
        DateTime SecondPeriodStart,
        DateTime YearEnd,
        int CurrentPeriodId);
}
