using AK.Wwise;
using Models.Models.BreakeColliderModel;
using UnityEngine;

namespace Game.Battle.Entities.BattleCharacter.MeleeAttack
{
	public class BreakColliderSoundUpdater : LODUpdater
	{
		private readonly BreakColliderModel _breakColliderModel;

		private readonly AnimationStateAssistant _assistant;

		private readonly GameObject _soundEmitter;

		private readonly Event _meleeAttackSound;

		public BreakColliderSoundUpdater(BreakColliderModel breakColliderModel, AnimationStateAssistant assistant, GameObject soundEmitter, Event meleeAttackSound)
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
