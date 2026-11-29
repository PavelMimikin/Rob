using Framework.Ecs.Message;
using Framework.Replication.Data.Primitive;
using Models.References;

namespace Models.Messages;

public class CheatBreakPlotDefenseBlocksMessage : Message
{
	private readonly IPrimitiveData<PlotSlotDescription> _slot;

	public PlotSlotDescription Slot => null;

	public override string Type => null;

	public CheatBreakPlotDefenseBlocksMessage(PlotSlotDescription slot)
	{
	}

	public CheatBreakPlotDefenseBlocksMessage()
	{
	}
}
