using System;
using System.Collections.Generic;
using System.Threading;

class Program
{
    static Queue<string> piatti = new Queue<string>();
    static object lockCoda = new object();
    static bool fine = false;

    static void Main()
    {
        Thread[] cuochi = new Thread[10];
        Thread[] camerieri = new Thread[2];
        for (int i = 0; i < 10; i++)
        {
            cuochi[i] = new Thread(Cuoco);
            cuochi[i].Start();
        }
        for (int i = 0; i < 2; i++)
        {
            camerieri[i] = new Thread(Cameriere);
            camerieri[i].Start();
        }
        for (int i = 0; i < 10; i++)
        {
            cuochi[i].Join();
        }
        lock (lockCoda)
        {
            fine = true;
            Monitor.PulseAll(lockCoda);
        }
        for (int i = 0; i < 2; i++)
        {
            camerieri[i].Join();
        }
    }

    static void Cuoco()
    {
        for (int i = 0; i < 20; i++)
        {
            Thread.Sleep(1000);
            lock (lockCoda)
            {
                piatti.Enqueue("Piatto");
                Console.WriteLine("Cuoco prepara un piatto");
                Monitor.Pulse(lockCoda);
            }
        }
    }

    static void Cameriere()
    {
        while (true)
        {
            lock (lockCoda)
            {
                while (piatti.Count == 0)
                {
                    if (fine)
                        return;
                    Monitor.Wait(lockCoda);
                }
                piatti.Dequeue();
                Console.WriteLine("Cameriere serve un piatto");
            }
            Thread.Sleep(300);
        }
    }
}