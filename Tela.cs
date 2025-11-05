using System;
using tabuleiro;

namespace xadrez_console
{
    class Tela
    {
        public static void ImprimirTabuleiro(Tabuleiro Tab)
        {
            for (int i = 0; i < Tab.Linha; i++)
            {
                Console.Write(8 - i + " ");
                for (int j = 0; j < Tab.Coluna; j++)
                {
                    if (Tab.Peca(i, j) == null)
                    {
                        Console.Write(": ");
                    }
                    else
                    {
                        ImprimirPeca(Tab.Peca(i, j));
                    }

                }
                Console.WriteLine();
            }
            Console.WriteLine("  a b c d e f g h");
        }

        public static void ImprimirPeca(Peca peca)
        {
            if (peca.Cor == Cor.Branca)
            {
                ConsoleColor aux = Console.ForegroundColor;
                Console.ForegroundColor = ConsoleColor.Blue;
                Console.Write(peca + " ");
                Console.ForegroundColor = aux;
            }
            else
            {
                ConsoleColor aux = Console.ForegroundColor;
                Console.ForegroundColor = ConsoleColor.Red;
                Console.Write(peca + " ");
                Console.ForegroundColor = aux;
            }
        }
    }
}