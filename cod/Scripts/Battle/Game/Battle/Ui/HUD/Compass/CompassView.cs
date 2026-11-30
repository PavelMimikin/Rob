using System;
using UnityEngine;

namespace Game.Battle.Ui.HUD.Compass
{
	public class CompassView : MonoBehaviour
	{
		[Serializable]
		public class Azimuth
		{
			[field: SerializeField]
			public float Yaw { get; private set; }

			[field: SerializeField]
			public CompassMarkerView Marker { get; private set; }
		}

		[field: SerializeField]
		public RectTransform ContainerLow { get; private set; }

		[field: SerializeField]
		public RectTransform ContainerHigh { get; private set; }

		[field: SerializeField]
		public AnimationCurve AzimuthAlphaCurve { get; private set; }

		[field: SerializeField]
		public AnimationCurve MarkerAlphaCurve { get; private set; }

		[field: SerializeField]
		public AnimationCurve MarkerScaleBySqrDistanceCurve { get; private set; }

		[field: SerializeField]
		public Azimuth[] Azimuths { get; private set; }

		[field: SerializeField]
		public CompassArrowView LeftArrow { get; private set; }

		[field: SerializeField]
		public CompassArrowView RightArrow { get; private set; }

		[field: SerializeField]
		public float LeftArrowThreshold { get; private set; }

		[field: SerializeField]
		public float RightArrowThreshold { get; private set; }

		public float ContainerWidth { get; private set; }

		private void Awake()
		{
		}
	}
}
