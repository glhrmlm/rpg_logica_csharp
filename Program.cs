using System;

namespace MeuRPG
{
    class Program
    {
        static void Main(string[] args)
        {
            string personagem = "";
            int classeEscolhida = 0;

            Console.WriteLine("RPG DE CÓDIGO");
            Console.WriteLine("aperte qualquer tecla para continuar...");

            Console.WriteLine("Quem ousa acordar o livro mistico que conta a historia do... 'Pera, quem é mesmo o personagem dessa historia?'");
            Console.WriteLine("Ah, não tinha te visto ai... mas seu rosto é familiar, acredito que seja o personagem que eu guiarei até o final da campanha lendaria! :) ");
            Console.WriteLine("Poderia ajudar esse velho livro e me dizer quem é você mesmo? estou bastente empoeirado... já que ninguem me abre a decadas e algumas palavras da missão como a quem ela foi dada acabaram se apagando...");
            Console.WriteLine("Digite o número referente a sua classe: ");
            Console.WriteLine("(1) Barbaro (ESPADA) | 6  - DANO | 45 - VIDA | 3 - VELOCIDADE ATK");
            Console.WriteLine("(2) Arqueiro  (ARCO) | 10 - DANO | 30 - VIDA | 2 - VELOCIDADE ATK");
            Console.WriteLine("(3) Mago   (FEITIÇO) | 8  - DANO | 40 - VIDA | 1 - VELOCIDADE ATK");

            classeEscolhida = int.Parse(Console.ReadLine());

            if (classeEscolhida == 1)
            {
                personagem = "Barbaro";
                Console.WriteLine("Boa escolha, só tenha cuidado, sua velocidade de atk e saude são otimas, mas de tanto treinar sua espada acabou lascando então seu dano é considerado baixo");
            }
            else if (classeEscolhida == 2)
            {
                personagem = "Arqueiro";
                Console.WriteLine("Boa escolha, só tenha cuidado, seu ataque tem um otimo dano, mas sua saúde pode ser um problema");
            }
            else if (classeEscolhida == 3)
            {
                personagem = "Mago";
                Console.WriteLine("Boa escolha, só tenha cuidado, seu ataque tem um bom dano, mas sua velocidade de atk te atrapalhara");
            }
            else
            {
                personagem = "Elfo";
                Console.WriteLine("Pelo visto não sabe falar 'tô lascado...'");
                Console.WriteLine("É... pela sua aparencia deve ser um ELFO, sem treinamento não deve ter nada de muito especial, mas se tomar boas decisões tenho certeza que pelo menos consegue sair vivo da vila...");
                Console.WriteLine("Mas fique tranquilo, me chamo SR. SHARPSON e vou te ajudar a vencer o mal que assombra o reino, só não me lembro em que reino estamos...");
                Console.WriteLine("Elfo  (SOCO) | 5 - DANO | 35 - VIDA | 1.5 - VELOCIDADE ATK");
            }

            Console.WriteLine("Então você é o lendario" + personagem );
            Console.WriteLine("Pegue somente o necessario, nossa lendaria jornada já vai começar");
        }
    }
}