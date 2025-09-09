
// int hitpoint = 100 + 50 * 2;
// string name = "micke";

// hitpoint = hitpoint - 10;
// hitpoint -= 5;
// hitpoint--; 



// Console.WriteLine($"HP: {hitpoint}");

// if (hitpoint <= 190)
// {
//     Console.WriteLine("skadad");
// }

// Console.ReadLine(); 
int points = 0;
Console.WriteLine("välkommen till sepehrs frågesport om c#!");
Console.WriteLine("fråga 1: vad är c#?");
Console.WriteLine("1. ett programmeringsspråk");
Console.WriteLine("2. en musiksjanger");
Console.WriteLine("3. en stad i sverige");
string answer1 = Console.ReadLine();
if (answer1 == "1")
{
    points += 5;
    Console.WriteLine("rätt svar!");
}
else
{
    Console.WriteLine("fel svar!");
}
Console.WriteLine("fråga 2: vad är .net?");
Console.WriteLine("1. en ramverk för att bygga applikationer");
Console.WriteLine("2. en typ av fisk");
Console.WriteLine("3. en sport");
string answer2 = Console.ReadLine();
if (answer2 == "1")
{
    points += 10;
    Console.WriteLine("rätt svar!");
}
else
{
    Console.WriteLine("fel svar!");
}
Console.WriteLine("fråga 3: vad används c# oftast för?");
Console.WriteLine("1. webbutveckling");
Console.WriteLine("2. mobilapputveckling");
Console.WriteLine("3. spelutveckling");
string answer3 = Console.ReadLine();
if (answer3 == "3")
{
    points += 50;
    Console.WriteLine("rätt svar!");
}
else
{
    Console.WriteLine("fel svar!");
}
Console.WriteLine($"du fick {points} poäng!");
Console.WriteLine("tack för att du spelade!");
Console.WriteLine("tryck på enter för att avsluta");
Console.ReadLine();

