using System;
using System.Collections.Generic;
using Content;
using Content.ContentWrappers;
using Game.Global;
using Game.Shared;
using Start;

namespace Game.ScreenContent
{
	public class StartGameContentConfig : IScreenContentConfig
	{
		private readonly ScreenManager _screenManager;

		private readonly IListLoadedContent _startGame;

		public IEnumerable<ILoadedContent> Content
		{
			get
			{
				return null;
			}
		}

		public StartGameContentConfig(GlobalModel globalModel, ViewContainer viewContainer, ScreenManager screenManager)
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
