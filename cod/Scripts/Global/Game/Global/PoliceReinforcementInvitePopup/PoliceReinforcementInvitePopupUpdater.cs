using Core;
using Core.Updater;
using Game.Common;
using Inputs;
using UnityEngine;

namespace Game.Global.PoliceReinforcementInvitePopup
{
	public class PoliceReinforcementInvitePopupUpdater : IUpdater
	{
		private readonly IUpdater _updater;

		public PoliceReinforcementInvitePopupUpdater(GlobalModel globalModel, GlobalScreenContent globalScreenContent, Transform popupContainer, IRegisterDisposable registerDisposable, InputActions inputActions, InputHandlersManager inputHandlersManager)
		{
		}

		public void Update()
		{
		}
	}
}
