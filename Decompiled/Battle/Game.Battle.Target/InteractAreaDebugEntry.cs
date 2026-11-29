using System.Collections.Generic;
using Models.MathUtils;
using Models.Models.PositionModel;
using Models.Models.RotationModel;

namespace Game.Battle.Target;

public readonly struct InteractAreaDebugEntry
{
	public int EntityId { get; } = 0;

	public IReadOnlyList<OBB> Areas { get; } = null;

	public InteractAreaHitResult Result { get; } = default;

	public bool AreAreasInLocalSpace { get; } = false;

	public IPositionModel PositionModel { get; } = null;

	public IRotationModel RotationModel { get; } = null;

	public InteractAreaDebugEntry(int entityId, IReadOnlyList<OBB> areas, InteractAreaHitResult result, bool areAreasInLocalSpace, IPositionModel positionModel, IRotationModel rotationModel)
	{
	}
}
