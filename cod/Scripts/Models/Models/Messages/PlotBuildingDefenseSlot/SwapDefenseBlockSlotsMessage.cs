using Framework.Ecs.Message;
using Framework.Replication.Data.Primitive;
using Framework.Replication.Enum;
using Models.References.DefenseBlock;

namespace Models.Messages.PlotBuildingDefenseSlot
{
	public abstract class SwapDefenseBlockSlotsMessage : Message
	{
		private readonly IPrimitiveData<int> _entityId;

		private readonly IPrimitiveData<DefenseBlockModuleSlotDescription> _firstSlot;

		private readonly IPrimitiveData<DefenseBlockModuleSlotDescription> _secondSlot;

		public int EntityId
		{
			get
			{
				return 0;
			}
		}

		public DefenseBlockModuleSlotDescription FirstSlot
		{
			get
			{
				return null;
			}
		}

		public DefenseBlockModuleSlotDescription SecondSlot
		{
			get
			{
				return null;
			}
		}

		protected SwapDefenseBlockSlotsMessage(ReadOnlyEnum<DefenseBlockModuleSlotDescription> @enum, int entityId, DefenseBlockModuleSlotDescription firstSlot, DefenseBlockModuleSlotDescription secondSlot)
		{
		}

		protected SwapDefenseBlockSlotsMessage(ReadOnlyEnum<DefenseBlockModuleSlotDescription> @enum)
		{
		}
	}
}
