// See https://aka.ms/new-console-template for more information
Console.WriteLine("Hello modulo!");
/*int m1 = 1;
int m2 = 2;
int m3 = 3;
int nosnost = 10;

if (m1 <= nosnost && m2 <= nosnost && m3 <= nosnost)
{
    if (m1 + m2 <= nosnost) { }
    if (m1 + m3 <= nosnost) { }    
    if (m2+m3 <= nosnost) {}    


}
*/
/*
int[] hraci = new int[3];
// 0 - počet pokusů 1. hráč
hraci[0] = 2;
hraci[1] = 10;
hraci[2] = 3;
Array.Sort( hraci );
foreach (int i in hraci)
{
  Console.Write(i+", ");
}
Console.WriteLine();
Console.WriteLine(hraci[hraci.Length-1]);*/
/*int[] pole = new int[100];
int[] cetnost = new int[15];

Random rnd = new Random();
for (int i = 0; i < pole.Length; i++)
{
  pole[i] = rnd.Next(1, 16);
  cetnost[pole[i] - 1]++;
}
*/


string[] teams = new String[4];
teams[0] = "T1";
teams[1] = "T2";
teams[2] = "T3";
teams[3] = "T4";

int[] games = new int[4];
games[0] = 0;
games[1] = 0;
games[2] = 0;
games[3] = 0;

Random rnd = new Random();


int t1 = rnd.Next(0, teams.Length);
int t2 = 0;
int t3 = 0;
do {
  t2 = rnd.Next(0, teams.Length);
  
} while (t1 == t2);
Console.WriteLine(teams[t1] + ":" + teams[t2]);

do {
  t3 = rnd.Next(0, teams.Length);
  
} while (t2 == t3);

Console.WriteLine(teams[t1]+":"+teams[t3]);



