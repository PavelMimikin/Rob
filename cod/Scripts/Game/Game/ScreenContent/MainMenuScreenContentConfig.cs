using System;
using System.Collections.Generic;
using Content.ContentWrappers;
using Game.Global;
using Game.Shared;
using Start;

namespace Game.ScreenContent
{
	internal class MainMenuScreenContentConfig : IScreenContentConfig
	{
		private readonly ScreenManager _screenManager;

		private readonly MainMenuScreenLoadedContent _mainMenu;

		public IEnumerable<ILoadedContent> Content
		{
			get
			{
				return null;
			}
		}

		public MainMenuScreenContentConfig(GlobalModel globalModel, ViewContainer viewContainer, ScreenManager screenManager)
		{
		}

		public IDisposable CreateUpdater()
		{
			return null;
		}

		public bool IsContentActual(ILoadScreen screen)
		{
			return false;
		}
	}
}
