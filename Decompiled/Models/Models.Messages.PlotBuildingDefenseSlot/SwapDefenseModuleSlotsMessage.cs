using Models.References.DefenseBlock;

namespace Models.Messages.PlotBuildingDefenseSlot;

public class SwapDefenseModuleSlotsMessage : SwapDefenseBlockSlotsMessage
{
	public override string Type => null;

	public SwapDefenseModuleSlotsMessage(int entityId, DefenseBlockModuleSlotDescription firstSlot, DefenseBlockModuleSlotDescription secondSlot)
		: base(null, 0, null, null)
	{
	}

	public SwapDefenseModuleSlotsMessage()
		: base(null, 0, null, null)
	{
	}
}
