using Content.ContentWrappers;
using Core;
using Core.Updater;
using Game.Common;
using Game.Global.ImprisonmentYears;
using Game.Global.SkinCenter;
using Inputs;
using Models.Models.BattleCharacter;
using Network.Connection;
using UnityEngine;

namespace Game.Global.Tattoo.Dialog
{
	public class TattooUnlockDialogUpdater : IUpdater
	{
		private readonly GlobalModel _globalModel;

		private readonly SkinCenterModel _skinCenterModel;

		private readonly TattooUnlockDialogModel _dialogModel;

		private readonly IImprisonmentYearsReadonlyModel _imprisonmentYearsModel;

		private readonly TattooUnlockDialogView _view;

		private readonly IUpdater _updaters;

		public TattooUnlockDialogUpdater(GlobalModel globalModel, BattleCharacterModel playerServerModel, IRoomConnection roomConnection, GlobalScreenContent globalScreenContent, SceneContent<TattooUnlockSceneView> tattooUnlockScene, SkinCenterModel skinCenterModel, Transform canvasParent, InputHandlersManager inputHandlersManager, InputActions inputActions, IImprisonmentYearsReadonlyModel claimedImprisonmentYearsModel, IImprisonmentYearsReadonlyModel imprisonmentYearsModel, IRegisterDisposable disposable)
		{
		}

		public void Update()
		{
		}

		private void Close()
		{
		}

		private void ReinitializeModel()
		{
		}

		private void UpdateOwnerAward()
		{
		}

		private void UpdateNextAward()
		{
		}
	}
}
