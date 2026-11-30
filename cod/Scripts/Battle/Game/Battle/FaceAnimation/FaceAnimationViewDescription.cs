using System;
using System.Collections.Generic;
using UnityEngine;

namespace Game.Battle.FaceAnimation
{
	public class FaceAnimationViewDescription : ScriptableObject
	{
		[Serializable]
		public struct Track
		{
			public string BlendShapeName;

			public AnimationCurve Curve;
		}

		public List<Track> Tracks;

		public float Duration;

		[Min(0.01f)]
		public float BodySpeed;
	}
}
