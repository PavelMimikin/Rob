using Core.Updater;
using Models.References;
using UnityEngine;

namespace Game.Battle.VendorTree
{
	public class VendorTreeHintVisibilityUpdater : IUpdater
	{
		private readonly IBattleEntitiesModel _battleEntitiesModel;

		private readonly BattleModeDescription _battleMode;

		private readonly GameObject _hintContainer;

		private bool? _wasVisible;

		public VendorTreeHintVisibilityUpdater(IBattleEntitiesModel battleEntitiesModel, BattleModeDescription battleMode, GameObject hintContainer)
		{
		}

		public void Update()
		{
		}

		private bool IsHintAvailable()
		{
			return false;
		}
	}
}
