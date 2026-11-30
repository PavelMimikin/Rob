using Models.References.DefenseBlock;

namespace Models.Messages.PlotBuildingDefenseSlot
{
	public class SwapSpecialModuleSlotsMessage : SwapDefenseBlockSlotsMessage
	{
		public override string Type
		{
			get
			{
				return null;
			}
		}

		public SwapSpecialModuleSlotsMessage(int entityId, DefenseBlockModuleSlotDescription firstSlot, DefenseBlockModuleSlotDescription secondSlot)
			: base(null, 0, null, null)
		{
		}

		public SwapSpecialModuleSlotsMessage()
			: base(null, 0, null, null)
		{
		}
	}
}
