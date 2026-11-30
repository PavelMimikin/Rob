using Models.Models.ThrowableItem;
using Models.Models.ThrowableItemCooldown;
using Models.References.Inventory;

namespace Models.Models.ThrowItem
{
	public class ThrowItemModel
	{
		public bool CheckThrowItemInHands(ThrowableItemModel throwableItemModel, ThrowableItemCooldownModel cooldownModel, long now)
		{
			return false;
		}

		private bool CheckThrowItem(ThrowableItemCooldownModel cooldownModel, long now, ThrowableItemDescription throwableItem)
		{
			return false;
		}
	}
}
