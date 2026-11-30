using System.Runtime.CompilerServices;
using Unity.Collections;
using Unity.Jobs;
using UnityEngine;

namespace Utils.Geometry
{
	public class CameraPlanes
	{
		private readonly Plane[] _planesCache;

		[CompilerGenerated]
		private readonly NativeArray<Plane> _003CPlanes_003Ek__BackingField;

		public NativeArray<Plane> Planes
		{
			[CompilerGenerated]
			get
			{
				//IL_0001: Unknown result type (might be due to invalid IL or missing references)
				return _003CPlanes_003Ek__BackingField;
			}
		}

		public void Update(Camera camera)
		{
		}

		public void Dispose(JobHandle jobHandle)
		{
		}

		public void Dispose()
		{
		}
	}
}
