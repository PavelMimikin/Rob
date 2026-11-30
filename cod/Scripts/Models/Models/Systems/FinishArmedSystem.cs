using Framework.Ecs.System;
using Framework.Ecs.Tick;
using Models.Models.Armed;

namespace Models.Systems
{
	public class FinishArmedSystem : System<ArmedModel>
	{
		protected override void Tick(ITick tick)
		{
		}

		public FinishArmedSystem()
			: base(0)
		{
		}
	}
}
