using UnityEngine;

namespace Game.Battle.AnimationStateSync
{
	public class AnimationStateSyncSender : MonoBehaviour
	{
		private struct Data
		{
			public float NormalizedTime;

			public float Duration;

			public int FrameIndex;

			public int TopMostLayerIndex;
		}

		public enum Layer
		{
			Layer0 = 0,
			Layer1 = 1,
			Layer2 = 2,
			Layer3 = 3
		}

		private readonly Data[] _data;

		public void SetNormalizedTime(Layer layer, float nt, int layerIndex, int frameIndex, float duration)
		{
		}

		public bool TryGetNormalizedTime(Layer layer, int frameIndex, out float normalizedTime, out float duration)
		{
			normalizedTime = default(float);
			duration = default(float);
			return false;
		}
	}
}
