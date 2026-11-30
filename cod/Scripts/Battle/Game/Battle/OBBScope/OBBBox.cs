using System;
using Models.MathUtils;
using UnityEngine;
using Utils.Builder.Scripts.Editor.Other;

namespace Game.Battle.OBBScope
{
	[Serializable]
	public class OBBBox
	{
		[SerializeField]
		public Vector3 Center;

		[SerializeField]
		public Vector3 Size;

		[SerializeField]
		public Vector3 Rotation;

		[SerializeField]
		public bool DisabledShots;

		[SerializeField]
		public bool DisabledGrenadeCollisions;

		[SerializeField]
		public SurfaceTypeValue SurfaceType;

		[SerializeField]
		public HitTypeValue HitType;

		public OBB ToGlobalObb(Transform transform)
		{
			return default(OBB);
		}

		public OBB ToLocalObb()
		{
			return default(OBB);
		}

		public ValueTuple<Vector3, Quaternion, Vector3> ToGlobal(Transform transform)
		{
			return default(ValueTuple<Vector3, Quaternion, Vector3>);
		}
	}
}
