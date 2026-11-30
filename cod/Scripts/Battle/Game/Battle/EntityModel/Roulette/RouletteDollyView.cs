using AK.Wwise;
using UnityEngine;

namespace Game.Battle.EntityModel.Roulette
{
	public class RouletteDollyView : MonoBehaviour
	{
		private static readonly int _playAnimation;

		[field: SerializeField]
		private Event SoundEvent { get; set; }

		[field: SerializeField]
		private GameObject SoundGameObject { get; set; }

		[field: SerializeField]
		private Animator Animation { get; set; }

		public void PostSound()
		{
		}

		public void Play()
		{
		}
	}
}
