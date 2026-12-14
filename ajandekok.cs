using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

namespace KaracsonyApp;

public class Ajandekok
{
    public string Kod { get; set; }
    public string AjandekNev { get; set; }
    public string Kategoria { get; set; }
    public string Muhely { get; set; }
    public int SulyGramm { get; set; }
    public int GyartasiKoltsegEur { get; set; }
    public bool Becsomagolva { get; set; }

    public Ajandekok(string kod,string ajandekNev,string kategoria,string muhely,int sulyGramm,int gyartasiKoltsegEur,bool becsomagolva)
    {
        Kod = kod;
        AjandekNev = ajandekNev;
        Kategoria = kategoria;
        Muhely = muhely;
        SulyGramm = sulyGramm;
        GyartasiKoltsegEur = gyartasiKoltsegEur;
        Becsomagolva = becsomagolva;
    }

    public override string ToString()
    {
        return $"[{Kod}] - {AjandekNev} ({Kategoria} | {Muhely}) - Súly: {SulyGramm} g | Költség: {GyartasiKoltsegEur} EUR";
    }
}
