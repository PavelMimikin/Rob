using Core;
using Core.Updater;
using Framework.Core.Now;
using Models.Models.BattleCharacter;

namespace Game.Battle.Inventory.Progress
{
	public class InventoryProgressItemModelUpdater : IUpdater
	{
		private enum ProgressType
		{
			None = 0,
			FromQuickSlot = 1,
			WeaponReload = 2,
			InventoryUsing = 3
		}

		private readonly IBattleEntitiesModel _battleEntitiesModel;

		private readonly InventoryProgressWeaponUpdater _progressWeaponUpdater;

		private readonly InventoryProgressQuickSlotUpdater _progressQuickSlotUpdater;

		private readonly InventoryProgressUseFromInventoryUpdater _progressUseFromInventoryUpdater;

		private ProgressType _type;

		private IUpdater _updaterByState;

		public InventoryProgressItemModelUpdater(INow now, IRegisterDisposable registerDisposable, IBattleEntitiesModel battleEntitiesModel)
		{
		}

		public void Update()
		{
		}

		private ProgressType GetProgressType(BattleCharacterModel battleCharacterModel)
		{
			return ProgressType.None;
		}
	}
}
