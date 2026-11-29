using System.Collections.Generic;
using Models.Messages.Inventory.Take;

namespace Game.Battle.Inventory;

public readonly struct TakeItemAction : IItemAction
{
	public List<int> EntityIds { get; } = null;

	public List<InventoryTakeCommand> Commands { get; } = null;

	public IReadOnlyList<ExternalItemMoveContext> FromContexts { get; } = null;

	public TakeItemAction(List<int> entityIds, List<InventoryTakeCommand> commands, IReadOnlyList<ExternalItemMoveContext> fromContexts)
	{
	}
}
