using System;
using System.Runtime.CompilerServices;
using Framework.Ecs.System;
using Framework.Ecs.Tick;
using Models.Models.HelicopterControlOwner;
using Models.Models.HelicopterRotationInput;
using Models.Models.HelicopterThrustInput;
using Models.Models.HelicopterTiltInput;

namespace Models.Systems
{
	[TupleElementNames(new string[] { "controlOwner", "thrustInput", "tiltInput", "rotationInput" })]
	public class HelicopterControllerApplyHelicopterInputByEmptySystem : System<ValueTuple<HelicopterControlOwnerModel, HelicopterThrustInputModel, HelicopterTiltInputModel, HelicopterRotationInputModel>>
	{
		protected override void Tick(ITick tick)
		{
		}

		public HelicopterControllerApplyHelicopterInputByEmptySystem()
			: base(0)
		{
		}
	}
}
