using UnityEngine;

namespace Game.Rendering.SDFEffects
{
	public class EmitterRuntimeData
	{
		public struct MotionData
		{
			public Transform RelativeTransform;

			public Vector3 LocalCenter;

			public Vector3 LastPosition;

			public int LastUpdatedFrame;

			public float EmissionIntensity;
		}

		public MotionData OwnerMotion;

		public MotionData[] Spheres;

		public MotionData[] Capsules;

		public MotionData[] Cylinders;

		public MotionData[] Boxes;

		public EmitterRuntimeData(Vector3 lastPosition)
		{
		}
	}
}
