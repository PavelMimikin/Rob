using System.Collections.Generic;
using Game.Shared.Models.Screens;

namespace Game.Global.Models.Screens
{
	public class ScreensModel
	{
		private readonly List<IScreenModel> _stack;

		public bool HasOpenedScreen
		{
			get
			{
				return false;
			}
		}

		public IScreenModel CurrentScreen
		{
			get
			{
				return null;
			}
		}

		public void Push(IScreenModel model)
		{
		}

		public void Remove(IScreenModel model)
		{
		}
	}
}
