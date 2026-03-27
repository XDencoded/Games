using PacMan;
class Enemy : Player
{
	public Enemy(int x, int y, char symbol) : base(x, y, symbol) { }

	public List<(int x, int y)> FindPath(char[,] map, (int x, int y) start, (int x, int y) goal)
	{
		int width = map.GetLength(1);
		int height = map.GetLength(1);

		var queue = new Queue<List<(int x, int y)>>();
		var visited = new HashSet<(int x, int y)>();

		queue.Enqueue(new List<(int x, int y)> { start });
		visited.Add(start);

		var directions = new (int x, int y)[]
		{
						(-1, 0),
            (1, 0),
            (0, -1), 
            (0, 1)   
		};

		while (queue.Count > 0)
		{
			var path = queue.Dequeue();
			var current = path[path.Count - 1];

			if (current.x == goal.x && current.y == goal.y)
			{
				return path;
			}

			foreach (var direction in directions)
			{
				var nextX = current.x + direction.x;
				var nextY = current.y + direction.y;

				if (nextX >= 0 && nextX < height && nextY >= 0 && nextY < width &&
						map[nextX, nextY] != '+' && !visited.Contains((nextX, nextY)))
				{
					var newPath = new List<(int x, int y)>(path) { (nextX, nextY) };
					queue.Enqueue(newPath);
					visited.Add((nextX, nextY));
				}
			}
		}
		return null;
	}

	public (int, int) Move(char[,] map, int playerX, int playerY)
	{
		var path = FindPath(map, (X, Y), (playerX, playerY));

		if (path != null && path.Count > 1)
		{
			var nextStep = path[1];
			X = nextStep.x;
			Y = nextStep.y;
			return (X, Y);
		}

		Random random = new Random();
		var directions = new List<(int dx, int dy)>
				{
						(-1, 0),
						(1, 0),
						(0, -1),
						(0, 1)
				};

		if (X == playerX && Y == playerY)
		{
			Console.ForegroundColor = ConsoleColor.Red;
			Console.SetCursorPosition(0, 20);
			Console.Write("Game over");
			Console.ResetColor();
		}
		else
		{
			for (int i = 0; i < directions.Count; i++)
			{
				int j = random.Next(i, directions.Count);
				var temp = directions[i];
				directions[i] = directions[j];
				directions[j] = temp;
			}

			foreach (var direction in directions)
			{
				int newX = X + direction.dx;
				int newY = Y + direction.dy;

				if (newX >= 0 && newX < map.GetLength(0) && newY >= 0 && newY < map.GetLength(1) && map[newX, newY] != '+')
				{
					X = newX;
					Y = newY;
					return (X, Y);
				}
			}
		}

		return (X, Y);
	}

	public void Render()
	{
		Console.ForegroundColor = ConsoleColor.Yellow;
		Console.SetCursorPosition(Y, X);
		Console.Write(_symbol);
		Console.ResetColor();
	}
}