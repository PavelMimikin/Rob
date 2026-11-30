using System;
using UnityEngine;

namespace Tripolygon.UModelerX.Runtime
{
	[Serializable]
	public struct UMXCurveMeshUVData
	{
		[SerializeField]
		public Vector2 shift;

		[SerializeField]
		public float rotation;

		[SerializeField]
		public Vector2 scale;

		[SerializeField]
		public Vector2[] curveUV;

		public UMXCurveMeshUVData(Vector2[] newUV)
		{
			//IL_0003: Unknown result type (might be due to invalid IL or missing references)
			//IL_0009: Unknown result type (might be due to invalid IL or missing references)
			//IL_000a: Unknown result type (might be due to invalid IL or missing references)
			//IL_001d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0023: Unknown result type (might be due to invalid IL or missing references)
			//IL_0024: Unknown result type (might be due to invalid IL or missing references)
			shift = default(Vector2);
			rotation = 0f;
			scale = default(Vector2);
			curveUV = null;
		}

		public UMXCurveMeshUVData(UMXCurveMeshUVData newData)
		{
			//IL_0003: Unknown result type (might be due to invalid IL or missing references)
			//IL_0009: Unknown result type (might be due to invalid IL or missing references)
			//IL_000a: Unknown result type (might be due to invalid IL or missing references)
			//IL_001d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0023: Unknown result type (might be due to invalid IL or missing references)
			//IL_0024: Unknown result type (might be due to invalid IL or missing references)
			shift = default(Vector2);
			rotation = 0f;
			scale = default(Vector2);
			curveUV = null;
		}

		public void Reset()
		{
		}
	}
}
