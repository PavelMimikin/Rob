using Game.Shared.Models.Screens;

namespace Game.Global.Checkers
{
	public class ScreenOpenChecker
	{
		private readonly IScreenModel[] _screens;

		private bool _anyOpen;

		public bool AnyOpen()
		{
			return false;
		}

		public bool AnyOpen(out bool changed)
		{
			changed = default(bool);
			return false;
		}

		public bool AllClose()
		{
			return false;
		}

		public bool AllClose(out bool changed)
		{
			changed = default(bool);
			return false;
		}

		public ScreenOpenChecker(IScreenModel[] screens)
		{
		}
	}
}
