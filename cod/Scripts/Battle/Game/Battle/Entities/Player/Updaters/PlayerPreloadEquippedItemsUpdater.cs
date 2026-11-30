using Core;
using Core.Updater;
using Game.Battle.Equipment.Weapon;
using Game.Global;
using Models.Models.EquipSlotsModel;
using Models.Models.WeaponSkins;
using Models.References.Inventory;

namespace Game.Battle.Entities.Player.Updaters
{
	public class PlayerPreloadEquippedItemsUpdater : IUpdater
	{
		private readonly ScopesLoadingModel _scopesLoadingModel;

		private readonly IEquipSlotsModel _equipSlotsModel;

		private readonly WeaponSkinsModel _weaponSkinsModel;

		private readonly BattleWeaponSkinViewDescriptions _skinViewDescriptions;

		private BattleWeaponSkinModificationDescription _weapon0;

		private BattleWeaponSkinModificationDescription _weapon1;

		public PlayerPreloadEquippedItemsUpdater(ScopesLoadingModel scopesLoadingModel, IEquipSlotsModel equipSlotsModel, WeaponSkinsModel weaponSkinsModel, BattleWeaponSkinViewDescriptions skinViewDescriptions, IRegisterDisposable disposable)
		{
		}

		public void Update()
		{
		}

		private void ResolveWeapon(EquipSlotDescription equipSlotDescription, ref BattleWeaponSkinModificationDescription currentSkin)
		{
		}

		private BattleWeaponSkinModificationDescription GetWeapon(EquipSlotDescription equipSlot)
		{
			return null;
		}

		private void Load(BattleWeaponSkinModificationDescription skin)
		{
		}

		private void Unload(BattleWeaponSkinModificationDescription skin)
		{
		}
	}
}
