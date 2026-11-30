using Core.Updater;
using Game.Battle.Map;
using Game.Global;
using Game.Global.Checkers;
using Game.Global.Party;
using Game.Global.UI;
using UnityEngine;

namespace Game.Battle.Party
{
	public class BattlePartyPanelsParentVisibleUpdater : IUpdater
	{
		private readonly PartyModel _partyModel;

		private readonly BattleModel _battleModel;

		private readonly GlobalModel _globalModel;

		private readonly MapDialogModel _mapDialogModel;

		private readonly GameObject[] _views;

		private readonly bool _disableOnMap;

		private readonly RectTransform _hudContainer;

		private readonly RectTransform _topHudContainer;

		private readonly ScreenOpenChecker _screensToTopChecker;

		private readonly ScreenOpenChecker _screensToHideChecker;

		private bool _isOnTop;

		private bool _isVisible;

		public BattlePartyPanelsParentVisibleUpdater(PartyModel partyModel, BattleModel battleModel, GlobalModel globalModel, UiContainersView uiContainersView, bool disableOnMap, params GameObject[] views)
		{
		}

		public void Update()
		{
		}

		private bool NeedOnTop()
		{
			return false;
		}

		private bool IsVisible()
		{
			return false;
		}
	}
}
