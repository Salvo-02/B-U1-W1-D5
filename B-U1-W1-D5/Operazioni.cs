using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace B_U1_W1_D5
{
    public static class Operazioni
    {

        private static List<Contribuente> Clienti { get; } = new List<Contribuente>();

        private static decimal CalcolaImposta(decimal RedditoAnnuale)
        {
            decimal imposta = 0m;
            decimal reddito = RedditoAnnuale;
            if (reddito <= 15000)
            {
                imposta = reddito * 0.23m;
            }
            else if (reddito <= 28000)
            {
                imposta = 15000 * 0.23m + (reddito - 15000) * 0.25m;
            }
            else if (reddito <= 50000)
            {
                imposta = 15000 * 0.23m + 13000 * 0.25m + (reddito - 28000) * 0.35m;
            }
            else if (reddito <= 75000)
            {
                imposta = 15000 * 0.23m + 13000 * 0.25m + 22000 * 0.35m + (reddito - 50000) * 0.41m;
            }
            else
            {
                imposta = 15000 * 0.23m + 13000 * 0.25m + 22000 * 0.35m + 25000 * 0.41m + (reddito - 75000) * 0.43m;
            }

            return imposta;
        }

        private static string Tastiera(string msg)
        {
            Console.WriteLine(msg);
            return Console.ReadLine();
        }


        private static void RegistraCliente()
        {
            var NuovoContribuente = new Contribuente(Tastiera("Inserisci il tuo nome:"), Tastiera("Inserisci il tuo cognome:"), Tastiera("Inserisci la tua data di nascita:"), Tastiera("Inserisci il tuo codice fiscale:"), Tastiera("Inserisci il tuo sesso:"), Tastiera("Inserisci la tua residenza:"), decimal.Parse(Tastiera("Inserisci il tuo reddito annuale:")));
            Clienti.Add(NuovoContribuente);
            Console.WriteLine("Utente inserito");
            Menu();
        }

        private static void GuardaClienti()
        {
            foreach (var item in Clienti)
            {
                Console.WriteLine($"""
                  
                    Contribuente: {item.Nome},
                    nato il {item.DataNascita},
                    residente in {item.ComuneResidenza},
                    codice fiscale:{item.CodiceFiscale}
                    Reddito dichiarato: {item.RedditoAnnuale}
                    IMPOSTA DA VERSARE: {CalcolaImposta(item.RedditoAnnuale)}
                    """);

            }
            Menu();
        }

        public static void Menu()
        {
            int Scelta = int.Parse(Tastiera("""
               =======Scegli un operazione:=========
               1.Registra cliente
               2.Calcola imposta
               3.Esci
               """

                ));
            switch (Scelta)
            {
                case 1:
                    RegistraCliente();
                    break;
                case 2:
                    GuardaClienti();
                    break;
                case 3:
                    Environment.Exit(0);
                    break;
                default:
                    Console.WriteLine("Questa funzione non è presente");
                    Menu();
                    break;




            }

        }
    }
}
