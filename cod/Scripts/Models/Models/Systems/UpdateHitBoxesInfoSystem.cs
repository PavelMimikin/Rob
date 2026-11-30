using Framework.Ecs.System;
using Framework.Ecs.Tick;
using Models.HitBox.HitBoxesInfo;
using Models.Models.HitBoxes;

namespace Models.Systems
{
	public class UpdateHitBoxesInfoSystem : IUpdateSystem
	{
		private readonly HitBoxesInfoModel _hitBoxesInfoModel;

		public UpdateHitBoxesInfoSystem(HitBoxesModel hitBoxesModel)
		{
		}

		public void Update(ITick tick)
		{
		}
	}
}
