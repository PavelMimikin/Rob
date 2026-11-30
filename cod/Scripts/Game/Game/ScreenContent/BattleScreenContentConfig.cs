using System;
using System.Collections.Generic;
using Content;
using Content.ContentWrappers;
using Game.Global;
using Game.Shared;
using Models.Models.RegionUserBattleRoom;
using Start;

namespace Game.ScreenContent
{
	internal class BattleScreenContentConfig : IScreenContentConfig
	{
		private readonly ScreenManager _screenManager;

		private readonly RegionUserBattleRoomModel _battleRoomModel;

		private readonly IListLoadedContent _battle;

		public IEnumerable<ILoadedContent> Content
		{
			get
			{
				return null;
			}
		}

		public BattleScreenContentConfig(GlobalModel globalModel, ViewContainer viewContainer, ScreenManager screenManager)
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
