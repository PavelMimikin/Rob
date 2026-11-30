using System;
using Core;
using Core.Updater;
using Framework.Core.Now;
using Game.Common;
using Game.Global.SkinCenter;
using Game.Global.UI.Tooltip;
using Inputs;
using Models.Models.BattlePass;
using Network.Connection;
using UnityEngine;
using UnityEngine.Localization;

namespace Game.Global.BattlePass
{
	public class BattlePassPremiumDialogUpdater : IUpdater
	{
		private readonly IUpdater[] _updaters;

		public BattlePassPremiumDialogUpdater(GlobalModel globalModel, BattlePassModel battlePassModel, BattlePassAwardsModel battlePassAwards, Func<int> getPoints, SkinCenterModel skinCenterModel, ICoinsReadonlyModel cryptoCoinsModel, ICoinsReadonlyModel coinsModel, INow now, IRoomConnection roomConnection, IRoomConnection buyCryptoRoomConnection, Func<LocalizedString> getShopActionsRestriction, GlobalScreenContent globalScreenContent, InputHandlersManager inputHandlersManager, InputActions inputActions, RectTransform parent, IRegisterDisposable registerDisposable)
		{
		}

		public void Update()
		{
		}

		private static void CloseTooltip(TooltipModel tooltipModel)
		{
		}
	}
}
