using Framework.Ecs.System;
using Framework.Ecs.Tick;
using Models.Models.BlindedState;

namespace Models.Systems
{
	public class GrenadeBlindEffectOnCharacterSystem : System<BlindedStateModel>
	{
		protected override void Tick(ITick tick)
		{
		}

		public GrenadeBlindEffectOnCharacterSystem()
			: base(0)
		{
		}
	}
}
