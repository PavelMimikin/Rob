using UnityEngine;

namespace Game.Battle.LocationEffects
{
	public class LocationHitParticleView : MonoBehaviour
	{
		[SerializeField]
		public ParticleSystem Hit;

		[SerializeField]
		private GameObject _decal;

		public void ShowDecal(bool enable)
		{
		}
	}
}
