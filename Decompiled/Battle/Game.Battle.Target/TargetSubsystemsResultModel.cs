using Game.Battle.Target.Debug;

namespace Game.Battle.Target;

public class TargetSubsystemsResultModel
{
	public UnityRaycastResultModel UnityRaycastResultModel { get; }

	public UnitySpherecastResultModel UnitySpherecastResultModel { get; }

	public InteractAreasResultModel InteractAreasResultModel { get; }

	public DebugEnableType EnableDebugType { get; set; }
}
