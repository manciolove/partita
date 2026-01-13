using System;

namespace partitaCalcio
{
	internal class Program
	{
		static Random rand = new Random();

		// minuti di recupero
		static int CalcolaRecupero()
		{
			return rand.Next(1, 6); 
		}

		// cartellini
		static void Cartellini(int[] squadra, int[] gialli, int minuto)
		{
			int gioc = rand.Next(0, squadra.Length);
			while (squadra[gioc] == 0)
			{
				gioc = rand.Next(0, squadra.Length);
			}

			gialli[gioc]++;
			squadra[gioc] = squadra[gioc] - 5;
			if (squadra[gioc] < 0)
			{
				squadra[gioc] = 0;
			}

			Console.WriteLine("minuto " + minuto + ": cartellino giallo giocatore " + (gioc + 1));

			if (gialli[gioc] >= 2)
			{
				squadra[gioc] = 0;
				Console.WriteLine("minuto " + minuto + ": cartellino rosso giocatore " + (gioc + 1));
			}
		}

		// sostituzioni
		static void Cambi(int[] squadra, int[] panchina, int maxCambi, ref int cambiEffettuati, int minuto)
		{
			if (cambiEffettuati >= maxCambi)
			{
				return;
			}

			int debole = 0;
			for (int i = 0; i < squadra.Length; i++)
			{
				if (squadra[i] > 0 && squadra[i] < squadra[debole])
				{
					debole = i;
				}
			}

			int forte = 0;
			for (int i = 0; i < panchina.Length; i++)
			{
				if (panchina[i] > panchina[forte])
				{
					forte = i;
				}
			}

			if (panchina[forte] > squadra[debole])
			{
				int temp = squadra[debole];
				squadra[debole] = panchina[forte];
				panchina[forte] = temp;
				cambiEffettuati++;

				Console.WriteLine("minuto " + minuto + ": sostituzione giocatore " + (debole + 1));
			}
		}

		// infortuni
		static void Infortunio(int[] squadra, int minuto)
		{
			int gioc = rand.Next(0, squadra.Length);
			while (squadra[gioc] == 0)
			{
				gioc = rand.Next(0, squadra.Length);
			}

			int perdita = rand.Next(15, 21);
			squadra[gioc] = squadra [gioc] - perdita;

			if (squadra[gioc] < 0)
			{
				squadra[gioc] = 0;
			}

			Console.WriteLine("minuto " + minuto + ": infortunio giocatore " + (gioc + 1));
		}

		// calo fisico
		static void Stanchezza(int[] squadra, int minuto)
		{
			for (int i = 0; i < squadra.Length; i++)
			{
				if (squadra[i] > 0)
				{
					squadra[i] = squadra[i] - 2;

					if (squadra[i] < 0)
					{
						squadra[i] = 0;
					}
				}
			}
			Console.WriteLine("minuto " + minuto + ": calo fisico squadra");
		}

		// rigore o punizione
		static bool EventoSpeciale(int minuto)
		{
			int prob = rand.Next(0, 100);
			if (minuto > 80)
			{
				prob = prob + 10;
			}
			if (prob < 5)
			{
				return true;
			}
			else
			{
				return false;
			}
		}

		// gol 
		static int RandomGol()
		{
			return rand.Next(0, 11);
		}

		static void Main(string[] args)
		{
			int[] squadraA = new int[11];
			int[] squadraB = new int[11];
			int[] golGiocatoriA = new int[11];
			int[] golGiocatoriB = new int[11];
			int[] gialliA = new int[11];
			int[] gialliB = new int[11];
			int[] panchinaA = new int[5];
			int[] panchinaB = new int[5];

			for (int i = 0; i < 11; i++)
			{
				squadraA[i] = rand.Next(30, 101);
				squadraB[i] = rand.Next(30, 101);
			}
			for (int i = 0; i < 5; i++)
			{
				panchinaA[i] = rand.Next(30, 101);
				panchinaB[i] = rand.Next(30, 101);
			}

			int totaleA = 0, totaleB = 0;
			for (int i = 0; i < 11; i++)
			{
				totaleA += squadraA[i];
				totaleB += squadraB[i];
			}

			int golA = 0, golB = 0;
			int cambiA = 0, cambiB = 0;

			Console.Write("squadra a: ");
			for (int i = 0; i < 11; i++) Console.Write("[" + squadraA[i] + "]");
			Console.WriteLine();
			Console.Write("squadra b: ");
			for (int i = 0; i < 11; i++) Console.Write("[" + squadraB[i] + "]");
			Console.WriteLine("");
			Console.WriteLine("-------------------------");

			int recupero = CalcolaRecupero();
			int minutiTotali = 90 + recupero;

			for (int minuto = 1; minuto <= minutiTotali; minuto++)
			{
				int sceltaEvento = rand.Next(0, 100);
				bool eventoAvvenuto = false;

				// gol
				if (eventoAvvenuto == false)
				{
					if (RandomGol() < 1 || EventoSpeciale(minuto) == true)
					{
						int totale = 0;
						for (int i = 0; i < 11; i++) totale += squadraA[i] + squadraB[i];

						if (totale > 0)
						{
							int rnd = rand.Next(0, totale);
							if (rnd < totaleA)
							{
								int marc;
								do { marc = rand.Next(0, 11); } while (squadraA[marc] == 0);
								golA++;
								golGiocatoriA[marc]++;
								Console.WriteLine("minuto " + minuto + ": gol squadra a");
							}
							else
							{
								int marc;
								do { marc = rand.Next(0, 11); } while (squadraB[marc] == 0);
								golB++;
								golGiocatoriB[marc]++;
								Console.WriteLine("minuto " + minuto + ": gol squadra b");
							}
							eventoAvvenuto = true;
						}
					}
				}

				// cartellini
				if (eventoAvvenuto == false)
				{
					if (sceltaEvento < 10)
					{
						Cartellini(squadraA, gialliA, minuto);
						eventoAvvenuto = true;
					}
				}

				// infortunio
				if (eventoAvvenuto == false)
				{
					if (sceltaEvento >= 10 && sceltaEvento < 20)
					{
						Infortunio(squadraA, minuto);
						eventoAvvenuto = true;
					}
				}

				// calo fisico
				if (eventoAvvenuto == false)
				{
					if (sceltaEvento >= 20 && sceltaEvento < 30)
					{
						Stanchezza(squadraA, minuto);
						eventoAvvenuto = true;
					}
				}

				// sostituzione
				if (eventoAvvenuto == false)
				{
					if (sceltaEvento >= 30 && sceltaEvento < 40)
					{
						Cambi(squadraA, panchinaA, 5, ref cambiA, minuto);
						eventoAvvenuto = true;
					}
				}

				// niente evento
				if (eventoAvvenuto == false)
				{
					Console.WriteLine("minuto " + minuto + ": nessun evento");
				}
			}

			Console.WriteLine("fine partita");
			Console.WriteLine("risultato finale: squadra a " + golA + " - " + golB + " squadra b");

			int maxGolA = 0, maxGiocA = 0;
			for (int i = 0; i < 11; i++)
			{
				if (golGiocatoriA[i] > maxGolA)
				{
					maxGolA = golGiocatoriA[i];
					maxGiocA = i;
				}
			}

			int maxGolB = 0, maxGiocB = 0;
			for (int i = 0; i < 11; i++)
			{
				if (golGiocatoriB[i] > maxGolB)
				{
					maxGolB = golGiocatoriB[i];
					maxGiocB = i;
				}
			}

			Console.WriteLine("miglior marcatore squadra a: giocatore " + (maxGiocA + 1) + " gol " + maxGolA);
			Console.WriteLine("miglior marcatore squadra b: giocatore " + (maxGiocB + 1) + " gol " + maxGolB);
			Console.WriteLine("minuti di recupero: " + recupero);
			// dettagli squadra a
			Console.WriteLine("dettagli squadra a:");
			for (int i = 0; i < 11; i++)
			{
				if (gialliA[i] > 0)
					Console.WriteLine("giocatore " + (i + 1) + " ha preso " + gialliA[i] + " giallo/i");

				if (squadraA[i] == 0)
				{
					if (gialliA[i] >= 2)
						Console.WriteLine("giocatore " + (i + 1) + " è stato espulso (rosso)");
					else
						Console.WriteLine("giocatore " + (i + 1) + " è infortunato");
				}
			}

			// dettagli squadra b
			Console.WriteLine("dettagli squadra b:");
			for (int i = 0; i < 11; i++)
			{
				if (gialliB[i] > 0)
					Console.WriteLine("giocatore " + (i + 1) + " ha preso " + gialliB[i] + " giallo/i");

				if (squadraB[i] == 0)
				{
					if (gialliB[i] >= 2)
						Console.WriteLine("giocatore " + (i + 1) + " è stato espulso (rosso)");
					else
						Console.WriteLine("giocatore " + (i + 1) + " è infortunato");
				}
			}


		}
	}
}
