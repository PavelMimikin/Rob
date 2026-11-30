using Framework.Ecs.System;
using Framework.Ecs.Tick;
using Models.Models.Input;

namespace Models.Systems
{
	public class ClearInputSystem : System<InputModel>
	{
		protected override void Tick(ITick tick)
		{
		}

		public ClearInputSystem()
			: base(0)
		{
		}
	}
}
