using Framework.Ecs.Message;
using Framework.Replication.Data.Primitive;
using Models.References.Builder;
using Models.References.Cop;
using Models.References.FirstAidCabinet;

namespace Models.Messages;

public class RespawnMessage : Message
{
	private readonly IPrimitiveData<OutbuildingSlotDescription> _outbuildingSlot;

	private readonly IPrimitiveData<FirstAidCabinetSlotDescription> _firstAidCabinetSlot;

	private readonly IPrimitiveData<CopPresetDescription> _copPreset;

	public OutbuildingSlotDescription OutbuildingSlot => null;

	public FirstAidCabinetSlotDescription FirstAidCabinetSlot => null;

	public CopPresetDescription CopPreset => null;

	public override string Type => null;

	public RespawnMessage(OutbuildingSlotDescription outbuildingSlot, FirstAidCabinetSlotDescription firstAidCabinetSlot, CopPresetDescription copPreset)
	{
	}

	public RespawnMessage()
	{
	}
}
