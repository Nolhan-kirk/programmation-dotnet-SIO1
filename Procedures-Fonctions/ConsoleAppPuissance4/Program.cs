namespace Projet_Puissance_4

{

    internal class Program
    {

        static void Main(string[] args)

        {

            int[,] gameTab = new int[6, 7];

            NewGame(gameTab);

        }


        static void DisplayGame(int[,] tab)

        {

            for (int i = 0; i < tab.GetLength(0); i++)

            {

                DisplaySeparator(tab.GetLength(1));

                for (int j = 0; j < tab.GetLength(1); j++)

                {

                    Console.Write("| " + PlayerToChar(tab[i, j]) + " ");

                }

                Console.WriteLine("|");

            }

            DisplaySeparator(tab.GetLength(1));

            for (int j = 0; j < tab.GetLength(1); j++)

            {

                Console.Write("| " + (j + 1) + " ");

            }

            Console.WriteLine("|");

        }


        static void DisplaySeparator(int columnCount)

        {

            for (int j = 0; j < columnCount; j++)

            {

                Console.Write("+---");

            }

            Console.WriteLine("+");

        }


        static void NewGame(int[,] tab)

        {

            for (int i = 0; i < tab.GetLength(0); i++)

            {

                for (int j = 0; j < tab.GetLength(1); j++)

                {

                    tab[i, j] = 0;

                }

            }

            int currentPlayer = 1;

            while (true)
            {
                Console.Clear();
                DisplayGame(tab);
                Console.WriteLine($"Joueur {currentPlayer} ({PlayerToChar(currentPlayer)}), choisis une colonne (1-{tab.GetLength(1)}) :");

                if (!int.TryParse(Console.ReadLine(), out int column))
                {
                    Console.WriteLine("Saisie invalide. Appuie sur une touche pour recommencer.");
                    Console.ReadKey();
                    continue;
                }

                column--;

                if (column < 0 || column >= tab.GetLength(1))
                {
                    Console.WriteLine("Cette colonne n'existe pas. Appuie sur une touche pour recommencer.");
                    Console.ReadKey();
                    continue;
                }

                if (IsColumnFull(tab, column))
                {
                    Console.WriteLine("Cette colonne est pleine. Appuie sur une touche pour recommencer.");
                    Console.ReadKey();
                    continue;
                }

                PlayColumn(tab, column, currentPlayer);

                if (IsWinner(tab, currentPlayer))
                {
                    Console.Clear();
                    DisplayGame(tab);
                    Console.WriteLine($"Le joueur {currentPlayer} ({PlayerToChar(currentPlayer)}) a gagné !");
                    break;
                }

                if (IsBoardFull(tab))
                {
                    Console.Clear();
                    DisplayGame(tab);
                    Console.WriteLine("Match nul : le plateau est plein.");
                    break;
                }

                currentPlayer = NextPlayer(currentPlayer);
            }

        }

        static char PlayerToChar(int player)

        {

            if (player == 1)

            {

                return 'X';

            }

            else if (player == 2)

            {

                return 'O';

            }

            else
            {

                return ' ';

            }

        }

        static int NextPlayer(int player)

        {

            if (player == 1)

            {

                return 2;

            }

            else
            {

                return 1;

            }

        }
        static bool IsColumnFull(int[,] tab, int column)
        {
            return tab[0, column] != 0;
        }
        static void PlayColumn(int[,] tab, int column, int player)
        {
            for (int i = tab.GetLength(0) - 1; i >= 0; i--)
            {
                if (tab[i, column] == 0)
                {
                    tab[i, column] = player;
                    return;
                }
            }
        }
        static bool VerticalAlignment(int[,] tab, int player)
        {
            for (int j = 0; j < tab.GetLength(1); j++)
            {
                int count = 0;
                for (int i = 0; i < tab.GetLength(0); i++)
                {
                    if (tab[i, j] == player)
                    {
                        count++;
                        if (count == 4)
                        {
                            return true;
                        }
                    }
                    else
                    {
                        count = 0;
                    }
                }
            }
            return false;
        }
        static bool HorizontalAlignment(int[,] tab, int player)
        {
            for (int i = 0; i < tab.GetLength(0); i++)
            {
                int count = 0;
                for (int j = 0; j < tab.GetLength(1); j++)
                {
                    if (tab[i, j] == player)
                    {
                        count++;
                        if (count == 4)
                        {
                            return true;
                        }
                    }
                    else
                    {
                        count = 0;
                    }
                }
            }
            return false;
        }
        static bool DiagonalDroiteAlign(int[,] tab, int player)
        {
            for (int i = 0; i < tab.GetLength(0) - 3; i++)
            {
                for (int j = 0; j < tab.GetLength(1) - 3; j++)
                {
                    if (tab[i, j] == player && tab[i + 1, j + 1] == player && tab[i + 2, j + 2] == player && tab[i + 3, j + 3] == player)
                    {
                        return true;
                    }
                }
            }
            return false;
        }

        static bool DiagonalGaucheAlign(int[,] tab, int player)
        {
            for (int i = 0; i < tab.GetLength(0) - 3; i++)
            {
                for (int j = 3; j < tab.GetLength(1); j++)
                {
                    if (tab[i, j] == player && tab[i + 1, j - 1] == player && tab[i + 2, j - 2] == player && tab[i + 3, j - 3] == player)
                    {
                        return true;
                    }
                }
            }
            return false;
        }

        static bool IsWinner(int[,] tab, int player)
        {
            return VerticalAlignment(tab, player)
                || HorizontalAlignment(tab, player)
                || DiagonalDroiteAlign(tab, player)
                || DiagonalGaucheAlign(tab, player);
        }

        static bool IsBoardFull(int[,] tab)
        {
            for (int j = 0; j < tab.GetLength(1); j++)
            {
                if (!IsColumnFull(tab, j))
                {
                    return false;
                }
            }
            return true;
        }

    }

}