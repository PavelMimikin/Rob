using System;
using UnityEngine;

namespace Tripolygon.UModelerX.Runtime;

[Serializable]
public struct UMXCurveMeshUVData
{
	[SerializeField]
	public Vector2 shift = default;

	[SerializeField]
	public float rotation = 0f;

	[SerializeField]
	public Vector2 scale = default;

	[SerializeField]
	public Vector2[] curveUV = null;

	public UMXCurveMeshUVData(Vector2[] newUV)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
	}

	public UMXCurveMeshUVData(UMXCurveMeshUVData newData)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
	}

	public void Reset()
	{
	}
}
