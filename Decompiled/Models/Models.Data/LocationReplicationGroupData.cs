using System;
using Framework.Replication.Data;
using Framework.Replication.Data.Dictionary;
using Framework.Replication.Data.Primitive;
using Models.References;
using Models.References.Location;
using Models.References.LocationReplicationGroup;

namespace Models.Data;

public class LocationReplicationGroupData : CompositeData
{
	public LocationReplicationGroupDescription Description { get; }

	public DictionaryData<int, LootNodeData> LootNodeStates { get; }

	public DictionaryData<int, IPrimitiveData<bool>> StaticLootObjectStates { get; }

	public DictionaryData<int, RandomLootObjectData> RandomLootObjectStates { get; }

	public DictionaryData<int, PointOfInterestData> PointOfInterestStates { get; }

	public LocationReplicationGroupData(LocationReplicationGroupDescription description, ComputedLocationDescription computedLocation, BattleModeDescription battleMode)
	{
	}

	private DictionaryData<int, TValue> AddGroupStates<TValue>(string name, int count, Func<int, TValue> build) where TValue : IData
	{
		return null;
	}
}
