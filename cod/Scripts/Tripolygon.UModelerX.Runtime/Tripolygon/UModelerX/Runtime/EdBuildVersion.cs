using System;

namespace Tripolygon.UModelerX.Runtime
{
	[Serializable]
	public struct EdBuildVersion
	{
		public string ModifierGUID;

		public int PosVersion;

		public int ColorVersion;

		public int UVVersion;

		public int BoneWeightVersion;

		public int IndexVersion;

		public bool OptimizedTopology;

		public int TransformVersion;

		public EdBuildVersion(string ModifierGUID, int StartVersion)
		{
			this.ModifierGUID = null;
			PosVersion = 0;
			ColorVersion = 0;
			UVVersion = 0;
			BoneWeightVersion = 0;
			IndexVersion = 0;
			OptimizedTopology = false;
			TransformVersion = 0;
		}

		public EdBuildVersion(EdBuildVersion sourceVersion)
		{
			ModifierGUID = null;
			PosVersion = 0;
			ColorVersion = 0;
			UVVersion = 0;
			BoneWeightVersion = 0;
			IndexVersion = 0;
			OptimizedTopology = false;
			TransformVersion = 0;
		}

		public bool BuildCheck(EdBuildVersion newVersion, ref EdBuildHint hint)
		{
			return false;
		}

		public void UpdateVersionPartial(EdBuildVersion updateVersion, EdBuildHint partial)
		{
		}

		public EdBuildVersion RefreshVersion(EdBuildHint hint)
		{
			return default(EdBuildVersion);
		}

		public EdBuildVersion ResetVersion(EdBuildHint hint)
		{
			return default(EdBuildVersion);
		}

		public EdBuildVersion(string version)
		{
			ModifierGUID = null;
			PosVersion = 0;
			ColorVersion = 0;
			UVVersion = 0;
			BoneWeightVersion = 0;
			IndexVersion = 0;
			OptimizedTopology = false;
			TransformVersion = 0;
		}

		public void FromString(string version)
		{
		}

		public static bool operator ==(EdBuildVersion a, EdBuildVersion b)
		{
			return false;
		}

		public static bool operator !=(EdBuildVersion a, EdBuildVersion b)
		{
			return false;
		}

		public override string ToString()
		{
			return null;
		}

		public override bool Equals(object obj)
		{
			return false;
		}

		public override int GetHashCode()
		{
			return 0;
		}
	}
}
