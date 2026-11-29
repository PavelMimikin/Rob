using System.Collections.Generic;
using References.Attributes;

namespace Models.References.Location;

[BinarySerializable]
public class LocationEntersDescription
{
	public IReadOnlyList<LocationEnterGroupDescription> CommonEnterGroups { get; }

	public IReadOnlyList<OrientedPoint> RespawnEnters { get; }

	public IReadOnlyList<LocationEnterPoint> CenterEnters { get; }

	public IReadOnlyList<LocationEnterPoint> FirstTimeRealmBattleEnters { get; }

	public IReadOnlyList<LocationEnterGroupDescription> SettlersEnterGroups { get; }

	public IReadOnlyList<int[]> SpotsClosestBorderEnterGroupsIndexes { get; }

	public LocationEntersDescription(IReadOnlyList<LocationEnterGroupDescription> commonEnterGroups, IReadOnlyList<OrientedPoint> respawnEnters, IReadOnlyList<LocationEnterPoint> centerEnters, IReadOnlyList<LocationEnterPoint> firstTimeRealmBattleEnters, IReadOnlyList<LocationEnterGroupDescription> settlersEnterGroups, IReadOnlyList<int[]> spotsClosestBorderEnterGroupsIndexes)
	{
	}
}
