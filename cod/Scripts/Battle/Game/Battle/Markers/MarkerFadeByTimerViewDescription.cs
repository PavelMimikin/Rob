using UnityEngine;

namespace Game.Battle.Markers
{
	public class MarkerFadeByTimerViewDescription : ScriptableObject
	{
		[SerializeField]
		public long FadeDelay;

		[SerializeField]
		[Range(0f, 1f)]
		private float _fadeMinAlpha;

		public float GetAlpha(long fadeDelay, long duration, long endTs, long time)
		{
			return 0f;
		}
	}
}
