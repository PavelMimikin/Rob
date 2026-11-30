using Framework.Ecs.System;
using Framework.Ecs.Tick;
using Models.Models.Emotion;

namespace Models.Systems
{
	public class FinishEmotionSystem : System<EmotionModel>
	{
		protected override void Tick(ITick tick)
		{
		}

		public FinishEmotionSystem()
			: base(0)
		{
		}
	}
}
