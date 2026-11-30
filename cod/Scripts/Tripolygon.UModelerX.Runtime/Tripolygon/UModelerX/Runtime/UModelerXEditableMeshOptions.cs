using System;

namespace Tripolygon.UModelerX.Runtime
{
	[Serializable]
	public struct UModelerXEditableMeshOptions
	{
		public static int OptionCount;

		public bool RecalculateTangents;

		public bool SaveInSceneFolder;

		public bool ColliderMode;

		public byte AutoHotspotChannel;

		public int AutoGenerateSmoothNormalToUVChannel;

		public byte AutoGenerateSmoothNormalVectorType;

		public float angleError;

		public float areaError;

		public float hardAngle;

		public float packMargin;

		public bool IsAutoGenerateSmoothNormalToUVChannelEnabled(int uvChannel)
		{
			return false;
		}

		public void SetAutoGenerateSmoothNormalToUVChannelEnabled(int uvChannel, bool enabled)
		{
		}

		public int GetAutoGenerateSmoothNormalUVChannel()
		{
			return 0;
		}
	}
}
