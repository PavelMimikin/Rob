using System;
using UnityEngine;

namespace Game.Rendering
{
	[Serializable]
	public class ShadowsQualityPreset
	{
		public bool CastShadows;

		public ShadowResolutionExtended ShadowsResolution;

		public float ShadowDistance;

		[Range(1f, 4f)]
		public int ShadowCascadeCount;

		[Range(0f, 100f)]
		[SerializeField]
		private float _shadowCascadeSplit1;

		[Range(0f, 100f)]
		[SerializeField]
		private float _shadowCascadeSplit2;

		[Range(0f, 100f)]
		[SerializeField]
		private float _shadowCascadeSplit3;

		[Range(0f, 100f)]
		[SerializeField]
		private float _shadowCascadeLastBorder;

		public float ShadowCascadeSplit1
		{
			get
			{
				return 0f;
			}
			set
			{
			}
		}

		public float ShadowCascadeSplit2
		{
			get
			{
				return 0f;
			}
			set
			{
			}
		}

		public float ShadowCascadeSplit3
		{
			get
			{
				return 0f;
			}
			set
			{
			}
		}

		public float ShadowCascadeLastBorder
		{
			get
			{
				return 0f;
			}
			set
			{
			}
		}
	}
}
