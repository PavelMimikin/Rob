using Framework.Replication.Data.Primitive;
using Models.References.Battle;
using Models.References.Cop;

namespace Models.Messages;

public class CitizenToCopMessage : CopChangeRoleMessage
{
	private readonly IPrimitiveData<CopPresetDescription> _copPreset;

	public override PlayerRoleDescription RequiredRole => null;

	public override CopPresetDescription CopPreset => null;

	public override string Type => null;

	public CitizenToCopMessage(CopPresetDescription copPreset)
	{
	}

	public CitizenToCopMessage()
	{
	}
}
