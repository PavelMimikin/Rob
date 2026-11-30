using Content.ContentWrappers;
using UnityEngine;

namespace Game.Battle.Entities.BattleCharacter.SoundHandling.Views
{
	public class FootstepWhenTurningEventView : MonoBehaviour, IComponentContent
	{
		public bool IsStepWhenTurning { get; private set; }

		void IComponentContent.ResetOnDisposeContent()
		{
		}

		public void Reset()
		{
		}

		private void TurningFootstep()
		{
		}
	}
}
