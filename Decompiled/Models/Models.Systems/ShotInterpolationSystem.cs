using Framework.Ecs.System;
using Framework.Ecs.Tick;
using Models.Models.LastLookDirection;
using Models.Models.ShotInterpolation;
using Models.Models.TransformModel;

namespace Models.Systems;

public class ShotInterpolationSystem : System<(ITransformModel transformModel, LastLookDirectionModel lastLookDirectionModel, ShotInterpolationModel shotInterpolationModel)>
{
	protected override void Tick(ITick tick)
	{
	}

	public ShotInterpolationSystem()
		: base(0)
	{
	}
}
