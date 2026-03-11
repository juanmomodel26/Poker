using System;
using System.Diagnostics.CodeAnalysis;
using System.Formats.Asn1;
using System.IO;
using System.Reflection.Metadata;
using System.Runtime.InteropServices;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading;
using System.Threading.Tasks.Sources;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace poker
{
    class Program
    {
        // -----------------------
        // DECLARATION DES DONNEES
        // -----------------------
        // Importation des DL (librairies de code) permettant de gérer les couleurs en mode console
        [DllImport("kernel32.dll")]
        public static extern bool SetConsoleTextAttribute(IntPtr hConsoleOutput, int wAttributes);
        [DllImport("kernel32.dll")]
        public static extern IntPtr GetStdHandle(uint nStdHandle);
        static uint STD_OUTPUT_HANDLE = 0xfffffff5;
        static IntPtr hConsole = GetStdHandle(STD_OUTPUT_HANDLE);
        // Pour utiliser la fonction C 'getchar()' : sasie d'un caractère
        [DllImport("msvcrt")]
        static extern int _getch();

        //-------------------
        // TYPES DE DONNEES
        //-------------------

        // Fin du jeu
        public static bool fin = false;

        // Codes COULEUR
        public enum couleur { VERT = 10, ROUGE = 12, JAUNE = 14, BLANC = 15, NOIRE = 0, ROUGESURBLANC = 252, NOIRESURBLANC = 240 };

        // Coordonnées pour l'affichage
        public struct coordonnees
        {
            public int x;
            public int y;
        }

        // Une carte
        public struct carte
        {
            public char valeur;
            public int famille;
        };

        // Liste des combinaisons possibles
        public enum combinaison { RIEN, PAIRE, DOUBLE_PAIRE, BRELAN, QUINTE, FULL, COULEUR, CARRE, QUINTE_FLUSH };

        // Valeurs des cartes : As, Roi,...
        public static char[] valeurs = { 'A', 'R', 'D', 'V', 'X', '9', '8', '7', '6', '5', '4', '3', '2' };

        // Codes ASCII (3 : coeur, 4 : carreau, 5 : trèfle, 6 : pique)
        public static char[] familles = { '\u2665', '\u2666', '\u2663', '\u2660' };

        // Numéros des cartes à échanger
        public static int[] echange = { 0, 0, 0, 0 };

        // Jeu de 5 cartes
        public static carte[] MonJeu = new carte[5];

        //----------
        // FONCTIONS
        //----------

        // Génère aléatoirement une carte : {valeur;famille}
        // Retourne une expression de type "structure carte"
        public static carte tirage()
        {
            carte cartes; // permet d'initialiser la possibilité de pouvoir creer une carte 

            Random rand = new Random(); // initialise la methode random pour pouvoir la réutiliser plus tard
            int valeur = rand.Next(0, 13); // choisi un nombre aléatoire entre 0 et 12, pour pouvoir en selectionner la valeur dans le tableau valeurs
            int famille = rand.Next(0, 4);
            cartes.valeur = valeurs[valeur]; // permet de lier les valeurs aux variables prédéfinies pour creer les cartes correctement 
            cartes.famille = familles[famille];
            return cartes; // retourne les valeurs enregistrées
        }

        // Indique si une carte est déjà présente dans le jeu
        // Paramètres : une carte, le jeu 5 cartes, le numéro de la carte dans le jeu
        // Retourne un entier (booléen)
        public static bool carteUnique(carte uneCarte, carte[] unJeu, int numero)
        {
            for (int g = 0; g < 5; g++)
            {
                if (g == numero) { continue; } // ne compare pas une carte présente dans le jeu avec elle meme ({ continue; } sert a sortir d'une boucle, comme break; mais stoppe pas le programme) 
                
                if (uneCarte.valeur == unJeu[g].valeur && uneCarte.famille == unJeu[g].famille) // vérifie la derniere carte avec celles présente dans le jeu
                    { return false; }
            }
            return true;// si il ne se passe rien on return true, la carte n'existe pas deja
        }

        // Calcule et retourne la COMBINAISON (paire, double-paire... , quinte-flush)
        // pour un jeu complet de 5 cartes.
        // La valeur retournée est un élement de l'énumération 'combinaison' (=constante)
        public static combinaison cherche_combinaison(ref carte[] unJeu)
        {

            // initialisation de ttes les variables necessaires
            int x;
            int i;
            int j;
            int similairecouleur = 0;
            int compteur = 0;
            int[] similaire = { 0, 0, 0, 0, 0, };
            bool brelan = false;
            bool paire = false;
            bool quinte = false; 

            for (i = 0; i < 5; i++) // on fait l'ensemble du tableau "similaire" avec i
            {
                for (j = 0; j < 5; j++) // on fait l'ensemble du tableau "similaire" avec j pour pouvoir les comparer
                {
                    //verif paire 
                    if (unJeu[i].valeur == unJeu[j].valeur) // si les valeurs sont égales alors on incrémente le tableau a l'indice i de 1
                    {
                        similaire[i] += 1;
                    }
                    if (unJeu[i].famille == unJeu[j].famille) // si les familles sont égales, on augmente un compteur de 1
                    {
                        similairecouleur += 1;
                    }
                }
            }

            combinaison comb = combinaison.RIEN; // initialisation de la variable comb

            for (i = 0; i < similaire.Length; i++)
            {
                if (similaire[i] == 2) // si dans le tableau il y a une paire, que deux emplacement du tableau soient égal a 2, alors on définie que la variable comb = paire
                {
                    compteur += 1;
                    paire = true;
                    comb = combinaison.PAIRE;
                }
                if (compteur / 2 == 2) // si le compteur de pair = 3 ou 4 alors comb = dp, 3 si la derniere carte du jeu fait parti d'une paire et 4 si la derniere carte n'est pas une paire
                {
                    comb = combinaison.DOUBLE_PAIRE;
                }
                if (similaire[i] == 3) // si dans le tableau il y a un emplacement ou la valeur s'est répété 3 fois, alors comb = brelan
                {
                    brelan = true;
                    comb = combinaison.BRELAN;
                }
                if (similaire[i] == 4) // si c'est 4 fois alors c'est carré
                {
                    comb = combinaison.CARRE;
                }
                if (similairecouleur == 25) // si le compteur de couleur est égal a 25, car le tableau est parcourus 25 fois (5*5), alors il y a une couleur
                {
                    comb = combinaison.COULEUR;
                }
                if (paire && brelan) // si le compteur de full = 4, il y a un full, car le compteur ne s'actualise qu'a un nouveau i 
                {
                    comb = combinaison.FULL;
                }
            }

            char[,] quintes =
            {
                { 'X','V','D','R','A'},
                { '9','X','V','D','R'},
                { '8','9','X','V','D'},
                { '7','8','9','X','V'}
            };
            int g = similaire.Sum();
            int comp = 0;
            if (g == 5)
            {
                
                for (i = 0; i < 4; i++) // fait les colonnes
                {
                    for (j = 0; j < 5; j++) // parcours le jeu
                    {
                        for (int k = 0; k < 5; k++) // fait les lignes
                        {
                            if (unJeu[j].valeur == quintes[i, k]) // unjeu[j] correspond du liste le quintes[i,k] correspond premiere liste dans le liste le k correspond le indice dans le liste
                            {
                                comp += 1;
                                if (comp == 5)
                                {
                                    quinte = true;
                                }
                                break;
                                
                            }
                        }
                    }
                    comp = 0;
                }
            }
            if (quinte) // si les valeurs sont toutes égales alors il y a un quinte
            {
                comb = combinaison.QUINTE;
            }

            if (quinte && similairecouleur == 25) // si il y a en plus une couleur, alors c'est une quinte flush
            {
                comb = combinaison.QUINTE_FLUSH;
            }
            return comb; // on retourne la valeur de comb pour pouvoir la réutiliser pour l'affichage
        }
        
            


        

        // Echange des cartes
        // Paramètres : le tableau de 5 cartes et le tableau des numéros des cartes à échanger
        private static void echangeCarte(ref carte[] unJeu, ref int[] e)
        {
            for (int i = 0; i < e.Length; i++) // on parccour le tableau qui contiens les cartes
            {
                int a = e[i];
                do
                {
                    unJeu[a] = tirage(); // ajoute une nouvelle carte dans le unJeu[] a la valeur "a" du jeu
                }
                while (!carteUnique(unJeu[e[i]], unJeu, a)); // picohe une nouvelle carte, puis vérifie si la nouvelle n'est pas deja égale a une carte de unJeu[]
            }
        }

        // Tirage d'un jeu de 5 cartes
        // Paramètre : le tableau de 5 cartes à remplir
        private static void tirageDuJeu(ref carte[] unJeu)
        {
            for (int i = 0; i <5;i++)
            {
                do
                {
                    unJeu[i] = tirage();
                }
                while (!carteUnique(unJeu[i], unJeu, i)); // si if (continue) est trigger alors picohe une carte, sinon si la carte est un doublon, une seconde est pioché
                
            }
        }
        // Affiche à l'écran une carte {valeur;famille} en fournisant la colonne de départ
        private static void affichageCarte(ref carte uneCarte)
        {
            //----------------------------
            // TIRAGE D'UN JEU DE 5 CARTES
            //----------------------------
            int left = 0;
            int c = 1;
            // Tirage aléatoire de 5 cartes
            for (int i = 0; i < 5; i++)
            {
                // Tirage de la carte n°i (le jeu doit être sans doublons !)

                


                // Affichage de la carte
                if (MonJeu[i].famille == '\u2665' || MonJeu[i].famille == '\u2666')
                    SetConsoleTextAttribute(hConsole, 252);
                else
                    SetConsoleTextAttribute(hConsole, 240);
                Console.SetCursorPosition(left, 5);
                Console.Write("{0}{1}{2}{3}{4}{5}{6}{7}{8}{9}{10}\n", '*', '-', '-', '-', '-', '-', '-', '-', '-', '-', '*');
                Console.SetCursorPosition(left, 6);
                Console.Write("{0}{1}{2}{3}{4}{5}{6}{7}{8}{9}{10}\n", '|', (char)MonJeu[i].famille, ' ', (char)MonJeu[i].famille, ' ', (char)MonJeu[i].famille, ' ', (char)MonJeu[i].famille, ' ', (char)MonJeu[i].famille, '|');
                Console.SetCursorPosition(left, 7);
                Console.Write("{0}{1}{2}{3}{4}{5}{6}{7}{8}{9}{10}\n", '|', ' ', ' ', ' ', ' ', ' ', ' ', ' ', ' ', ' ', '|');
                Console.SetCursorPosition(left, 8);
                Console.Write("{0}{1}{2}{3}{4}{5}{6}{7}{8}{9}{10}\n", '|', (char)MonJeu[i].famille, ' ', ' ', ' ', ' ', ' ', ' ', ' ', (char)MonJeu[i].famille, '|');
                Console.SetCursorPosition(left, 9);
                Console.Write("{0}{1}{2}{3}{4}{5}{6}{7}{8}{9}{10}\n", '|', ' ', ' ', ' ', (char)MonJeu[i].valeur, (char)MonJeu[i].valeur, (char)MonJeu[i].valeur, ' ', ' ', ' ', '|');
                Console.SetCursorPosition(left, 10);
                Console.Write("{0}{1}{2}{3}{4}{5}{6}{7}{8}{9}{10}\n", '|', (char)MonJeu[i].famille, ' ', ' ', (char)MonJeu[i].valeur, (char)MonJeu[i].valeur, (char)MonJeu[i].valeur, ' ', ' ', (char)MonJeu[i].famille, '|');
                Console.SetCursorPosition(left, 11);
                Console.Write("{0}{1}{2}{3}{4}{5}{6}{7}{8}{9}{10}\n", '|', ' ', ' ', ' ', (char)MonJeu[i].valeur, (char)MonJeu[i].valeur, (char)MonJeu[i].valeur, ' ', ' ', ' ', '|');
                Console.SetCursorPosition(left, 12);
                Console.Write("{0}{1}{2}{3}{4}{5}{6}{7}{8}{9}{10}\n", '|', (char)MonJeu[i].famille, ' ', ' ', ' ', ' ', ' ', ' ', ' ', (char)MonJeu[i].famille, '|');
                Console.SetCursorPosition(left, 13);
                Console.Write("{0}{1}{2}{3}{4}{5}{6}{7}{8}{9}{10}\n", '|', ' ', ' ', ' ', ' ', ' ', ' ', ' ', ' ', ' ', '|');
                Console.SetCursorPosition(left, 14);
                Console.Write("{0}{1}{2}{3}{4}{5}{6}{7}{8}{9}{10}\n", '|', (char)MonJeu[i].famille, ' ', (char)MonJeu[i].famille, ' ', (char)MonJeu[i].famille, ' ', (char)MonJeu[i].famille, ' ', (char)MonJeu[i].famille, '|');
                Console.SetCursorPosition(left, 15);
                Console.Write("{0}{1}{2}{3}{4}{5}{6}{7}{8}{9}{10}\n", '*', '-', '-', '-', '-', '-', '-', '-', '-', '-', '*');
                Console.SetCursorPosition(left, 16);
                SetConsoleTextAttribute(hConsole, 10);
                Console.Write("{0}{1}{2}{3}{4}{5}{6}{7}{8}{9}{10}\n", ' ', ' ', ' ', ' ', ' ', c, ' ', ' ', ' ', ' ', ' ');
                left = left + 15;
                c++;
            }

        }

        public static string Chiffrement(string text)  // fonction de chiffrement cesar pour le fichier score
        {
            string chiff = "";
            
            for (int i = 0; i < text.Length; i++)
            {
                chiff += (char)(text[i] + 3); 
            }
            
            return chiff;
        }

        public static string Dechiffrement(string text) // fonction de dechiffrement cesar pour le fichier score
        {
            string chiff = "";

            for (int i = 0; i < text.Length; i++)
            {
                chiff += (char)(text[i] - 3);
            }

            return chiff;
        }
            //--------------------
            // Fonction PRINCIPALE
            //--------------------
            static void Main(string[] args)
        {
            //---------------
            // BOUCLE DU JEU
            //---------------
            string reponse;

            Console.OutputEncoding = Encoding.GetEncoding(65001);

            SetConsoleTextAttribute(hConsole, 012);
            while (true)
            {
                // Positionnement et affichage
                Console.Clear();
                Console.WriteLine("{0}{1}{2}{3}{4}{5}{6}{7}{8}{9}{10}\n", '*', '-', '-', '-', '-', '-', '-', '-', '-', '-', '*');
                Console.WriteLine("{0}{1}{2}{3}{4}{5}{6}{7}{8}{9}{10}\n", '|', ' ', ' ', 'P', 'O', 'K', 'E', 'R', ' ', ' ', '|');
                Console.WriteLine("{0}{1}{2}{3}{4}{5}{6}{7}{8}{9}{10}\n", '|', ' ', ' ', ' ', ' ', ' ', ' ', ' ', ' ', ' ', '|');
                Console.WriteLine("{0}{1}{2}{3}{4}{5}{6}{7}{8}{9}{10}\n", '|', ' ', '1', ' ', 'J', 'o', 'u', 'e', 'r', ' ', '|');
                Console.WriteLine("{0}{1}{2}{3}{4}{5}{6}{7}{8}{9}{10}\n", '|', ' ', '2', ' ', 'S', 'c', 'o', 'r', 'e', ' ', '|');
                Console.WriteLine("{0}{1}{2}{3}{4}{5}{6}{7}{8}{9}{10}\n", '|', ' ', '3', ' ', 'F', 'i', 'n', ' ', ' ', ' ', '|');
                Console.WriteLine("{0}{1}{2}{3}{4}{5}{6}{7}{8}{9}{10}\n", '*', '-', '-', '-', '-', '-', '-', '-', '-', '-', '*');
                Console.WriteLine();
                // Lecture du choix


                do
                {
                    SetConsoleTextAttribute(hConsole, 014);
                    Console.Write("Votre choix : ");
                    reponse = Console.ReadLine();
                }
                while (reponse != "1" && reponse != "2" && reponse != "3");
                Console.Clear();
                SetConsoleTextAttribute(hConsole, 015);
                // Jouer au Poker
                if (reponse == "1")
                {
                    int i = 0;
                    tirageDuJeu(ref MonJeu);
                    affichageCarte(ref MonJeu[i]);

                    // Nombre de carte à échanger
                    try
                    {
                        int compteur = 0;
                        SetConsoleTextAttribute(hConsole, 012);
                        Console.Write("Nombre de cartes a echanger <0-5> ? : ");
                        compteur = int.Parse(Console.ReadLine());
                        int[] e = new int[compteur];
                        for (int j = 0; j < e.Length; j++)
                        {
                            Console.Write("Carte <1-5> : ");

                            e[j] = int.Parse(Console.ReadLine());
                            e[j] -= 1;
                        }

                        echangeCarte(ref MonJeu, ref e);

                    }
                    catch { }
                    //---------------------------------------
                    // CALCUL ET AFFICHAGE DU RESULTAT DU JEU
                    //---------------------------------------
                    Console.Clear();
                    affichageCarte(ref MonJeu[i]);
                    SetConsoleTextAttribute(hConsole, 012);
                    Console.Write("RESULTAT - Vous avez : ");
                    try
                    {
                        // Test de la combinaison
                        switch (cherche_combinaison(ref MonJeu))
                        {
                            case combinaison.RIEN:
                                Console.WriteLine("rien du tout... desole!"); break;
                            case combinaison.PAIRE:
                                Console.WriteLine("une simple paire..."); break;
                            case combinaison.DOUBLE_PAIRE:
                                Console.WriteLine("une double paire; on peut esperer..."); break;
                            case combinaison.BRELAN:
                                Console.WriteLine("un brelan; pas mal..."); break;
                            case combinaison.QUINTE:
                                Console.WriteLine("une quinte; bien!"); break;
                            case combinaison.FULL:
                                Console.WriteLine("un full; ouahh!"); break;
                            case combinaison.COULEUR:
                                Console.WriteLine("une couleur; bravo!"); break;
                            case combinaison.CARRE:
                                Console.WriteLine("un carre; champion!"); break;
                            case combinaison.QUINTE_FLUSH:
                                Console.WriteLine("une quinte-flush; royal!"); break;
                        }
                        ;                              
                    }
                    catch { }
                    Console.ReadKey();
                    char enregister = ' ';
                    string nom = "";
                    //BinaryWriter f;
                    SetConsoleTextAttribute(hConsole, 014);
                    Console.Write("Enregistrer le Jeu ? (O/N) : ");
                    try
                    {
                        enregister = char.Parse(Console.ReadLine());
                        enregister = Char.ToUpper(enregister);
                    }
                    catch (Exception e) { Console.WriteLine(e.Message); }


                    if (enregister == 'O')
                    {
                        //const string fileName = "scores.txt";
                        Console.WriteLine("Vous pouvez saisir votre nom (ou pseudo) : ");
                        nom = Console.ReadLine();
                        string[] carte = new string[5];
                        for (int j = 0; j < 5; j++)
                        {
                            if (MonJeu[j].famille == '\u2665')
                                carte[j] = "3," + MonJeu[j].valeur;
                            if (MonJeu[j].famille == '\u2666')
                                carte[j] = "4," + MonJeu[j].valeur;
                            if (MonJeu[j].famille == '\u2663')
                                carte[j] = "5," + MonJeu[j].valeur;
                            if (MonJeu[j].famille == '\u2660')
                                carte[j] = "6," + MonJeu[j].valeur;

                        }

                        using (StreamWriter f = new StreamWriter("scores.txt", true))
                        {
                            f.WriteLine(Chiffrement(nom + " _ " + cherche_combinaison(ref MonJeu).ToString()));
                            f.WriteLine(Chiffrement(string.Join(';', carte)));
                        }
                        Console.WriteLine("Score enregistre!");
                        Console.ReadKey();
                    }

                }
                if (reponse == "2")
                {
                   
                    if (File.Exists("scores.txt"))
                    {
                        SetConsoleTextAttribute(hConsole, 014);
                        Console.WriteLine("========SCORES======\n");

                        string[] lines = File.ReadAllLines("scores.txt");
                        foreach (string line in lines)
                        {
                            string dechiffrer = Dechiffrement(line);
                            if (dechiffrer.Contains(","))
                            {

                                string[] parts = dechiffrer.Split(';');
                                for (int i = 0; i < 5; i++)
                                {
                                    string[] cardData = parts[i].Split(',');

                                    MonJeu[i].valeur = char.Parse(cardData[1]);

                                    if (cardData[0] == "3")
                                        MonJeu[i].famille = '\u2665';
                                    if (cardData[0] == "4")
                                        MonJeu[i].famille = '\u2666';
                                    if (cardData[0] == "5")
                                        MonJeu[i].famille = '\u2663';
                                    if (cardData[0] == "6")
                                        MonJeu[i].famille = '\u2660';


                                    Console.WriteLine();
                                    Console.WriteLine();
                                    Console.WriteLine();
                                    Console.WriteLine();
                                    Console.WriteLine();
                                    

                                }
                                affichageCarte(ref MonJeu[0]);
                               
                            }
                            else
                            {
                                Console.WriteLine(dechiffrer);
                            }

                        }
                        Console.WriteLine("\n APPuyez sur une touche ");
                        Console.ReadKey();
                        Console.SetCursorPosition(0, 0);
                        Console.Clear();
                        
                    }
                    else
                    {
                        Console.WriteLine("Ps de score enregistre : ");
                        Console.ReadKey();
                        
                    }

                }

                if (reponse == "3")
                    break;

            }

            Console.Clear();
            Console.ReadKey();
        }
    }
}

