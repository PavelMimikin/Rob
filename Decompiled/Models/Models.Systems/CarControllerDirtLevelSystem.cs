using Framework.Ecs.System;
using Framework.Ecs.Tick;
using Models.Models.PrimitiveModel;
using Models.Models.VehicleDirtLevel;
using Models.Models.Velocity;
using Models.References.DirtyingSettings;

namespace Models.Systems;

public class CarControllerDirtLevelSystem : System<(VelocityModel linearVelocity, VehicleDirtLevelModel dirtLevelModel, (IPrimitiveModel<bool> isTouchGround, IPrimitiveModel<byte> surfaceType)[] wheels)>
{
	private readonly DirtyingLevelSettings _dirtyingLevelSettings;

	public CarControllerDirtLevelSystem(DirtyingLevelSettings dirtyingSettings)
		: base(0)
	{
	}

	protected override void Tick(ITick tick)
	{
	}
}
