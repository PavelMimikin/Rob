using AK.Wwise;
using UnityEngine;

namespace Game.Battle.Entities.BattleCharacter.SoundHandling.Views
{
	[RequireComponent(typeof(Animator))]
	public class SwimEventView : MonoBehaviour
	{
		[field: SerializeField]
		public GameObject SoundGameObject { get; private set; }

		[field: SerializeField]
		public Event SwimEvent { get; private set; }

		[field: SerializeField]
		public Event SwimForwardEvent { get; private set; }

		[field: SerializeField]
		public Event WaterDropEvent { get; private set; }

		private void Swim()
		{
		}

		private void SwimForward()
		{
		}

		private void WaterDrop()
		{
		}
	}
}
