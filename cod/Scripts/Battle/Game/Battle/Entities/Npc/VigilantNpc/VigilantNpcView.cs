using System;
using Game.Battle.Entities.Player.BattleAssistance;
using UnityEngine;

namespace Game.Battle.Entities.Npc.VigilantNpc
{
	[Serializable]
	public class VigilantNpcView
	{
		[SerializeField]
		private Animator _animator;

		private static readonly int HandsUp;

		private static readonly int HandsUpFinish;

		private static readonly int Call;

		private static readonly int ResetCall;

		private static readonly int Alert;

		private static readonly int Idle;

		private static readonly int HandsUpIdle;

		private static readonly int Death;

		private static readonly int IdleLoopAnimation;

		private static readonly int CallAnimation;

		private static readonly int AlertIdleAnimation;

		[field: SerializeField]
		public GameObject SoundEmitter { get; private set; }

		[field: SerializeField]
		public BattleAssistanceTargetView BattleAssistanceView { get; private set; }

		public void SetHandsUp()
		{
		}

		public void SetHandsUpFinish()
		{
		}

		public void SetCall()
		{
		}

		public void SetResetCall()
		{
		}

		public void SetAlert()
		{
		}

		public void SetIdle()
		{
		}

		public void SetIdleImmediately()
		{
		}

		public void SetHandsUpIdleImmediately()
		{
		}

		public void SetCallImmediately()
		{
		}

		public void SetAlertImmediately()
		{
		}

		public void SetDead()
		{
		}

		public void SetDeadImmediately()
		{
		}

		private void ResetTriggers()
		{
		}
	}
}
