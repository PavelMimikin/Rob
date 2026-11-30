using UnityEngine;

namespace Game.Battle.AnimationStateSync
{
	public class AnimationStateSyncReceiver : MonoBehaviour
	{
		[SerializeField]
		private AnimationStateSyncSender _sender;

		[field: SerializeField]
		public AnimationStateSyncSender.Layer Layer { get; private set; }

		public bool TryGetNormalizedTime(int frameIndex, out float normalizedTime, out float duration)
		{
			normalizedTime = default(float);
			duration = default(float);
			return false;
		}
	}
}
