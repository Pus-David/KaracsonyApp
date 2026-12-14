using KaracsonyApp;

List<Ajandekok> ajandekok = new List<Ajandekok>();

foreach (var sor in File.ReadAllLines("ajandekok.txt").Skip(1))
{
    var adatok = sor.Split('|');

    Ajandekok ajandekAdatok = new Ajandekok(
        adatok[0],
        adatok[1],
        adatok[2],
        adatok[3],
        int.Parse(adatok[4]),
        int.Parse(adatok[5]),
        bool.Parse(adatok[6])
    );

    ajandekok.Add(ajandekAdatok);
}

Console.WriteLine($"Beolvasott ajándékok száma: {ajandekok.Count} db");
Console.WriteLine();

Console.WriteLine("1. Szűrés és egyedi értékek:");

int becsomagoltKisAjandekok = ajandekok.Count(a => a.Becsomagolva == true && a.SulyGramm <= 1000);

Console.WriteLine($"Becsomagolt, legfeljebb 1000 grammos ajándékok: {becsomagoltKisAjandekok} db");

var kategoriak = ajandekok.Select(a => a.Kategoria).Distinct();

Console.WriteLine($"Előforduló kategóriák: {string.Join(", ", kategoriak)}");
Console.WriteLine();


Console.WriteLine("2. Top 3 legértékesebb karácsonyi ajándék:");

var top3 = ajandekok.OrderByDescending(a => a.GyartasiKoltsegEur).Take(3);

foreach (var ajandek in top3)
{
    Console.WriteLine(ajandek);
}

Console.WriteLine();


Console.WriteLine("3. Aggregációs statisztikák:");

int osszsuly = ajandekok.Sum(a => a.SulyGramm);
Console.WriteLine($"Ajándékok összsúlya: {osszsuly} g");

double atlagkoltseg = ajandekok.Average(a => a.GyartasiKoltsegEur);
Console.WriteLine($"Átlagos gyártási költség: {atlagkoltseg:F1} EUR");

int legnagyobbSuly = ajandekok.Max(a => a.SulyGramm);
Console.WriteLine($"Legnagyobb súly: {legnagyobbSuly} g");

int legkisebbSuly = ajandekok.Min(a => a.SulyGramm);
Console.WriteLine($"Legkisebb súly: {legkisebbSuly} g");

Console.WriteLine();


Console.WriteLine("4. Elemkeresés és szélsőértékek:");

var legdragabb = ajandekok.OrderByDescending(a => a.GyartasiKoltsegEur).First();

Console.WriteLine($"Legdrágább ajándék: {legdragabb.Kod} - {legdragabb.AjandekNev} ({legdragabb.GyartasiKoltsegEur} EUR)");

var legkonnyebb = ajandekok.OrderBy(a => a.SulyGramm).First();

Console.WriteLine($"Legkönnyebb ajándék: {legkonnyebb.Kod} - {legkonnyebb.AjandekNev} ({legkonnyebb.SulyGramm} g)");

var keresett = ajandekok.FirstOrDefault(a => a.Kod == "AJ-105");

if (keresett != null)
{
    Console.WriteLine($"AJ-105 kódú ajándék: {keresett.AjandekNev} ({keresett.Kategoria} - {keresett.Muhely})");
}

var elsoElektronika = ajandekok.FirstOrDefault(a => a.Kategoria == "Elektronika" && a.Becsomagolva == false);

if (elsoElektronika != null)
{
    Console.WriteLine($"Első becsomagolatlan elektronikai ajándék: {elsoElektronika.Kod} - {elsoElektronika.AjandekNev}");
}

Console.WriteLine();


Console.WriteLine("5. Logikai vizsgálatok:");

bool van2000feletti = ajandekok.Any(a => a.SulyGramm > 2000);

Console.WriteLine($"Van 2000 gramm feletti ajándék: {(van2000feletti ? "Igen" : "Nem")}");

bool mindenLegalabb10 = ajandekok.All(a => a.GyartasiKoltsegEur >= 10);

Console.WriteLine($"Minden ajándék költsége legalább 10 EUR: {(mindenLegalabb10 ? "Igen" : "Nem")}");

var muhelyek = ajandekok.Select(a => a.Muhely).Distinct().ToList();

bool jegpalota = muhelyek.Contains("Jegpalota-muhely");

Console.WriteLine($"Szerepel a Jegpalota-muhely: {(jegpalota ? "Szerepel" : "Nem szerepel")}");

Console.WriteLine();


Console.WriteLine("6. Műhelyenkénti összesítés:");

var csoportok = ajandekok.GroupBy(a => a.Muhely);

foreach (var csoport in csoportok)
{
    Console.WriteLine($"- {csoport.Key}: {csoport.Count()} db ajándék | Összköltség: {csoport.Sum(a => a.GyartasiKoltsegEur)} EUR");
}

Console.WriteLine();


var szanraKesz = ajandekok.Where(a => a.Becsomagolva == true).OrderBy(a => a.AjandekNev).Select(a => $"{a.Kod};{a.AjandekNev};{a.Kategoria};{a.SulyGramm};{a.GyartasiKoltsegEur}");

File.WriteAllLines("szanra_kesz_ajandekok.txt", szanraKesz);

Console.WriteLine("A szanra_kesz_ajandekok.txt fájl sikeresen elkészült.");