using System;
using UnityEngine;

namespace Tripolygon.UModelerX.Runtime
{
	[Serializable]
	public struct AABB2D
	{
		[SerializeField]
		private Vector2Long min;

		[SerializeField]
		private Vector2Long max;

		[SerializeField]
		private bool collected;

		public Vector2Long Min
		{
			get
			{
				return default(Vector2Long);
			}
		}

		public Vector2Long Max
		{
			get
			{
				return default(Vector2Long);
			}
		}

		public bool Collected
		{
			get
			{
				return false;
			}
		}

		public float radius
		{
			get
			{
				return 0f;
			}
		}

		public AABB2D(Vector2Long inMin, Vector2Long inMax)
		{
			min = default(Vector2Long);
			max = default(Vector2Long);
			collected = false;
		}

		public AABB2D Clone()
		{
			return default(AABB2D);
		}

		public void Reset()
		{
		}

		public void Add(Vector2Long v)
		{
		}

		public void Add(AABB2D AABB2D)
		{
		}

		public bool Contains(Vector2Long point, float space = 0f)
		{
			return false;
		}

		public bool Contains(AABB2D AABB2D)
		{
			return false;
		}

		public bool IsIntersectRect(AABB2D AABB2D)
		{
			return false;
		}

		public AABB2D Expand(Vector2Long v)
		{
			return default(AABB2D);
		}

		public Vector2Long GetCenter()
		{
			return default(Vector2Long);
		}

		public Vector2Long GetSize()
		{
			return default(Vector2Long);
		}
	}
}
