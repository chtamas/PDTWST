using System.Collections.Generic;

namespace PDTWST
{
    internal class Global
    {
        public static string userName { get; set; } = "";
        public static string userSec { get; set; } = "";
        public static string firstName { get; set; } = "";
        public static string lastName { get; set; } = "";
        public static string ou { get; set; } = "";
        public static string employeID { get; set; } = "";
        public static string Position { get; set; } = "";
        public static string name2display { get; set; } = "";

        public static string projnum { get; set; } = "";
        public static string datum { get; set; } = "";
        public static string stunden { get; set; } = "";
        public static string aktivitaet { get; set; } = "";
        public static string bemerkung { get; set; } = "";
        public static string zeitstmp { get; set; } = "";

        public static bool HelpOpen { get; set; } = false;
        public static bool gridFilter { get; set; } = false;

        public static List<string> filter1 = new List<string>();
        public static List<string> filter2 = new List<string>();
        public static List<string> filter3 = new List<string>();
        public static List<string> filter4 = new List<string>();
        public static List<string> filter = new List<string>();

        public static int PosX { get; set; } = 0;
        public static int PosY { get; set; } = 0;
    }
}