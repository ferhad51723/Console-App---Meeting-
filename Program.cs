using System;
using System.Collections.Generic;

enum MeetingMenu
{
    SetMeeting = 1,
    FindMeetingsCount,
    IsExistsMeetingByName,
    GetExistMeetings
}

class Meeting
{
    public DateTime FromDate;
    public DateTime ToDate;
    public string Name = "";

    public Meeting(DateTime fromDate, DateTime toDate, string name)
    {
        this.FromDate = fromDate;
        this.ToDate = toDate;
        this.Name = name;
    }

    public string DisplayInfo()
    {
        return $"{Name} | {FromDate:dd.MM.yyyy HH:mm} - {ToDate:dd.MM.yyyy HH:mm}";
    }
}


class MeetingSchedule
{
    protected static List<Meeting> meetings = new List<Meeting>();
    public static void SetMeeting(string from, string to, string name)
    {
        if (string.IsNullOrWhiteSpace(from) || string.IsNullOrWhiteSpace(to))
        {
            Console.WriteLine("Daxil edilen zamanlar bos ola bilmez!");
            return;
        }

        DateTime fromD, toD;
        string[] formats = { "dd.MM.yyyy", "d.M.yyyy", "dd.MM.yyyy HH:mm", "d.M.yyyy HH:mm" };

        if (!DateTime.TryParseExact(from, formats, null, System.Globalization.DateTimeStyles.None, out fromD))
        {
            Console.WriteLine("Baslangic tarixi duzgun formatda deyil!");
            return;
        }

        if (!DateTime.TryParseExact(to, formats, null, System.Globalization.DateTimeStyles.None, out toD))
        {
            Console.WriteLine("Bitis tarixi duzgun formatda deyil!");
            return;
        }

        var meeting = meetings.Find(x =>
            x.FromDate == fromD &&
            x.ToDate == toD &&
            x.Name == name
        );

        if (meeting != null)
        {
            Console.WriteLine("Bu tarixlerde eyni adli meeting movcuddur!");
            return;
        }

        meetings.Add(new Meeting(fromD, toD, name));
    }

    public static void FindMeetingsCount(string sDate)
    {
        DateTime startDate;
        string[] formats = { "dd.MM.yyyy", "d.M.yyyy", "dd.MM.yyyy HH:mm", "d.M.yyyy HH:mm" };

        if (!DateTime.TryParseExact(sDate, formats, null, System.Globalization.DateTimeStyles.None, out startDate))
        {
            Console.WriteLine("Tarixi duzgun formatda daxil edin!");
            return;
        }

        int count = meetings.Count(x => x.FromDate > startDate);
        Console.WriteLine($"{count} meeting var.");
    }

    public static void GetExistMeetings(string name)
    {
        List<Meeting> existingMeetings = meetings.FindAll(x => x.Name == name);

        if (existingMeetings.Count == 0)
        {
            Console.WriteLine("Bele meetingler movcud deyil");
            return;
        }

        foreach (var meeting in existingMeetings)
        {
            Console.WriteLine($"{meeting.DisplayInfo()}");
        }
    }

    public static void IsExistsMeetingByName(string name)
    {
        var meeting = meetings.Find(x => x.Name == name);
        if (meeting != null)
        {
            Console.WriteLine("Bele bir meeting movcuddur");
        }
        else
        {
            Console.WriteLine("Bele bir meeting movcud deyil");
        }
    }


}

class Program
{
    static void Main(string[] args)
    {
        bool programRunning = true;

        while (programRunning)
        {
            Console.WriteLine("Secim edin:\n1. SetMeeting\n2. FindMeetingsCount\n3. IsExistsMeetingByName\n4. GetExistMeetings\n0. Cixis");
            int c;
            if (!int.TryParse(Console.ReadLine(), out c))
            {
                Console.WriteLine("Duzgun reqem daxil edin!");
                continue;
            }

            switch ((MeetingMenu)c)
            {
                case MeetingMenu.SetMeeting:
                    Console.WriteLine("Meetingin baslangic tarixin daxil edin:");
                    string f = Console.ReadLine();

                    Console.WriteLine("Meetingin bitme tarixin daxil edin:");
                    string t = Console.ReadLine();

                    Console.WriteLine("Meetingin adin daxil ed:");
                    string n = Console.ReadLine();

                    MeetingSchedule.SetMeeting(f, t, n);
                    break;

                case MeetingMenu.FindMeetingsCount:
                    Console.WriteLine("Baslanacaq tarixi daxil edin (dd.MM.yyyy HH:mm):");
                    string sDate = Console.ReadLine();
                    MeetingSchedule.FindMeetingsCount(sDate);
                    break;

                case MeetingMenu.IsExistsMeetingByName:
                    Console.WriteLine("Axtarilacaq meeting adini daxil edin:");
                    string searchName = Console.ReadLine();
                    MeetingSchedule.IsExistsMeetingByName(searchName);
                    break;

                case MeetingMenu.GetExistMeetings:
                    Console.WriteLine("Axtarilacaq meeting adini daxil edin:");
                    string existName = Console.ReadLine();
                    MeetingSchedule.GetExistMeetings(existName);
                    break;

                case 0: // proqramdan çıxış
                    programRunning = false;
                    break;

                default:
                    Console.WriteLine("Duzgun secim edin!");
                    break;
            }
        }
    }
}
