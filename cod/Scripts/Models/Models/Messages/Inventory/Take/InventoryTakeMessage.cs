using System.Collections.Generic;
using Framework.Ecs.Message;
using Framework.Replication.Data.List;
using Framework.Replication.Data.Primitive;

namespace Models.Messages.Inventory.Take
{
	public class InventoryTakeMessage : Message
	{
		private readonly ListData<IPrimitiveData<int>> _entityIds;

		private readonly ListData<InventoryTakeCommandData> _commands;

		public int EntityIdsCount
		{
			get
			{
				return 0;
			}
		}

		public override string Type
		{
			get
			{
				return null;
			}
		}

		public InventoryTakeMessage(List<int> entityIds, List<InventoryTakeCommand> commands)
		{
		}

		public InventoryTakeMessage()
		{
		}

		private void AddProperties()
		{
		}

		public IEnumerable<InventoryTakeCommand> GetCommands()
		{
			return null;
		}

		public int GetFirstEntityId()
		{
			return 0;
		}

		public int GetEntityId(int entityIdIndex)
		{
			return 0;
		}
	}
}
