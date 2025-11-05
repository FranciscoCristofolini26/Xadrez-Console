using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using tabuleiro;
using xadrez;

namespace xadrez_console
{
    class Program
    {
        static void Main(string[] args)
        {

            try
            {
                Tabuleiro tab = new Tabuleiro(8, 8);

                tab.ColocarPeca(new Rei(tab, Cor.Preta), new Posicao(1, 0));
                tab.ColocarPeca(new Torre(tab, Cor.Preta), new Posicao(6, 7));
                tab.ColocarPeca(new Rainha(tab , Cor.Branca), new Posicao(7, 7));
                

                Tela.ImprimirTabuleiro(tab);
            } catch (TabuleiroException e)
            {
                Console.WriteLine(e.Message);
            }
            

            Console.ReadLine();
        }
    }
}