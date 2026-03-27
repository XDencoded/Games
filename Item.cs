using PacMan;
class Items
		{
			public int Item { get; private set; }


			public Items(int item = -1) { Item = item; }


			public void SetItem(char[,] map, Player player)
			{
				if (map[player.X, player.Y] == '·')
				{
					Item++;
					map[player.X, player.Y] = ' ';
				}
			}
		}