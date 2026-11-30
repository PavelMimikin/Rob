using System.Collections.Generic;
using Core;
using Core.Updater;
using Game.Battle.Inputs;
using Game.Global;
using Game.Shared.Models.Screens;
using UnityEngine.InputSystem;

namespace Game.Battle.Ui
{
	public class BecomeRobberModelUpdater : IUpdater
	{
		private readonly IBattleEntitiesModel _battleEntitiesModel;

		private readonly InputHoldModel _inputHoldModel;

		private readonly InputAction _action;

		private readonly List<IScreenModel> _dialogs;

		private bool _canPressing;

		public BecomeRobberModelUpdater(BattleModel battleModel, GlobalModel globalModel, InputAction action, IRegisterDisposable disposable)
		{
		}

		private void OnStarted(InputAction.CallbackContext context)
		{
		}

		public void Update()
		{
		}
	}
}
