using Game.Global.Inventory;
using Models.References.Inventory;
using UnityEngine;

namespace Game.Battle.ItemType
{
	[CreateAssetMenu(fileName = "KeyItemTypeViewDescription", menuName = "ScriptableObjects/ViewDescription/ItemType/KeyItemTypeViewDescription")]
	public class KeyItemTypeViewDescription : InventoryItemTypeViewDescription
	{
		[field: SerializeField]
		public RobberyRank Rank { get; private set; }

		public override InventoryItemType Type
		{
			get
			{
				return InventoryItemType.Ammo;
			}
		}
	}
}
