using System.Linq;

string[] names = { "Raj", "SaM", "KumAr" };

var upper = names.Select(n => n.ToLower());

foreach (var n in upper)
    Console.WriteLine(n);
