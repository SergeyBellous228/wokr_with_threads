using System.Runtime.InteropServices;

namespace hw_threads
{
    internal class Program
    {
        static bool stopT1 = false;
        static bool stopFib = false;

        static bool pauseT1 = false;
        static bool pauseFib = false;

        static bool restart = false;
        static void Main(string[] args)
        {
            do
            {
                restart = false;
                stopT1 = false;
                stopFib = false;
                pauseT1 = false;
                pauseFib = false;
                string min = Console.ReadLine();
                string max = Console.ReadLine();

                var t = new Thread(() =>
                {



                    if (min == "")
                    {
                        min = "2";

                    }
                    int miin = int.Parse(min);


                    if (max != "")
                    {
                        int maax = int.Parse(max);

                        for (int i = miin; i <= maax; i++)
                        {
                            if (stopT1) return;
                            if (pauseT1)
                            {
                                Thread.Sleep(100);
                                continue;
                            }
                            Console.WriteLine(i);
                            Thread.Sleep(70);
                        }

                    }
                    else
                    {
                        while (true)
                        {
                            if (stopT1) return;
                            if (pauseT1)
                            {
                                Thread.Sleep(100);
                                continue;
                            }
                            Console.WriteLine(miin);
                            miin++;
                            Thread.Sleep(70);
                        }

                    }



                });
                var fibt = new Thread(() =>
                {
                    long a = 0;
                    long b = 1;

                    while (!stopFib)
                    {
                        if (pauseFib)
                        {
                            Thread.Sleep(100);
                            continue;
                        }
                        Console.WriteLine($"Fib: {a}");
                        long temp = a + b;
                        a = b;
                        b = temp;

                        Thread.Sleep(120);
                    }
                });

                t.Start();

                fibt.Start();

                while (true)
                {
                    var key = Console.ReadKey(true).Key;

                    if (key == ConsoleKey.D1) stopT1 = true;
                    if (key == ConsoleKey.D2) stopFib = true;

                    if (key == ConsoleKey.D3) pauseT1 = true;
                    if (key == ConsoleKey.D4) pauseT1 = false;

                    if (key == ConsoleKey.D5) pauseFib = true;
                    if (key == ConsoleKey.D6) pauseFib = false;

                    if (key == ConsoleKey.D7)
                    {
                        stopT1 = true;
                        stopFib = true;
                        restart = true;
                        Console.WriteLine("restart: ");

                        break;
                    }

                    else if (key == ConsoleKey.D0)
                    {
                        stopT1 = true;
                        stopFib = true;
                        break;
                    }
                }
                t.Join();
                fibt.Join();

            } while (restart);
        }
    }
    
}
