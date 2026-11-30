using Game.Global.Inventory.Reveal.Models;
using Models.Models.InventoryItemModel;

namespace Game.Battle.Inventory
{
	public interface IItemMoveContext
	{
		IInventoryItemModel ItemModel { get; }

		IRevealContainerModel RevealContainerModel { get; }

		bool Revealed { get; }

		int Count { get; }

		int Ammo { get; }

		int Durability { get; }

		int CumulativePoints { get; }
	}
}
