using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _25f_3000_M
{
	internal class Program
	{
		public class Adat
		{
			public int azonosito;
			public string telepules_neve;
			public string rangja;
			public string kistersegi_besorolas;
			public int hektar;
			public int nepesseg;
			public int lakasok_szama;

			public Adat(int azonosito, string telepules_neve, string rangja, string kistersegi_besorolas, int hektar, int nepesseg, int lakasok_szama)
			{
				this.azonosito = azonosito;
				this.telepules_neve = telepules_neve;
				this.rangja = rangja;
				this.kistersegi_besorolas = kistersegi_besorolas;
				this.hektar = hektar;
				this.nepesseg = nepesseg;
				this.lakasok_szama = lakasok_szama;
			}

			public Adat(string[] sortomb)
			{

				this.azonosito = int.Parse(sortomb[0]);
				this.telepules_neve = sortomb[1];
				this.rangja = sortomb[2];
				this.kistersegi_besorolas = sortomb[3];
				this.hektar = int.Parse(sortomb[4]);
				this.nepesseg = int.Parse(sortomb[5]);
				this.lakasok_szama = int.Parse(sortomb[6]);
			}
		}

		static List<Adat> Beolvasas(string fajlnev)
		{
			List<Adat> list = new List<Adat>();

			StreamReader sr = new StreamReader(fajlnev, Encoding.UTF8);

			while (!sr.EndOfStream)
			{
				string sor = sr.ReadLine();
				string[] sortomb = sor.Split('\t');
				Adat t = new Adat(sortomb);
				list.Add(t);
			}
			sr.Close();
			return list;
		}

		static void Main(string[] args)
		{

			List<Adat> lista = Beolvasas("input_M.txt");

			//Console.WriteLine(lista.Count);

			Console.WriteLine("38. Készítsen kimutatást kistérségi bontásban, amelyben megadja az egyes kistérségek településeinek a számát!");


			// Ilyesmi kell, hogy:
			// Szegedi: 4db
			// Mórahalomi: 2db
			// Makói: 1db

			Dictionary<string, int> szotar_38 = Csoportositas_38(lista);

			foreach (string kulcs in szotar_38.Keys)
			{
				Console.WriteLine($"{kulcs}: {szotar_38[kulcs]} db");
			}
			
			
			Console.WriteLine();



			Dictionary<string, int> szotar_39 = Csoportositas_39(lista);

			foreach (string kulcs in szotar_39.Keys)
			{
				Console.WriteLine($"{kulcs}: {szotar_39[kulcs]} fő");
			}


		}

		static Dictionary<string, int> Csoportositas_38(List<Adat> lista)
		{
			Dictionary<string, int> szotar = new Dictionary<string, int>();

			foreach (Adat adat in lista)
			{
				if (szotar.ContainsKey(adat.kistersegi_besorolas))
				{
					szotar[adat.kistersegi_besorolas] += 1;
				}
				else
				{
					szotar[adat.kistersegi_besorolas] = 1;
				}
			}

			return szotar;
		}

		static Dictionary<string, int> Csoportositas_39(List<Adat> lista)
		{
			Dictionary<string, int> szotar = new Dictionary<string, int>();

			foreach (Adat adat in lista)
			{
				if (szotar.ContainsKey(adat.kistersegi_besorolas))
				{
					szotar[adat.kistersegi_besorolas] += adat.nepesseg;
				}
				else
				{
					szotar[adat.kistersegi_besorolas] = adat.nepesseg;
				}
			}

			return szotar;
		}
	}
}
