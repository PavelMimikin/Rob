using System;

namespace Tripolygon.UModelerX.Runtime
{
	[Flags]
	public enum UModelerXFlags
	{
		None = 0,
		IsPrefabAsset = 1,
		IsPrefabInstance = 2,
		IsRegularPrefab = 4,
		IsAnyPrefab = 8
	}
}
