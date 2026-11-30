using Models.References.DefenseBlock;

namespace Models.Messages.PlotBuildingDefenseSlot
{
	public class UnsetDefenseModuleSlotMessage : UnsetDefenseBlockSlotMessage
	{
		public override string Type
		{
			get
			{
				return null;
			}
		}

		public UnsetDefenseModuleSlotMessage(int entityId, DefenseBlockModuleSlotDescription defenseModuleSlot)
			: base(null, 0, null)
		{
		}

		public UnsetDefenseModuleSlotMessage()
			: base(null, 0, null)
		{
		}
	}
}
