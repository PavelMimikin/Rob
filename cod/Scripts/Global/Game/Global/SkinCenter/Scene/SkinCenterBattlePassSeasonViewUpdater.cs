using Content.Disposable;
using Core;
using Core.Updater;
using Game.Global.BattlePass;
using Game.Global.UI.SkinCenter;
using UnityEngine;

namespace Game.Global.SkinCenter.Scene
{
	public class SkinCenterBattlePassSeasonViewUpdater : IUpdater
	{
		private readonly SkinCenterDialogModel _dialogModel;

		private readonly BattlePassContentLoadingModel _contentLoadingModel;

		private readonly Transform _container;

		private BattlePassViewDescription _generated;

		private IDisposableContent<Transform> _disposableContent;

		public SkinCenterBattlePassSeasonViewUpdater(SkinCenterDialogModel dialogModel, BattlePassContentLoadingModel contentLoadingModel, Transform container, IRegisterDisposable registerDisposable)
		{
		}

		public void Update()
		{
		}

		private void Dispose()
		{
		}
	}
}
