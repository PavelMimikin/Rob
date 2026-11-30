using Models.References.DefenseBlock;

namespace Models.Messages.PlotBuildingDefenseSlot
{
	public class UnsetSpecialModuleSlotMessage : UnsetDefenseBlockSlotMessage
	{
		public override string Type
		{
			get
			{
				return null;
			}
		}

		public UnsetSpecialModuleSlotMessage(int entityId, DefenseBlockModuleSlotDescription defenseModuleSlot)
			: base(null, 0, null)
		{
		}

		public UnsetSpecialModuleSlotMessage()
			: base(null, 0, null)
		{
		}
	}
}
