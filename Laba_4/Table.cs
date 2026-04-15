using System;
using System.Threading;

class Table
{
    private readonly Semaphore[] forks = new Semaphore[5];

    private readonly Semaphore waiter = new Semaphore(2, 2);

    public Table()
    {
        for (int i = 0; i < forks.Length; i++)
        {
            // кожна виделка -> семафор з 1 токеном
            forks[i] = new Semaphore(1, 1);
        }
    }

    public void AskWaiter()
    {
        waiter.WaitOne();
    }

    public void ReleaseWaiter()
    {
        waiter.Release();
    }

    public void GetFork(int id)
    {
        forks[id].WaitOne();
    }

    public void PutFork(int id)
    {
        forks[id].Release();
    }
}