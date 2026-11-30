using Framework.Ecs.System;
using Framework.Ecs.Tick;
using Models.Models.BattleCharacter;
using Models.Models.Content;
using Models.Models.WorldEntities;
using Models.References.Character;

namespace Models.Systems
{
	public class SkeletonAnimationSystem : System<BattleCharacterModel>
	{
		private readonly WorldEntitiesModel _worldEntitiesModel;

		private readonly ContentCacheModel _contentCacheModel;

		private readonly SkeletonConfig _skeletonDescription;

		public SkeletonAnimationSystem(WorldEntitiesModel worldEntitiesModel, ContentCacheModel contentCacheModel, SkeletonConfig skeletonDescription)
			: base(0)
		{
		}

		protected override void Tick(ITick tick)
		{
		}
	}
}
