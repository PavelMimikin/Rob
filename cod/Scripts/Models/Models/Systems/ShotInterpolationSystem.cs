using System;
using System.Runtime.CompilerServices;
using Framework.Ecs.System;
using Framework.Ecs.Tick;
using Models.Models.LastLookDirection;
using Models.Models.ShotInterpolation;
using Models.Models.TransformModel;

namespace Models.Systems
{
	[TupleElementNames(new string[] { "transformModel", "lastLookDirectionModel", "shotInterpolationModel" })]
	public class ShotInterpolationSystem : System<ValueTuple<ITransformModel, LastLookDirectionModel, ShotInterpolationModel>>
	{
		protected override void Tick(ITick tick)
		{
		}

		public ShotInterpolationSystem()
			: base(0)
		{
		}
	}
}
