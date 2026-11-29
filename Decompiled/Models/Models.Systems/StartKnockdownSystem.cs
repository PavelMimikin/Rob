using System.Numerics;
using Framework.Ecs.System;
using Framework.Ecs.Tick;
using Models.Models.CharacterController;
using Models.Models.CharacterInterrupt;
using Models.Models.DesiredYaw;
using Models.Models.Knockdown;
using Models.Models.KnockdownLeaveState;
using Models.Models.Request;
using Models.Models.TransformModel;
using Models.Models.WorldInterruptModel;

namespace Models.Systems;

public class StartKnockdownSystem : System<(RequestModel<Vector3> knockdownRequest, KnockdownModel knockdown, ITransformModel transformModel, KnockdownLeaveStateModel knockdownLeaveState, CharacterInterruptModel interrupt, DesiredYawModel desiredYawModel, CharacterControllerModel character)>
{
	private readonly IWorldInterruptModel _worldInterruptModel;

	public StartKnockdownSystem(IWorldInterruptModel worldInterruptModel)
		: base(0)
	{
	}

	protected override void Tick(ITick tick)
	{
	}

	private (float, bool) CalculateDefaultKnockdownParams(ITransformModel transformModel, in Vector3 knockdownDirection)
	{
		return default;
	}

	private (float, bool) CalculateSwimmingKnockdownParams(ITransformModel transformModel)
	{
		return default;
	}
}
