using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Models.Messages.Inventory.Take;

namespace Game.Battle.Inventory
{
	[IsReadOnly]
	public struct TakeItemAction : IItemAction
	{
		[CompilerGenerated]
		private readonly List<int> _003CEntityIds_003Ek__BackingField;

		[CompilerGenerated]
		private readonly List<InventoryTakeCommand> _003CCommands_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IReadOnlyList<ExternalItemMoveContext> _003CFromContexts_003Ek__BackingField;

		public List<int> EntityIds
		{
			[CompilerGenerated]
			get
			{
				return _003CEntityIds_003Ek__BackingField;
			}
		}

		public List<InventoryTakeCommand> Commands
		{
			[CompilerGenerated]
			get
			{
				return _003CCommands_003Ek__BackingField;
			}
		}

		public IReadOnlyList<ExternalItemMoveContext> FromContexts
		{
			[CompilerGenerated]
			get
			{
				return _003CFromContexts_003Ek__BackingField;
			}
		}

		public TakeItemAction(List<int> entityIds, List<InventoryTakeCommand> commands, IReadOnlyList<ExternalItemMoveContext> fromContexts)
		{
			_003CEntityIds_003Ek__BackingField = null;
			_003CCommands_003Ek__BackingField = null;
			_003CFromContexts_003Ek__BackingField = null;
		}
	}
}
