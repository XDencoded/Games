using PacMan;	
	class Info
		{
			private Items coin;
			public Info(Items item) { coin = item; }

			public void RenderInfoItem()
			{
				Console.SetCursorPosition(0, 12);
				Console.Write($"У вас {coin.Item} очков.");
				Console.SetCursorPosition(0, 13);
				Console.WriteLine($"** {new string('-', 20)} **");
				Console.SetCursorPosition(0, 14);
				Console.Write($"Для перезапуска нажмите R.");
				Console.SetCursorPosition(0, 15);
				Console.Write($"Для выхода нажмите E.");
			}
		}