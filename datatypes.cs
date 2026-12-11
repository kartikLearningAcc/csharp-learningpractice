// See https://aka.ms/new-console-template for more information
using objprograming;// this is like package in java 
using MyApp;
public class entryPointPrg{
 public static void Main(){
Console.WriteLine("Hello, david");
string firstnaem="            maria           ";
string secondname="   scott  ";
Console.WriteLine($"my friends are{firstnaem} and {secondname.Trim()}");
string friends=$"my friends are{firstnaem} and {secondname}";
Console.WriteLine($" ");
int a =int.MaxValue;
int b=int.MinValue;
System.Console.WriteLine("int max value is: " + a +" "+"int min value is"+b);

double maxdou = double.MaxValue;
double mindou = double.MinValue;
Console.WriteLine($"The range of double is {mindou} to {maxdou}");

decimal mindec = decimal.MinValue;
decimal maxdec = decimal.MaxValue;
Console.WriteLine($"The range of the decimal type is {mindec} to {maxdec}");


//comparision
System.Console.WriteLine("Notice that the math with the decimal type has more digits to the right of the decimal point.");
System.Console.WriteLine("The M suffix on the numbers indicates that a constant should use the decimal type. Otherwise, the compiler assumes the double type.");
System.Console.WriteLine("this is for double");
double ad = 1.0;
double bd = 3.0;
Console.WriteLine(ad/bd);
System.Console.WriteLine("this is for decimal");
decimal c = 1.0M;
decimal d = 3.0M;
Console.WriteLine(c/d);


long longvarimax= long.MaxValue;
long longvarimin=long.MinValue;
System.Console.WriteLine("long max is"+longvarimax+"long min is"+longvarimin);




ListPractice.Run();
 }
}