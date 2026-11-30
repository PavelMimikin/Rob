using Content.ContentWrappers;
using UnityEngine;

namespace Game.Battle.Entities.BattleCharacter.SoundHandling.Views
{
	[RequireComponent(typeof(Animator))]
	public class HandcuffEventView : MonoBehaviour, IComponentContent
	{
		public bool IsHandcuffEvent { get; private set; }

		private void StartHandcuffEvent()
		{
		}

		public void Reset()
		{
		}

		void IComponentContent.ResetOnDisposeContent()
		{
		}
	}
}
