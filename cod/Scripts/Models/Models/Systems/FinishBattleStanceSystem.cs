using Framework.Ecs.System;
using Framework.Ecs.Tick;
using Models.Models.BattleStance;

namespace Models.Systems
{
	public class FinishBattleStanceSystem : System<BattleStanceModel>
	{
		protected override void Tick(ITick tick)
		{
		}

		public FinishBattleStanceSystem()
			: base(0)
		{
		}
	}
}
