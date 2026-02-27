using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;

namespace Lufthansa {
    public struct Csomag {
        public string azonosito;
        public double suly;
        public double terfogat;
    }

    public struct CsaladiCsomag {
        public string csaladAzonositot;
        public double osszsuly;
        public double osszterfogat;
        public List<Csomag> csomagok;
    }

    public struct kontener {
        public int azonosito;
        public int erokar;
        public double jelenlegiSuly;
        public double jelenlegiTerfogat;
        public List<CsaladiCsomag> CsaladiCsomagok;
    }
    internal class Program {

        static Dictionary<string,CsaladiCsomag> beolvas( string txt) {
            Dictionary<string, CsaladiCsomag> család = new Dictionary<string, CsaladiCsomag>();
            StreamReader sr = new StreamReader("../../"+txt);
            while (!sr.EndOfStream) {
                string[] darabok = sr.ReadLine().Split(';');
                Csomag csomag = new Csomag();
                csomag.azonosito = darabok[0];
                csomag.suly = Convert.ToDouble( darabok[2].Replace('.',','));
                csomag.terfogat = Convert.ToDouble(darabok[3].Replace('.', ','));
                if (!család.ContainsKey(darabok[1])) {
                    CsaladiCsomag családicsomag = new CsaladiCsomag();
                    családicsomag.csaladAzonositot = darabok[1];
                    családicsomag.osszsuly = csomag.suly;
                    családicsomag.osszterfogat = csomag.terfogat;
                    családicsomag.csomagok = new List<Csomag>();
                    családicsomag.csomagok.Add(csomag);
                    család[darabok[1]] = családicsomag;
                } else {
                    CsaladiCsomag ismetledo = család[darabok[1]];
                    ismetledo.csomagok.Add(csomag);
                    ismetledo.osszsuly += csomag.suly;
                    ismetledo.osszterfogat += csomag.terfogat;
                    család[darabok[1]] = ismetledo;
                }
            }
            sr.Close();
            return család;
        }

        static kontener[] intikontener() {
            kontener[] kontenerek = new kontener[5];
            int[] erokarok = {-2,-1,0,1,2};
            for (int i = 0; i < 5; i++) {
                kontenerek[i].azonosito = i + 1;
                kontenerek[i].erokar = erokarok[i];
                kontenerek[i].jelenlegiSuly = 0;
                kontenerek[i].jelenlegiTerfogat = 0;
                kontenerek[i].CsaladiCsomagok = new List<CsaladiCsomag>();
            }
            return kontenerek;
        }
        static bool befer_E(kontener k,CsaladiCsomag cs) {
            return ((k.jelenlegiSuly + cs.osszsuly) <= 1500 && (k.jelenlegiTerfogat + cs.osszterfogat) <= 6.0);
        }

        static List<CsaladiCsomag> listabarendezve(Dictionary<string,CsaladiCsomag> cs) {
            List<CsaladiCsomag> cslista = new List<CsaladiCsomag>();
            foreach (KeyValuePair<string, CsaladiCsomag> item in cs) {
                cslista.Add(item.Value);
            }
            return cslista;
        }
        static void rendezes(List<CsaladiCsomag> cslista) {
            for (int i = 0; i < cslista.Count-1; i++) {
                for (int j = i+1; j < cslista.Count; j++) {
                    if (cslista[i].osszsuly < cslista[j].osszsuly) {
                        (cslista[i], cslista[j]) = (cslista[j], cslista[i]);
                    }
                }
            }
        }
        static double a_gravitációs_közép(kontener[] k) {
            double súly = 0;
            double szorzat = 0;
            for (int i = 0; i < k.Length; i++) {
                szorzat += k[i].jelenlegiSuly * k[i].erokar;
                súly += k[i].jelenlegiSuly;
            }
            return szorzat / súly;
        }
        static void moho_algoritmus(Dictionary<string,CsaladiCsomag> cs, kontener[] k) {
            List<CsaladiCsomag> cslista = listabarendezve(cs);
            rendezes(cslista);
            foreach (CsaladiCsomag item in cslista) {
                int maxi = 0;
                double CG = 100000.0;
                for (int i = 0; i < k.Length; i++) {
                    if (befer_E(k[i],item)) {
                        double szorzat = 0;
                        double suly = 0;
                        for (int j = 0; j < k.Length; j++) {
                            szorzat += k[j].jelenlegiSuly * k[j].erokar;
                            suly += k[j].jelenlegiSuly;
                        }
                        szorzat += item.osszsuly * k[i].erokar;
                        suly += item.osszsuly;
                        double ÚjCG= szorzat / suly;
                        if (Math.Abs(ÚjCG)< Math.Abs(CG)) {
                            maxi = i;
                            CG = ÚjCG;
                        }

                    }
                }
                k[maxi].jelenlegiSuly += item.osszsuly;
                k[maxi].jelenlegiTerfogat += item.osszterfogat;
                k[maxi].CsaladiCsomagok.Add(item);
            }
        }

        static void Main(string[] args) {

            Dictionary<string, CsaladiCsomag> dik = beolvas("adatok.txt");
            kontener[] k = intikontener();
            moho_algoritmus(dik, k);
            Console.WriteLine("--- LUFTHANSA JÁRAT RAKODÁSI TERV ---");
            Console.WriteLine();
            foreach (kontener item in k) {
                Console.WriteLine($"konténer {item.azonosito} (erőkar: {item.erokar}): {item.jelenlegiSuly} Kg / {item.jelenlegiTerfogat}m^3 - {item.CsaladiCsomagok.Count} család");
            }
            double Kozepponti_Gravitacio = a_gravitációs_közép(k);
            Console.WriteLine();
            Console.WriteLine($"A repülőgép VÉGSŐ súlypontja (CG): {Kozepponti_Gravitacio:F4}");
            if (Math.Abs(Kozepponti_Gravitacio)<0.5) {
                Console.WriteLine("A gép tökéletes egyensúlyban van. Felszállás engedélyezve!");
            } else {
                Console.WriteLine("nem szálhat fel");
            }
            
        }
    }
}
