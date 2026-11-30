using Game.Global.Inventory;
using Models.References.Inventory;

namespace Game.Battle.ItemType
{
	public class PoliceRadioItemTypeViewDescription : InventoryItemTypeViewDescription
	{
		public override InventoryItemType Type
		{
			get
			{
				return InventoryItemType.Ammo;
			}
		}
	}
}
