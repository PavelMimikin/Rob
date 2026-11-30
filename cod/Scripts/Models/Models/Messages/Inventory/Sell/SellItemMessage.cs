using Framework.Ecs.Message;

namespace Models.Messages.Inventory.Sell
{
	public abstract class SellItemMessage : Message
	{
		public abstract int TraderEntityId { get; }
	}
}
