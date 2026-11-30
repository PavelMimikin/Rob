using Core;
using Core.Pool;
using Core.Updater;
using Framework.Core.Now;
using Game.Battle.EntityModel.Player;
using Game.Battle.Inventory;
using Game.Global.Inventory;
using Models.Models.BattleCharacter;
using Models.Models.EquipAmmoModel;

namespace Game.Battle.QuickSlots
{
	public class QuickSlotsEquipViewUpdater : IUpdater
	{
		private readonly IUpdater _updaters;

		public QuickSlotsEquipViewUpdater(BattleModel battleModel, IEquipAmmoModel equipAmmoModel, ItemQuickSlotWeaponView weaponFirstView, ItemQuickSlotWeaponView weaponSecondView, InventoryItemViewDescriptions inventoryItemViewDescriptions, BattleCharacterModel serverModel, PlayerClientModel clientModel, UpdaterPool updaterPool, INow now, IRegisterDisposable registerDisposable)
		{
		}

		public void Update()
		{
		}
	}
}
