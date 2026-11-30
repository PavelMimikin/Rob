using UnityEngine;

namespace Game.Battle.Entities.Grenade.Views
{
	public class GrenadePathView : MonoBehaviour
	{
		public LineRenderer lineRenderer;

		public int iterations;

		[Range(0f, 0.5f)]
		public float easingWidth;

		[SerializeField]
		[Range(0f, 1f)]
		private float easingIntensity;

		public float IntensityStep { get; private set; }

		public float RangeStep { get; private set; }

		private void OnValidate()
		{
		}
	}
}
