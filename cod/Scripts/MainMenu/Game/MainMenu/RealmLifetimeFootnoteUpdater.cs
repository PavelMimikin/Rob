using System;
using Core.Updater;
using Framework.Core.Now;
using Game.Global;
using Game.Shared.Models.Screens;
using Models.Models.RegionUserRealm;
using UI;
using UnityEngine.UI;

namespace Game.MainMenu
{
	public class RealmLifetimeFootnoteUpdater : IUpdater
	{
		private readonly TextLabel<long> _realmTimerFootnote;

		private readonly Graphic _realmFootnoteView;

		private readonly RegionUserRealmModel _realmModel;

		private readonly INow _now;

		private readonly Predicate<IScreenModel> _isClosed;

		private readonly IScreenModel[] _ignoredScreens;

		private bool _wasActive;

		public RealmLifetimeFootnoteUpdater(TextLabel<long> realmTimerFootnote, Graphic realmFootnoteView, GlobalModel globalModel, MainMenuModel mainMenuModel)
		{
		}

		public void Update()
		{
		}

		private bool IsActive()
		{
			return false;
		}

		private bool IsClosed(IScreenModel screen)
		{
			return false;
		}
	}
}
