using UnityEngine;

namespace Game.Global.SoundEmit
{
	public class SoundEmitterView : MonoBehaviour
	{
		[SerializeField]
		private Transform _cachedTransform;

		[field: SerializeField]
		public GameObject CachedGameObject { get; private set; }

		public void SetPosition(Vector3 position)
		{
		}
	}
}
