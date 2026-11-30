using System;
using System.Runtime.CompilerServices;
using Framework.Ecs.System;
using Framework.Ecs.Tick;
using Models.Models.PrimitiveModel;
using Models.Models.VehicleDirtLevel;
using Models.Models.Velocity;
using Models.References.DirtyingSettings;

namespace Models.Systems
{
	[TupleElementNames(new string[] { "linearVelocity", "dirtLevelModel", "wheels", "isTouchGround", "surfaceType" })]
	public class CarControllerDirtLevelSystem : System<ValueTuple<VelocityModel, VehicleDirtLevelModel, ValueTuple<IPrimitiveModel<bool>, IPrimitiveModel<byte>>[]>>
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
}
