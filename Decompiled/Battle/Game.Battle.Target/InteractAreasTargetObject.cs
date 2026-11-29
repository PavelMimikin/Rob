using System.Collections.Generic;
using Game.Targets;
using Models.MathUtils;
using Models.Models.PositionModel;
using Models.Models.RotationModel;

namespace Game.Battle.Target;

public class InteractAreasTargetObject : ITargetObject
{
	public int EntityId { get; }

	public TargetName TargetName { get; set; }

	public TargetHintObject TargetHintObject { get; }

	public IReadOnlyList<OBB> Areas { get; }

	public bool AreasAreLocalSpace { get; }

	public InteractAreasTargetSubsystem.Options Options { get; }

	public IPositionModel PositionModel { get; }

	public IRotationModel RotationModel { get; }

	public InteractAreasTargetObject(int entityId, IReadOnlyList<OBB> areas, TargetName targetName, InteractAreasTargetSubsystem.Options options, IPositionModel positionModel, TargetHintObject targetHintObject)
	{
	}

	public InteractAreasTargetObject(int entityId, IReadOnlyList<OBB> areas, TargetName targetName, InteractAreasTargetSubsystem.Options options, IPositionModel positionModel, IRotationModel rotationModel, TargetHintObject targetHintObject)
	{
	}
}
