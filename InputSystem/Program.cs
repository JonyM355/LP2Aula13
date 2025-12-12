using System;
using System.Threading;
using System.Collections.Concurrent;

namespace InputSystem
{
    public class Program
    {
        // Coleção thread-safe, usa internamente uma Queue (primeira tecla a
        // entrar é a primeira a sair)
        //--> Declarar coleção thread-safe aqui
            //static só para facilitar o ex, n convém
        private static BlockingCollection<ConsoleKeyInfo> pipe;

        private static void Main()
        {
            Thread producer = new Thread(ReadKeys);
            Thread consumer = new Thread(ShowKeyOnScreen);

            //--> Inicializar coleção thread-safe aqui
            pipe = new BlockingCollection<ConsoleKeyInfo>();

            Console.WriteLine("Podes começar a carregar nas teclas");

            //--> Código para começar execução das threads aqui
            producer.Start();
            consumer.Start();

            //--> Código para esperar que as threads terminem aqui
            consumer.Join();
            producer.Join();

            Console.WriteLine("Obrigado!");
        }

        // Método produtor:
        // Lé as teclas do teclado e coloca-as na fila
        private static void ReadKeys()
        {
            //--> Completa este código
            ConsoleKeyInfo cki;

            do
            {
                cki = Console.ReadKey(true);
                pipe.Add(cki);
            } while (cki.Key != ConsoleKey.Escape);
        }

        // Método consumidor:
        // Obtém/retira as teclas da fila, e apresenta informação no ecrã
        private static void ShowKeyOnScreen()
        {
            //--> Completa este código
            ConsoleKeyInfo cki;

            do
            {
                cki = pipe.Take();
                
                string message = cki.Key switch
                {
                    ConsoleKey.W or ConsoleKey.UpArrow => "Cima",
                    ConsoleKey.S or ConsoleKey.DownArrow => "Baixo",
                    ConsoleKey.A or ConsoleKey.LeftArrow => "Esquerda",
                    ConsoleKey.D or ConsoleKey.RightArrow => "Direita",
                    _ => null
                };

                if (message != null)
                {
                    Console.WriteLine(message);
                }
                
            } while (cki.Key != ConsoleKey.Escape);
        }
    }
}