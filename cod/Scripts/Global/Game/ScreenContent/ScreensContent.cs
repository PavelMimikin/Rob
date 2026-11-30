using Game.Shared;

namespace Game.ScreenContent
{
	public class ScreensContent
	{
		private readonly IScreenContentConfig _battle;

		private readonly IScreenContentConfig _mainMenu;

		private readonly IScreenContentConfig _realm;

		private readonly IScreenContentConfig _startGame;

		public IScreenContentConfig this[ILoadScreen loadScreen]
		{
			get
			{
				return null;
			}
		}

		public ScreensContent(IScreenContentConfig battle, IScreenContentConfig mainMenu, IScreenContentConfig realm, IScreenContentConfig startGame)
		{
		}
	}
}
