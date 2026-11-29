using System;

namespace Tripolygon.UModelerX.Runtime;

[Serializable]
public struct EdBuildVersion
{
	public string ModifierGUID = null;

	public int PosVersion = 0;

	public int ColorVersion = 0;

	public int UVVersion = 0;

	public int BoneWeightVersion = 0;

	public int IndexVersion = 0;

	public bool OptimizedTopology = false;

	public int TransformVersion = 0;

	public EdBuildVersion(string ModifierGUID, int StartVersion)
	{
	}

	public EdBuildVersion(EdBuildVersion sourceVersion)
	{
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
		return default;
	}

	public EdBuildVersion ResetVersion(EdBuildHint hint)
	{
		return default;
	}

	public EdBuildVersion(string version)
	{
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
