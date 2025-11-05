using System;
using tabuleiro;

namespace xadrez_console
{
    class Tela
    {
        public static void ImprimirTabuleiro(Tabuleiro Tab)
        {
            for (int i = 0; i<Tab.Linha; i++)
            {
                for (int j = 0; j < Tab.Coluna; j++)
                {
                    if (Tab.Peca(i, j) == null)
                    {
                        Console.Write(":" + " ");
                    }
                    else
                    {
                        Console.Write(Tab.Peca(i, j) + " ");
                    }

                }
                Console.WriteLine();
            }
        }
    }
}