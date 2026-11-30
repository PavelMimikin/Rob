using System;
using UnityEngine;

namespace Utils.TriggerZones
{
	public struct TriggerZonesEntityData
	{
		public Action<int, Collider> OnTriggerEnterCallback;

		public Action<int, Collider> OnTriggerExitCallback;

		public Collider Collider;

		public Transform Transform;

		public Vector3 LastPosition;

		public Quaternion LastOrientation;

		public int RegularGridId;

		public int DynamicGroupId;

		public bool WasLogNonFiniteBounds;
	}
}
