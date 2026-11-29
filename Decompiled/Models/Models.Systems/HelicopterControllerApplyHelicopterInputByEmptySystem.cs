using Framework.Ecs.System;
using Framework.Ecs.Tick;
using Models.Models.HelicopterControlOwner;
using Models.Models.HelicopterRotationInput;
using Models.Models.HelicopterThrustInput;
using Models.Models.HelicopterTiltInput;

namespace Models.Systems;

public class HelicopterControllerApplyHelicopterInputByEmptySystem : System<(HelicopterControlOwnerModel controlOwner, HelicopterThrustInputModel thrustInput, HelicopterTiltInputModel tiltInput, HelicopterRotationInputModel rotationInput)>
{
	protected override void Tick(ITick tick)
	{
	}

	public HelicopterControllerApplyHelicopterInputByEmptySystem()
		: base(0)
	{
	}
}
