using Framework.Ecs.System;
using Framework.Ecs.Tick;
using Models.Models.AimState;
using Models.Models.Aiming;

namespace Models.Systems;

public class FinishAimStateSystem : System<(AimingModel aiming, AimStateModel aimStateModel)>
{
	protected override void Tick(ITick tick)
	{
	}

	public FinishAimStateSystem()
		: base(0)
	{
	}
}
