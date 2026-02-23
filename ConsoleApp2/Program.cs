using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;

enum Direction { Up, Down, Left, Right } //enum=sabit seçenekler kümesi
//burada yılanın dört ihtimali var, (yukarı-aşağı-sol-sağ)
class Program
{
    static int width = 50; //yatay genişlik
    static int height = 25; //dikey yükseklik 
    //static olmayan değişkenlere direkt erişemezsin
    static List<(int x, int y)> snake = new(); //yılan bir nokta değil bir sürü koordinat 
    //bu yapı sayesinde gövde akıyor 
    static (int x, int y) food; //yem sadece tek koordinat

    static Direction direction = Direction.Right;//başlangıçta sağa bakıyor
    static bool gameOver = false; //oyun döngüsünü kontrol etmek için

    static int speed = 120; //değer küçük olursa hızlı olur
    static Random random = new(); //rastgele yemler üretir

    static void Main()
    {
        Console.CursorVisible = false;//yanıp sönen imleci kapatır

        try // try-catch=hata ayıklama mekanizması
        {
            Console.SetWindowSize(width, height);
            Console.SetBufferSize(width, height);
        }
        catch { } // bazı sistemlerde hata vermemesi için

        DrawBorder(); //duvarları çizer
        InitGame(); //başlangıç yılanını oluşturur
        DrawFood();
        DrawInitialSnake();

        while (!gameOver)
        {
            HandleInput();
            MoveSnake();
            Thread.Sleep(speed);
        }

        Console.SetCursorPosition(width / 2 - 5, height / 2);
        Console.ForegroundColor = ConsoleColor.Red;
        Console.Write("GAME OVER");
        Console.ResetColor();
        Console.ReadKey();
    }

    static void InitGame()
    {
        snake.Clear();

        int startX = width / 2;
        int startY = height / 2;

        snake.Add((startX, startY));
        snake.Add((startX - 1, startY));
        snake.Add((startX - 2, startY));

        SpawnFood();
    }

    static void HandleInput()
    {
        if (!Console.KeyAvailable) return;

        var key = Console.ReadKey(true).Key;

        if (key == ConsoleKey.UpArrow && direction != Direction.Down)
            direction = Direction.Up;
        else if (key == ConsoleKey.DownArrow && direction != Direction.Up)
            direction = Direction.Down;
        else if (key == ConsoleKey.LeftArrow && direction != Direction.Right)
            direction = Direction.Left;
        else if (key == ConsoleKey.RightArrow && direction != Direction.Left)
            direction = Direction.Right;
    }

    static void MoveSnake()
    {
        var head = snake[0];
        (int x, int y) newHead = head;

        switch (direction)
        {
            case Direction.Up: newHead = (head.x, head.y - 1); break;
            case Direction.Down: newHead = (head.x, head.y + 1); break;
            case Direction.Left: newHead = (head.x - 1, head.y); break;
            case Direction.Right: newHead = (head.x + 1, head.y); break;
        }

        // Duvar çarpışma
        if (newHead.x <= 0 || newHead.x >= width - 1 ||
            newHead.y <= 0 || newHead.y >= height - 1)
        {
            gameOver = true;
            return;
        }

        // Kendine çarpma
        if (snake.Contains(newHead))
        {
            gameOver = true;
            return;
        }

        snake.Insert(0, newHead);

        if (newHead == food)
        {
            SpawnFood();
            DrawFood();
        }
        else
        {
            var tail = snake.Last();

            // Kuyruğu sil
            Console.SetCursorPosition(tail.x, tail.y);
            Console.Write(" ");

            snake.RemoveAt(snake.Count - 1);
        }

        DrawHead(newHead);
    }

    static void DrawInitialSnake()
    {
        foreach (var part in snake)
        {
            Console.SetCursorPosition(part.x, part.y);
            Console.ForegroundColor = ConsoleColor.Green;
            Console.Write("O");
        }
        Console.ResetColor();
    }

    static void DrawHead((int x, int y) head)
    {
        Console.SetCursorPosition(head.x, head.y);
        Console.ForegroundColor = ConsoleColor.Green;
        Console.Write("O");
        Console.ResetColor();
    }

    static void SpawnFood()
    {
        do
        {
            food = (
                random.Next(1, width - 1),
                random.Next(1, height - 1)
            );
        }
        while (snake.Contains(food));
    }

    static void DrawFood()
    {
        Console.SetCursorPosition(food.x, food.y);
        Console.ForegroundColor = ConsoleColor.Red;
        Console.Write("@");
        Console.ResetColor();
    }

    static void DrawBorder() //duvar çizme metodu
    {
        Console.ForegroundColor = ConsoleColor.Blue; //rengi mavi olsun

        for (int x = 0; x < width; x++)
        {
            Console.SetCursorPosition(x, 0);
            Console.Write("#");
            Console.SetCursorPosition(x, height - 1);
            Console.Write("#");
        }

        for (int y = 0; y < height; y++)
        {
            Console.SetCursorPosition(0, y);
            Console.Write("#");
            Console.SetCursorPosition(width - 1, y);
            Console.Write("#");
        }

        Console.ResetColor();
    }
}
