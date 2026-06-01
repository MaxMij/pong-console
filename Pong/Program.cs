using System;
using System.Threading;

class Spielfeld
{
    static int breite = 70;
    static int höhe = 25;
    static int ballX = breite / 2;
    static int ballY = höhe / 2;
    static int paddleY = 10;
    static int paddleHeight = 5;
    static int richtungX = 1;
    static int richtungY = 1;
    static bool running = true;
    static int paddleHits = 0;

    static void Main()
    {
        Console.CursorVisible = false;
        spielfeld(breite, höhe, ballX, ballY);
        ShowPaddleHits();

        while (running == true)
        {
            if (Console.KeyAvailable)
            {
                ConsoleKeyInfo key = Console.ReadKey(true);
                if (key.Key == ConsoleKey.UpArrow && paddleY > 1)
                {
                    ClearPaddle();
                    paddleY--;
                }
                else if (key.Key == ConsoleKey.DownArrow && paddleY + paddleHeight < höhe - 1)
                {
                    ClearPaddle();
                    paddleY++;
                }
            }

            EraseBall();

            ballX += richtungX;
            ballY += richtungY;

            
            if (ballX == 3) 
            {
                if (ballY >= paddleY && ballY < paddleY + paddleHeight)
                {
                    richtungX *= -1;
                    paddleHits++;
                    ShowPaddleHits();

                }
            }

            DrawBall();
            drawpaddle();

            // Linke Wand berührt?
            if (ballX == 1)
            {
                running = false;
                break;
            }

            // Rechte Wand berührt?
            if (ballX == breite - 2)
                richtungX *= -1;

            // Obere oder untere Wand berührt?
            if (ballY == 1 || ballY == höhe - 2)
                richtungY *= -1;

            Thread.Sleep(35);
        }

        Console.Clear();
        Console.SetCursorPosition(breite / 2 - 5, höhe / 2);
        Console.WriteLine("Game Over!");
    }

    static void spielfeld(int breite, int höhe, int ballX, int ballY)
    {
        for (int y = 0; y < höhe; y++)
        {
            for (int x = 0; x < breite; x++)
            {
                if (x == 0 || x == breite - 1 || y == 0 || y == höhe - 1)
                {
                    Console.Write("#");
                }
                else if (x == ballX && y == ballY)
                {
                    Console.Write("O");
                }
                else
                {
                    Console.Write(" ");
                }
            }
            Console.WriteLine();
        }
    }

    static void DrawBall()
    {
        Console.SetCursorPosition(ballX, ballY);
        Console.Write("O");
    }

    static void EraseBall()
    {
        Console.SetCursorPosition(ballX, ballY);
        Console.Write(" ");
    }

    static void drawpaddle()
    {
        for (int i = 0; i < paddleHeight; i++)
        {
            Console.SetCursorPosition(2, paddleY + i);
            Console.Write("|");
        }
    }

    static void ClearPaddle()
    {
        for (int i = 0; i < höhe; i++)
        {
            Console.SetCursorPosition(2, i);
            Console.Write(" ");
        }
    }

    static void ShowPaddleHits()
    {
        Console.SetCursorPosition(breite + 2, 2);
        Console.Write($"Paddle Hits: {paddleHits}   "); 
    }
}

