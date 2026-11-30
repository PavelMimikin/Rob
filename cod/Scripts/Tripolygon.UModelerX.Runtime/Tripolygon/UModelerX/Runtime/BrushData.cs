using System;
using Tripolygon.UModeler.Models;
using UnityEngine;

namespace Tripolygon.UModelerX.Runtime
{
	[Serializable]
	public class BrushData
	{
		public enum BrushSizeType
		{
			Pixel = 0,
			Distance = 1,
			DistanceCentimeter = 2
		}

		[Min(3f)]
		public BrushSizeType sizeType;

		public float brushRadiusDistance;

		public int brushRadiusPixel;

		[Range(0f, 1f)]
		public float brushStrength;

		public AnimationCurve fallOff;

		public BrushSizeType SizeType
		{
			get
			{
				return BrushSizeType.Pixel;
			}
			set
			{
			}
		}

		public float BrushRadiusDistance
		{
			get
			{
				return 0f;
			}
			set
			{
			}
		}

		public int BrushRadiusPixel
		{
			get
			{
				return 0;
			}
			set
			{
			}
		}

		[ValidationRange(0f, 1f)]
		public float BrushStrength
		{
			get
			{
				return 0f;
			}
			set
			{
			}
		}

		public AnimationCurve FallOff
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		public static float DistanceOnPixel(Vector3 pos0, Vector3 pos1)
		{
			return 0f;
		}

		public float GetBrushSize(Matrix4x4 matrix, Vector3 pickCenterPos)
		{
			return 0f;
		}

		public float GetBrushPixelSize(Camera camera, Vector3 pickCenterPos)
		{
			return 0f;
		}
	}
}
