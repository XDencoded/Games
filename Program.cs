using System;

namespace PacMan
{
	class Game
	{
		static void Main()
		{
			Console.CursorVisible = false;
			DateTime lastEnemyMoveTime = DateTime.Now;
			bool isGame = true;
			ControllerGame game = new ControllerGame(isGame);

			while (true)
			{
				Hero hero = new Hero(5, 4, '8');
				Enemy enemy = new Enemy(1, 1, '*');
				Items items = new Items();
				Map map = new Map();
				Info info = new Info(items);


				while (isGame)
				{
					Console.Clear();
					map.RenderMap();
					hero.Render();
					enemy.Render();

					items.SetItem(map.GetMap, hero);
					info.RenderInfoItem();

					if ((DateTime.Now - lastEnemyMoveTime).TotalSeconds >= 0.5)
					{
						enemy.Move(map.GetMap, hero.X, hero.Y);
						lastEnemyMoveTime = DateTime.Now;
					}
					if (Console.KeyAvailable)
					{
						var currentKey = Console.ReadKey(true);
						hero.Muve(map.GetMap, currentKey);
					}

					Thread.Sleep(50);
					if (hero.X == enemy.X && hero.Y == enemy.Y)
					{
						isGame = false;
					}
				}

				game.InfoGame();

				bool reset = game.ExitGame();
				Console.Write(reset);

				if (!reset) break;
				else if(reset)
				{
					isGame = true;
					continue;
				};				
			}
		}
	}
}