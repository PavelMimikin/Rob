using Models.References.Battle;
using Models.References.Cop;

namespace Models.Messages;

public class CopToCitizenMessage : CopChangeRoleMessage
{
	public override PlayerRoleDescription RequiredRole => null;

	public override CopPresetDescription CopPreset => null;

	public override string Type => null;
}
