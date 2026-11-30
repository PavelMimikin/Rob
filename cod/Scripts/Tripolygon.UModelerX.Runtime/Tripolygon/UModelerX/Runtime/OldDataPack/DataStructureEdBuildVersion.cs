using System;

namespace Tripolygon.UModelerX.Runtime.OldDataPack
{
	[Serializable]
	public class DataStructureEdBuildVersion
	{
		public string ModifierGUID;

		public int PosVersion;

		public int ColorVersion;

		public int UVVersion;

		public int NormalVersion;

		public int IndexVersion;

		public int BoneWeightVersion;

		public void Deserialize(ref EdBuildVersion destVersion)
		{
		}
	}
}
