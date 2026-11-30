using Game.Global.Inventory;
using Models.References.Inventory;
using UnityEngine;
using UnityEngine.Localization;

namespace Game.Battle.Inventory
{
	[CreateAssetMenu(fileName = "WeaponItemTypeViewDescription", menuName = "ScriptableObjects/ViewDescription/WeaponItemTypeDescription")]
	public class WeaponItemTypeViewDescription : InventoryItemTypeViewDescription
	{
		private enum WeaponType
		{
			AssaultRifle = 0,
			Handgun = 1,
			Shotgun = 2,
			Smg = 3
		}

		[SerializeField]
		private WeaponType weaponType;

		[field: SerializeField]
		public LocalizedString Damage { get; private set; }

		[field: SerializeField]
		public LocalizedString DamageValue { get; private set; }

		[field: SerializeField]
		public LocalizedString FireRate { get; private set; }

		[field: SerializeField]
		public LocalizedString Magazine { get; private set; }

		[field: SerializeField]
		public string AmmoSymbol { get; private set; }

		public override InventoryItemType Type
		{
			get
			{
				return InventoryItemType.Ammo;
			}
		}
	}
}
