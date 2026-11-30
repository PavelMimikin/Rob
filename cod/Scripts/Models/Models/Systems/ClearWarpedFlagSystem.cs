using Framework.Ecs.System;
using Framework.Ecs.Tick;
using Models.Models.PrimitiveModel;

namespace Models.Systems
{
	public class ClearWarpedFlagSystem : System<IPrimitiveModel<bool>>
	{
		protected override void Tick(ITick tick)
		{
		}

		public ClearWarpedFlagSystem()
			: base(0)
		{
		}
	}
}
