using AK.Wwise;
using Models.Models.MeleeAttack;
using UnityEngine;

namespace Game.Battle.Entities.BattleCharacter.MeleeAttack
{
	public class MeleeAttackSoundUpdater : LODUpdater
	{
		private readonly MeleeAttackModel _meleeAttackModel;

		private readonly AnimationStateAssistant _assistant;

		private readonly GameObject _soundEmitter;

		private readonly Event _meleeAttackSound;

		public MeleeAttackSoundUpdater(MeleeAttackModel meleeAttackModel, AnimationStateAssistant assistant, GameObject soundEmitter, Event meleeAttackSound)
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
