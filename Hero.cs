using PacMan;


public class Hero : Player
{
    public Hero(int x, int y, char symbol) : base(x, y, symbol) { }

    public void Muve(char[,] map, ConsoleKeyInfo currentKey)
    {
        switch (currentKey.Key)
        {
            case ConsoleKey.UpArrow:
                if (map[X - 1, Y] != '+') X--;
                break;
            case ConsoleKey.DownArrow:
                if (map[X + 1, Y] != '+') X++;
                break;
            case ConsoleKey.LeftArrow:
                if (map[X, Y - 1] != '+') Y--;
                break;
            case ConsoleKey.RightArrow:
                if (map[X, Y + 1] != '+') Y++;
                break;
            case ConsoleKey.Escape:
                Environment.Exit(0);
                break;
        }
    }

    public void Render()
    {
        Console.ForegroundColor = ConsoleColor.Red;
        Console.SetCursorPosition(Y, X);
        Console.Write(_symbol);
        Console.ResetColor();
    }
}
