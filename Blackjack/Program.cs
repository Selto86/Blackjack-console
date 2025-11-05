using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using static System.Formats.Asn1.AsnWriter;

namespace Blackjack
{
    public class Program
    {
        public static void DistribH(List<string> JoueurH, List<string> PaquetM) //Ajoute une carte dans la main joueur et la retire de la pioche
        {
            JoueurH.Add(PaquetM[0]);
            PaquetM.RemoveAt(0);
        }

        public static void DistribO(List<string> JoueurO, List<string> PaquetM) //Ajoute une carte dans la main ordi et la retire de la pioche
        {
            JoueurO.Add(PaquetM[0]);
            PaquetM.RemoveAt(0);
        }

        public static void Affichage(List<string> JoueurH, List<string> JoueurO, int ScoreH, int ScoreO, string nom)
        {
            Console.Write("({0} Points) {1} : ", ScoreH, nom);
            for (int i = 0; i < JoueurH.Count; i++)
            {
                Console.Write("{0}", JoueurH[i]);
                if (i < JoueurH.Count - 1)
                {
                    Console.Write(", ");
                }
            }
            Console.Write("\n");

            Console.Write("Ordinateur : ?, "); //le ? cache la première carte
            for (int i = 1; i < JoueurO.Count; i++) //i = 1 car la carte à l'index 0 est celle que l'on cache
            {
                Console.Write("{0}", JoueurO[i]);
                if (i < JoueurO.Count - 1)
                {
                    Console.Write(", ");
                }
            }
            Console.Write("\n");
        }

        public static void Main(string[] args)
        {

            //Initialisations

            Dictionary<string, int> ValCartes = new Dictionary<string, int>(); //Def de toutes les cartes
            ValCartes.Add("A", 1);
            ValCartes.Add("2", 2);
            ValCartes.Add("3", 3);
            ValCartes.Add("4", 4);
            ValCartes.Add("5", 5);
            ValCartes.Add("6", 6);
            ValCartes.Add("7", 7);
            ValCartes.Add("8", 8);
            ValCartes.Add("9", 9);
            ValCartes.Add("10", 10);
            ValCartes.Add("V", 10);
            ValCartes.Add("D", 10);
            ValCartes.Add("R", 10);

            List<string> JoueurH = new List<string>(); //Main joueur
            List<string> JoueurO = new List<string>(); //Main ordi
            List<string> Paquet = ValCartes.Keys.ToList(); //Ajoute cartes dans liste

            int nbPaquet = 0; //Nombre de Paquets
            int ScoreH = 0; //Score joueur
            int ScoreO = 0; //Score ordi

            bool StopJoueur = false; //Vérifie si le joueur joue tjrs
            bool StopOrdinateur = false; //Vérifie si l'ordi joue tjrs
            bool FinPartie = false; //Vérifie si la partie est finie

            Console.WriteLine("Avec combien de paquets souhaitez vous jouer ? (Par défaut : 4)"); //demande nombre de paquets au joueur
            try
            {
                nbPaquet = int.Parse(Console.ReadLine());
                if (nbPaquet <= 0)
                {
                    nbPaquet = 4;
                }

            }
            catch
            {
                nbPaquet = 4;
            }

            Console.WriteLine("Comment vous appelez-vous ?");
            string nom = Console.ReadLine();

            for (int i = 0; i<4*(nbPaquet)-1; i++) //Multiplie paquet -> Ajoute (nombre de couleurs constant * nombre de paquets)
            {
                Paquet.AddRange(ValCartes.Keys.ToList());
            }

            var PaquetM = Paquet.OrderBy(x => Guid.NewGuid()).ToList(); //Mélange paquet

            

            for (int i = 0; i < 2; i++) //Pioche de départ et comptage des points
            {
                DistribH(JoueurH, PaquetM);
                if (JoueurH[JoueurH.Count - 1] == "A" && ScoreH + 11 <= 21) //Si l'humain pioche un as et peut le jouer à 11 points, alors il le joue à 11 points
                {
                    ScoreH += 10 + ValCartes[JoueurH[JoueurH.Count() - 1]];
                }
                else
                {
                    ScoreH += ValCartes[JoueurH[JoueurH.Count() - 1]];
                }

                DistribO(JoueurO, PaquetM);
                if (JoueurO[JoueurO.Count - 1] == "A" && ScoreO + 11 <= 21) //Si l'ordi pioche un as et peut le jouer à 11 points, alors il le joue à 11 points
                {
                    ScoreO += 10 + ValCartes[JoueurO[JoueurO.Count() - 1]];
                }
                else
                {
                    ScoreO += ValCartes[JoueurO[JoueurO.Count() - 1]];
                }
            }

            Console.Write("\n");
            Affichage(JoueurH, JoueurO, ScoreH, ScoreO, nom); //Affiche pioches initiales

            if (ScoreH == 21 || ScoreO == 21) 
            {
                Console.WriteLine("BlackJack !");
                FinPartie = true;
            }

            //Partie

            while (FinPartie == false) //Tant que partie n'est pas finie
            {
                if (StopJoueur == false) //Tour du joueur
                {
                    Console.WriteLine("Voulez-vous piocher une nouvelle carte ?"); //Demande au joueur si il veut piocher ou s'arrêter
                    Console.WriteLine("o - Oui");
                    Console.WriteLine("n - Non");
                    string ChoixJoueur = ""; //Non initialisée dans la boucle car permet à vérifier si la boucle est valide

                    while (ChoixJoueur == "") //Tant qu'un résultat valide n'a pas été donné
                    {
                        ChoixJoueur = Console.ReadLine();

                        if (ChoixJoueur == "o" || ChoixJoueur == "O") // Si il pioche
                        {
                            Console.Write("\n");
                            Console.WriteLine("{0}: Je pioche.", nom);
                            DistribH(JoueurH, PaquetM); //Ajoute une carte dans la main joueur et la retire de la pioche

                            if (JoueurH[JoueurH.Count - 1] == "A" && ScoreH + 11 <= 21) //Si l'humain pioche un as et peut le jouer à 11 points, alors il le joue à 11 points
                            { //Copié collé de la partie du dessus dans l'initialisation, fonctionne tout pareil
                                ScoreH += 10 + ValCartes[JoueurH[JoueurH.Count() - 1]];
                            }
                            else
                            {
                                ScoreH += ValCartes[JoueurH[JoueurH.Count() - 1]];
                            }

                            Affichage(JoueurH, JoueurO, ScoreH, ScoreO, nom); //Affichage car changement
                        }
                        else if (ChoixJoueur == "n" || ChoixJoueur == "N") //Si joueur s'arrête
                        {
                            Console.Write("\n");
                            Console.WriteLine("{0} : Je m'arrête là.", nom);
                            StopJoueur = true; //Joueur ne joue plus 
                        }
                        else //Si aucun résultat valide
                        {
                            Console.WriteLine("Veuillez entrer un résultat valide.");
                        }
                    }
                }

                if (ScoreH >= 21) // Si victoire par main à 21 ou dépassement du score alors fin de partie
                {
                    FinPartie = true;
                    break;
                }

                if (StopOrdinateur == false) //Tour de l'ordi
                {   

                    if (ScoreO < 15) //Joue que si son score est inférieur et 15
                    {
                        Console.Write("\n");
                        Console.WriteLine("Ordinateur: Je pioche."); //Même principe que pour l'humain
                        DistribO(JoueurO, PaquetM);
                        if (JoueurO[JoueurO.Count - 1] == "A" && ScoreO + 11 <= 21) //Si l'ordi pioche un as et peut le jouer à 11 points, alors il le joue à 11 points
                        { //Copié collé de la partie du dessus dans l'initialisation, fonctionne tout pareil
                            ScoreO += 10 + ValCartes[JoueurO[JoueurO.Count() - 1]];
                        }
                        else
                        {
                            ScoreO += ValCartes[JoueurO[JoueurO.Count() - 1]];
                        }
                        Affichage(JoueurH, JoueurO, ScoreH, ScoreO, nom); //Affichage car changement
                    }
                    else
                    {
                        Console.Write("\n");
                        Console.WriteLine("Ordinateur: Je m'arrête là.");
                        StopOrdinateur = true; //L'ordi ne joue plus
                    }
                }

                if (StopOrdinateur == true && StopJoueur == true || ScoreO >= 21) //Fin de partie si 2 joueurs abandonnent ou si l'ordi perd
                {
                    FinPartie = true;
                }
            }

            //Fin

            if (ScoreH <= 21 && ScoreO < ScoreH || ScoreH <= 21 && ScoreO > 21) //Gestion score et vérifie qui gagne -> Cas 1 victoire joueur
            {
                Console.Write("\n");
                Console.WriteLine("Bravo, tu as gagné ! (Score de l'ordinateur : {0})", ScoreO); 
            }
            if (ScoreO <= 21 && ScoreH < ScoreO || ScoreO <= 21 && ScoreH > 21) //-> Cas 2 victoire ordi
            {
                Console.Write("\n");
                Console.WriteLine("Tu as perdu... (Score de l'ordinateur : {0})", ScoreO);
            }
            if (ScoreO == ScoreH)  //-> Cas 3 égalité
            {
                Console.Write("\n");
                Console.WriteLine("Égalité.");
            }
        }
    }
}
