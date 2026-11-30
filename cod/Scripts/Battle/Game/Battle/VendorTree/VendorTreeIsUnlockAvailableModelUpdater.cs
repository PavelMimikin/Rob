using Core.Updater;
using Framework.Core.Now;
using Game.Battle.EntityModel.Player;
using Game.Battle.VendorTree.Models;
using Models.References;

namespace Game.Battle.VendorTree
{
	public class VendorTreeIsUnlockAvailableModelUpdater : IUpdater
	{
		private readonly VendorTreeDialogModel _dialogModel;

		private readonly IBattleEntitiesModel _battleEntitiesModel;

		private readonly PlayerEntityModel _player;

		private readonly BattleModeDescription _battleMode;

		private readonly INow _now;

		public VendorTreeIsUnlockAvailableModelUpdater(BattleModel battleModel, BattleModeDescription battleMode)
		{
		}

		public void Update()
		{
		}
	}
}
