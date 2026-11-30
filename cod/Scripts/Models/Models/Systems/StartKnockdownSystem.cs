using System;
using System.Numerics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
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

namespace Models.Systems
{
	[TupleElementNames(new string[] { "knockdownRequest", "knockdown", "transformModel", "knockdownLeaveState", "interrupt", "desiredYawModel", "character" })]
	public class StartKnockdownSystem : System<ValueTuple<RequestModel<Vector3>, KnockdownModel, ITransformModel, KnockdownLeaveStateModel, CharacterInterruptModel, DesiredYawModel, CharacterControllerModel>>
	{
		private readonly IWorldInterruptModel _worldInterruptModel;

		public StartKnockdownSystem(IWorldInterruptModel worldInterruptModel)
			: base(0)
		{
		}

		protected override void Tick(ITick tick)
		{
		}

		private ValueTuple<float, bool> CalculateDefaultKnockdownParams(ITransformModel transformModel, [In][IsReadOnly] ref Vector3 knockdownDirection)
		{
			return default(ValueTuple<float, bool>);
		}

		private ValueTuple<float, bool> CalculateSwimmingKnockdownParams(ITransformModel transformModel)
		{
			return default(ValueTuple<float, bool>);
		}
	}
}
