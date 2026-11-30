namespace Models.Models.Roulette
{
	public class RouletteCheatModel
	{
		public bool IsEnabled
		{
			get
			{
				return false;
			}
		}

		public int CheatWinningNumber { get; private set; }

		public void Enable(int number)
		{
		}

		public void Disable()
		{
		}
	}
}
