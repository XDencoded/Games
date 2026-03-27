namespace PacMan;



public class Player
{
	public int X { get; protected set; }
	public int Y { get; protected set; }
	protected char _symbol;

	public Player(int x, int y, char symbol)
	{
		X = x;
		Y = y;
		_symbol = symbol;
	}
}