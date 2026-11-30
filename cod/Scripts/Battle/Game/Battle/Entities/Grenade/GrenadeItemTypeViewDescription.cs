using Game.Global.Inventory;
using Models.References.Inventory;
using UnityEngine;
using UnityEngine.Localization;

namespace Game.Battle.Entities.Grenade
{
	[CreateAssetMenu(fileName = "GrenadeItemTypeViewDescription", menuName = "ScriptableObjects/ViewDescription/ItemType/GrenadeItemTypeViewDescription")]
	public class GrenadeItemTypeViewDescription : InventoryItemTypeViewDescription
	{
		[field: SerializeField]
		public LocalizedString Damage { get; private set; }

		public override InventoryItemType Type
		{
			get
			{
				return InventoryItemType.Ammo;
			}
		}
	}
}
