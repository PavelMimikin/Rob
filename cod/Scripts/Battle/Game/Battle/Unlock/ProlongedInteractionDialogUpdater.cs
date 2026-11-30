using Core;
using Core.Updater;
using Inputs;
using UnityEngine;

namespace Game.Battle.Unlock
{
	public class ProlongedInteractionDialogUpdater : IUpdater
	{
		private readonly IUpdater _updater;

		public ProlongedInteractionDialogUpdater(InputHandlersManager inputHandlersManager, DeviceModel deviceModel, IRegisterDisposable registerDisposable, BattleModel battleModel, BattleScreenContent battleScreenContent, Transform parent, InputActions.BattleActions battleActions)
		{
		}

		public void Update()
		{
		}
	}
}
