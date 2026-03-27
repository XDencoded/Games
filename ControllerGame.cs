namespace PacMan;



public class ControllerGame
{
	public bool IsGame { get; private set; }

	public ControllerGame(bool isGame) { IsGame = isGame; }

	public bool ExitGame()
	{
		var key = Console.ReadKey(true);

		if (key.Key == ConsoleKey.E)
		{
			return false;
		}

		if (key.Key == ConsoleKey.R)
		{
			return true; 
		}

		return IsGame;
	}

	public void InfoGame()
	{
				Console.SetCursorPosition(6, 4);
				Console.ForegroundColor = ConsoleColor.Red;
				Console.WriteLine("Game Over");
				Console.ResetColor();
	}
}