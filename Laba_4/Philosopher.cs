using System;
using System.Threading;

namespace Laba_4
{
    class Philosopher
    {
        private readonly Table table;
        private readonly int leftFork, rightFork;
        private readonly int id;
        private readonly Thread thread;

        public Philosopher(int id, Table table)
        {
            this.id = id;
            this.table = table;

            // спосіб через зміну порядку виделок
            /*
            if (id == 4) 
            {
                this.rightFork = (id + 1) % 5;
                this.leftFork = id;
            } 
            else 
            {
                this.rightFork = id;
                this.leftFork = (id + 1) % 5;
            }
            */

            this.rightFork = id;
            this.leftFork = (id + 1) % 5;

            thread = new Thread(Run);
            thread.Start();
        }

        public void Run()
        {
            for (int i = 0; i < 5; i++)
            {
                Console.WriteLine($"Philosopher {id} is thinking {i + 1} times");

                table.AskWaiter();

                table.GetFork(rightFork);
                table.GetFork(leftFork);

                Console.WriteLine($"Philosopher {id} is eating {i + 1} times");

                table.PutFork(leftFork);
                table.PutFork(rightFork);

                table.ReleaseWaiter();
            }
        }
    }
}
