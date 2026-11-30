using System;
using System.Collections.Generic;
using UnityEngine;

namespace Tripolygon.UModelerX.Runtime
{
	[Serializable]
	public struct AABB
	{
		[SerializeField]
		private Vector3 min;

		[SerializeField]
		private Vector3 max;

		[SerializeField]
		private bool collected;

		public Vector3 Min
		{
			get
			{
				//IL_0002: Unknown result type (might be due to invalid IL or missing references)
				//IL_0008: Unknown result type (might be due to invalid IL or missing references)
				return default(Vector3);
			}
		}

		public Vector3 Max
		{
			get
			{
				//IL_0002: Unknown result type (might be due to invalid IL or missing references)
				//IL_0008: Unknown result type (might be due to invalid IL or missing references)
				return default(Vector3);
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

		public AABB(Vector3 inMin, Vector3 inMax)
		{
			//IL_0003: Unknown result type (might be due to invalid IL or missing references)
			//IL_0009: Unknown result type (might be due to invalid IL or missing references)
			//IL_000a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0012: Unknown result type (might be due to invalid IL or missing references)
			//IL_0018: Unknown result type (might be due to invalid IL or missing references)
			//IL_0019: Unknown result type (might be due to invalid IL or missing references)
			min = default(Vector3);
			max = default(Vector3);
			collected = false;
		}

		public AABB Clone()
		{
			return default(AABB);
		}

		public void Reset()
		{
		}

		public void Add(Vector3 v)
		{
		}

		public void Add(AABB aabb)
		{
		}

		public bool Contains(Vector3 point, float space = 0f)
		{
			return false;
		}

		public bool Contains2D(Vector3 point, float space = 0f)
		{
			return false;
		}

		public bool Contains(AABB aabb)
		{
			return false;
		}

		public bool IsIntersectBox(AABB aabb)
		{
			return false;
		}

		public bool IsIntersectBox2D(AABB aabb)
		{
			return false;
		}

		public AABB Expand(Vector3 v)
		{
			return default(AABB);
		}

		public Vector3 GetCenter()
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			return default(Vector3);
		}

		public Vector3 GetSize()
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			return default(Vector3);
		}

		public List<Vector3> GetMajorPoints()
		{
			return null;
		}

		public bool Rayhit(Ray ray, out float t)
		{
			t = default(float);
			return false;
		}
	}
}
