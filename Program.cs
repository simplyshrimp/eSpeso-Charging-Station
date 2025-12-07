using System.Globalization;
using System.Reflection.Metadata.Ecma335;
using System.Runtime.InteropServices;

namespace eSpeso_Charging_Station
{
    internal class Program
    {
        static void Main(string[] args)
        {

            do
            {
                Console.Clear();
                Console.WriteLine("vælg dit sprog/choose your language\n1. dansk\n2. english\nvælg et tal/choose a number");
                int valg = Convert.ToInt32(Console.ReadLine());
                bool valgAfNytSprog = false;
                if (valg == 1)
                {
                    do
                    {
                        Console.Clear();
                        Console.WriteLine("vælg det tilsvarende tal\n1. log ind på ladestanderen\n2. vis kommende elpriser\n3. log ind som service montør\n4. vælg sprog / choose language");
                        int videreValg = Convert.ToInt32(Console.ReadLine());
                        switch (videreValg)
                        {
                            case 1:
                                {
                                    Console.Clear();
                                    Console.WriteLine("Skriv dit brugernavn");
                                    string brugernavn = Console.ReadLine().Replace(" ", "").ToLower();
                                    Console.WriteLine("Skriv din kode");
                                    string kode = Console.ReadLine();
                                    Console.Clear();

                                    bool rigtigtEllerForkertBrugernavnOgKodeord = CheckBrugernavn(brugernavn, kode);
                                    if (rigtigtEllerForkertBrugernavnOgKodeord == true)
                                    {
                                        Console.Clear();
                                        Console.WriteLine("Du er logget ind med {0}, du oplader nu", brugernavn);
                                        DateTime start = DateTime.Now;
                                        Console.WriteLine("Tryk enter når du er klar til at logge ud");
                                        Console.ReadLine();
                                        DateTime slut = DateTime.Now;
                                        double pris = BeregnPriser(start, slut);
                                        string besked = brugernavn + "\tstart: " + start + "\tstop: " + slut + "\t" + pris + " kr.\r\n";
                                        SendFilTilLadeStander(brugernavn, besked);
                                        SendLogFilTilLadeStander(brugernavn, start, slut, pris);
                                        Console.WriteLine("vil du:\n1. se din brugers historik\n2. logge ud");
                                        int slutValg = Convert.ToInt32(Console.ReadLine());
                                        if (slutValg == 1)
                                        {
                                            Console.Clear();
                                            VisBrugerHistorik(brugernavn);
                                            Console.WriteLine("tryk på enter for at fortsætte");
                                            Console.ReadLine();
                                            break;
                                        }
                                        break;
                                    }
                                    else if (rigtigtEllerForkertBrugernavnOgKodeord == false)
                                    {
                                        Console.Clear();
                                        Console.WriteLine("Vi kunne ikke finde din bruger, eller du har skrevet din kode forkert, start forfra (tryk på enter for at fortsætte)");
                                        Console.ReadLine();
                                        break;
                                    }
                                    else
                                    {
                                        Console.WriteLine("Noget gik galt, prøv igen (tryk enter for at fortsætte");
                                        Console.ReadLine();
                                        break;
                                    }
                                }
                            case 2:
                                {
                                    string titelDansk = "Oversigt over priser i de næste 12 timer:", afsluttendeBeskedDansk = "\ntryk på enter for at komme videre";
                                    VisElPriser(titelDansk, afsluttendeBeskedDansk);
                                    break;
                                }
                            case 3:
                                {
                                    Console.Clear();
                                    Console.WriteLine("Log ind som service montør");
                                    Console.WriteLine("skriv dit brugernavn");
                                    string serviceBrugernavn = Console.ReadLine().ToLower().Replace(" ", "");
                                    Console.WriteLine("skriv din adgangskode");
                                    string serviceKode = Console.ReadLine();
                                    bool logInd = CheckServiceBrugernavn(serviceBrugernavn, serviceKode);
                                    if (logInd == true)
                                    {
                                        Console.Clear();
                                        string startInfo;
                                        if (File.Exists("ServiceLog"))
                                            startInfo = File.ReadAllText("ServiceLog");
                                        else
                                            startInfo = "ingen;aldrig";
                                        int position = startInfo.IndexOf(';');
                                        Console.WriteLine("Du er nu logget ind som " + serviceBrugernavn + "\nder er sidst lavet et kontroltjek:\n" + startInfo.Substring(position + 1) + "\taf " + startInfo.Substring(0, position) + "\n1. Tjek samlet ladetid for standeren\n2. Vis samlet historik over de sidste 5 år\n3. Log ud");
                                        int brugerValg = Convert.ToInt32(Console.ReadLine());
                                        if (brugerValg == 1)
                                        {
                                            string slutBesked = "tryk på enter for at fortsætte";
                                            VisLadeTid(serviceBrugernavn, slutBesked);
                                        }
                                        else if (brugerValg == 2)
                                            VisHistorik();
                                        else if (brugerValg == 3)
                                            break;
                                    }
                                    else
                                    {
                                        Console.Clear();
                                        Console.WriteLine("vi kunne ikke finde din bruger, eller du du skrevet din kode forkert, start forfra (tryk på enter for at fortsætte)");
                                        Console.ReadLine();
                                    }
                                    break;
                                }
                            case 4:
                                {
                                    valgAfNytSprog = true;
                                    break;
                                }

                            default:
                                break;
                        }
                    }
                    while (valgAfNytSprog == false);



                }
                if (valg == 2)
                {
                    do
                    {
                        Console.Clear();
                        Console.WriteLine("choose a number\n1. log in to charge\n2. show prices\n3. log in as service worker\n4. choose language / vælg sprog");
                        int videreValg = Convert.ToInt32(Console.ReadLine());
                        switch (videreValg)
                        {
                            case 1:
                                {
                                    Console.Clear();
                                    Console.WriteLine("Enter your username");
                                    string brugernavn = Console.ReadLine().Replace(" ", "").ToLower();
                                    Console.WriteLine("Enter your password");
                                    string kode = Console.ReadLine();
                                    Console.Clear();

                                    bool rigtigtEllerForkertBrugernavnOgKodeord = CheckBrugernavn(brugernavn, kode);
                                    if (rigtigtEllerForkertBrugernavnOgKodeord == true)
                                    {
                                        Console.WriteLine("You're now logged in as {0}, you're now charging", brugernavn);
                                        DateTime start = DateTime.Now;
                                        Console.WriteLine("press enter when you're ready to log out");
                                        Console.ReadLine();
                                        DateTime slut = DateTime.Now;
                                        double pris = BeregnPriser(start, slut);
                                        string besked = brugernavn + "\tstart: " + start + "\tstop: " + slut + "\t" + pris + " kr.\r\n";
                                        SendFilTilLadeStander(brugernavn, besked);
                                        SendLogFilTilLadeStander(brugernavn, start, slut, pris);
                                        Console.WriteLine("do you want to:\n1. view your charging history\n2. log out\nchoose a number");
                                        int slutValg = Convert.ToInt32(Console.ReadLine());
                                        if (slutValg == 2)
                                        {
                                            Console.Clear();
                                            VisBrugerHistorik(brugernavn);
                                            Console.WriteLine("press enter to continue");
                                            Console.ReadLine();
                                            break;
                                        }
                                    }
                                    else if (rigtigtEllerForkertBrugernavnOgKodeord == false)
                                    {
                                        Console.WriteLine("we can't find your user, did you write it correctly? please try over (press enter to continue)");
                                        Console.ReadLine();
                                        continue;
                                    }
                                    else
                                    {
                                        Console.WriteLine("something went wrong, please try again (press enter to continue");
                                        Console.ReadLine();
                                    }
                                    break;
                                }
                            case 2:
                                {
                                    string titelEngelsk = "Overview for prices in the next 12 hours:", afsluttendeBeskedEngelsk = "\nPress enter to continue";
                                    VisElPriser(titelEngelsk, afsluttendeBeskedEngelsk);
                                    break;
                                }
                            case 3:
                                {
                                    Console.Clear();
                                    Console.WriteLine("Log in as Service worker");
                                    Console.WriteLine("Type in your username");
                                    string serviceBrugernavn = Console.ReadLine().ToLower().Replace(" ", "");
                                    Console.WriteLine("Type in your password");
                                    string serviceKode = Console.ReadLine();
                                    bool logInd = CheckServiceBrugernavn(serviceBrugernavn, serviceKode);
                                    if (logInd == true)
                                    {
                                        Console.Clear();
                                        string startInfo;
                                        if (File.Exists("ServiceLog"))
                                            startInfo = File.ReadAllText("ServiceLog");
                                        else
                                            startInfo = "ingen;aldrig";
                                        int position = startInfo.IndexOf(';');
                                        Console.WriteLine("You're now logged in as " + serviceBrugernavn + "\nLast servicecheck was:\n" + startInfo.Substring(position + 1) + "\tdone by " + startInfo.Substring(0, position) + "\n1. Check the total charging time for the station\n2. check complete history for the last 5 years\n3. Log out");
                                        int brugerValg = Convert.ToInt32(Console.ReadLine());
                                        if (brugerValg == 1)
                                        {
                                            string slutBesked = "Press enter to continue";
                                            VisLadeTid(serviceBrugernavn, slutBesked);
                                            continue;
                                        }
                                        else if (brugerValg == 2)
                                            VisHistorik();
                                        else if (brugerValg == 3)
                                            break;
                                    }
                                    else
                                    {
                                        Console.Clear();
                                        Console.WriteLine("we can't find your user, did you write it correctly? please try again (press enter to continue)");
                                        Console.ReadLine();
                                    }
                                    break;
                                }
                            case 4:
                                {
                                    valgAfNytSprog = true;
                                    break;
                                }
                            default:
                                break;

                        }
                    }
                    while (valgAfNytSprog == false);


                }


            } while (true);
        }
        static void SendFilTilLadeStander(string filnavn, string besked)
        {
            string stiTilMappe = @"\\Filserver\\Ladestander\" + filnavn + ".txt";
            File.AppendAllText(stiTilMappe, besked);
        }
        static void SendLogFilTilLadeStander(string brugernavn, DateTime start, DateTime slut, double pris)
        {
            string stiTilMappe = @"\\Filserver\\Ladestander\Logfil.txt", besked;
            besked = brugernavn + ";" + start + ";" + slut + ";" + pris + "\r\n";
            File.AppendAllText(stiTilMappe, besked);
        }
        static bool CheckBrugernavn(string brugernavn, string kode)
        {
            string[] nummerpladerOgKoder = File.ReadAllLines("Nummerplader og koder");
            foreach (string linje in nummerpladerOgKoder)
            {
                int position = linje.IndexOf(';');
                if (position < 0)
                    continue;

                string rigtigtNavn = linje.Substring(0, position), rigtigKode = linje.Substring(position + 1);
                if (brugernavn == rigtigtNavn && kode == rigtigKode)
                {
                    return true;
                }
            }
            return false;
        }
        static void VisElPriser(string titel, string afsluttendeBesked)
        {
            Console.Clear();
            Console.WriteLine(titel);
            DateTime tidspunkt = DateTime.Now;
            string[] timerOgPriser = File.ReadAllLines("El Priser.txt");
            for (int i = 0; i <= 12; i++)
            {

                int timePlusEn = tidspunkt.AddHours(i).Hour;
                int position = timerOgPriser[timePlusEn].IndexOf(';');
                string timeNummer = timerOgPriser[timePlusEn].Substring(0, position), timePris = timerOgPriser[timePlusEn].Substring(position + 1);
                Console.WriteLine("kl:{0} - {1} kr.", timeNummer, timePris);
            }
            Console.WriteLine(afsluttendeBesked);
            Console.ReadLine();
        }
        static double BeregnPriser(DateTime startTime, DateTime stopTime)
        {
            string[] timerOgPriser = File.ReadAllLines("El Priser.txt");
            TimeSpan tidBrugt = stopTime - startTime;
            int startTid = startTime.Hour, stopTid = startTime.Hour, timerBrugt = tidBrugt.Hours, timeNu = DateTime.Now.Hour;
            double prisITimen = 0, prisIAlt = 0, fraktionAfTidBrugt = tidBrugt.TotalHours;
            if (tidBrugt.Hours > 0)
            {
                for (int i = 0; i <= tidBrugt.Hours; i++)
                {
                    int timePlusEn = startTime.AddHours(i).Hour;
                    int position = timerOgPriser[timePlusEn].IndexOf(';');
                    prisITimen = Convert.ToDouble(timerOgPriser[timePlusEn].Substring(position + 1));
                    prisIAlt += prisITimen;
                }
            }
            int nyPosition = timerOgPriser[timeNu].IndexOf(';');
            prisITimen = Convert.ToDouble(timerOgPriser[timeNu].Substring(nyPosition + 1));
            double fraktionsPris = prisITimen * fraktionAfTidBrugt;
            prisIAlt += fraktionsPris;
            return prisIAlt;
        }
        static void VisHistorik()
        {
            string[] fuldHistorik = File.ReadAllLines(@"\\Filserver\\Ladestander\Logfil.txt");
            DateTime minusFemAar = DateTime.Now.AddYears(-5);
            foreach (string linje in fuldHistorik)
            {
                string[] splittetHistorik = linje.Split(";");
                TimeSpan checkHvorGammel = Convert.ToDateTime(splittetHistorik[1]) - minusFemAar;
                if (checkHvorGammel.Days >= 0)
                {
                    Console.WriteLine(splittetHistorik[0] + "\tstart: " + splittetHistorik[1] + "\tstop: " + splittetHistorik[2] + "\t" + splittetHistorik[3] + " kr.");
                }
            }
        }
        static void VisBrugerHistorik(string brugernavn)
        {
            string[] fuldHistorik = File.ReadAllLines(@"\\Filserver\\Ladestander\Logfil.txt");
            DateTime minusFemAar = DateTime.Now.AddYears(-5);
            foreach (string linje in fuldHistorik)
            {
                string[] splittetHistorik = linje.Split(";");
                TimeSpan checkHvorGammel = Convert.ToDateTime(splittetHistorik[1]) - minusFemAar;
                if (checkHvorGammel.Days >= 0 && splittetHistorik[0] == brugernavn)
                {
                    Console.WriteLine(splittetHistorik[0] + "\tstart: " + splittetHistorik[1] + "\tstop: " + splittetHistorik[2] + "\t" + splittetHistorik[3] + " kr.");
                }
            }
        }
        static bool CheckServiceBrugernavn(string brugernavn, string kode)
        {
            string[] nummerpladerOgKoder = File.ReadAllLines("ServicePersoner.txt");
            foreach (string linje in nummerpladerOgKoder)
            {
                int position = linje.IndexOf(';');
                if (position < 0)
                    continue;

                string rigtigtNavn = linje.Substring(0, position).ToLower().Replace(" ", ""), rigtigKode = linje.Substring(position + 1);
                if (brugernavn == rigtigtNavn && kode == rigtigKode)
                {
                    return true;
                }
            }
            return false;
        }
        static void VisLadeTid(string brugerNavn, string slutBesked)
        {
            Console.Clear();
            DateTime serviceTjekTid = DateTime.Now;
            string[] fuldHistorik = File.ReadAllLines(@"\\Filserver\\Ladestander\Logfil.txt");
            TimeSpan tidIAlt = TimeSpan.FromMilliseconds(0);
            foreach (string linje in fuldHistorik)
            {
                string[] splittetHistorik = linje.Split(";");
                TimeSpan tidOpladet = Convert.ToDateTime(splittetHistorik[2]) - Convert.ToDateTime(splittetHistorik[1]);
                tidIAlt += tidOpladet;
            }
            Console.WriteLine(tidIAlt);
            Console.WriteLine(slutBesked);
            if (File.Exists("ServiceLog"))
                File.Delete("ServiceLog");
            File.AppendAllText("ServiceLog", brugerNavn + ";" + serviceTjekTid);
            Console.ReadLine();
        }
    }
}
