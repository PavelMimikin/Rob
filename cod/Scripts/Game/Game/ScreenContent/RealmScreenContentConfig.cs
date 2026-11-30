using System;
using System.Collections.Generic;
using Content.ContentWrappers;
using Game.Global;
using Game.Shared;
using Start;

namespace Game.ScreenContent
{
	internal class RealmScreenContentConfig : IScreenContentConfig
	{
		private readonly ScreenManager _screenManager;

		private readonly RealmScreenLoadedContent _realm;

		public IEnumerable<ILoadedContent> Content
		{
			get
			{
				return null;
			}
		}

		public RealmScreenContentConfig(GlobalModel model, ViewContainer viewContainer, ScreenManager screenManager)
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
