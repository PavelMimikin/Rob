using Game.Global.Inventory;
using Models.References.Inventory;
using UnityEngine;

namespace Game.Battle.ItemType
{
	[CreateAssetMenu(fileName = "VideoCardItemTypeViewDescription", menuName = "ScriptableObjects/ViewDescription/ItemType/VideoCardItemTypeViewDescription")]
	public class VideoCardItemTypeViewDescription : InventoryItemTypeViewDescription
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
