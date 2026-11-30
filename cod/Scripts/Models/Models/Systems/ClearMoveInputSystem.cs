using Framework.Ecs.System;
using Framework.Ecs.Tick;
using Models.Models.VectorInput;

namespace Models.Systems
{
	public class ClearMoveInputSystem : System<VectorInputModel>
	{
		protected override void Tick(ITick tick)
		{
		}

		public ClearMoveInputSystem()
			: base(0)
		{
		}
	}
}
