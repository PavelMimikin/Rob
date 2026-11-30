using Framework.Core.Now;
using Game.Battle.ContactType;
using Models.Models.BreakeColliderModel;
using Models.Models.MeleeAttack;
using UnityEngine;

namespace Game.Battle.Entities.BattleCharacter.MeleeAttack
{
	public class CharacterMeleeAttackHitSoundUpdater : LODUpdater
	{
		private readonly SurfaceTypeViewDescriptions _surfaceTypeViewDescriptions;

		private readonly MeleeAttackModel _meleeAttack;

		private readonly BreakColliderModel _breakColliderModel;

		private readonly IBattleEntitiesModel _battleEntitiesModel;

		private readonly GameObject _soundEmitter;

		private readonly INow _now;

		private long _lastTs;

		public CharacterMeleeAttackHitSoundUpdater(SurfaceTypeViewDescriptions surfaceTypeViewDescriptions, MeleeAttackModel meleeAttack, BreakColliderModel breakColliderModel, IBattleEntitiesModel battleEntitiesModel, GameObject soundEmitter, INow now)
		{
		}

		protected override void InnerUpdate()
		{
		}

		protected override void InnerStart()
		{
		}

		protected override void InnerStop()
		{
		}
	}
}
