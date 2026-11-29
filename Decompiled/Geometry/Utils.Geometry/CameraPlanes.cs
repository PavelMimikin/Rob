using System.Runtime.CompilerServices;
using Unity.Collections;
using Unity.Jobs;
using UnityEngine;

namespace Utils.Geometry;

public class CameraPlanes
{
	private readonly Plane[] _planesCache;

	public NativeArray<Plane> Planes
	{
		[CompilerGenerated]
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return field;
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
