using System;
using System.Runtime.CompilerServices;
using Framework.Replication.Data;
using Framework.Replication.Data.Dictionary;
using Framework.Replication.Data.Primitive;
using Models.References;
using Models.References.Location;
using Models.References.LocationReplicationGroup;

namespace Models.Data
{
	public class LocationReplicationGroupData : CompositeData
	{
		[CompilerGenerated]
		private readonly LocationReplicationGroupDescription _003CDescription_003Ek__BackingField;

		[CompilerGenerated]
		private readonly DictionaryData<int, LootNodeData> _003CLootNodeStates_003Ek__BackingField;

		[CompilerGenerated]
		private readonly DictionaryData<int, IPrimitiveData<bool>> _003CStaticLootObjectStates_003Ek__BackingField;

		[CompilerGenerated]
		private readonly DictionaryData<int, RandomLootObjectData> _003CRandomLootObjectStates_003Ek__BackingField;

		[CompilerGenerated]
		private readonly DictionaryData<int, PointOfInterestData> _003CPointOfInterestStates_003Ek__BackingField;

		public LocationReplicationGroupDescription Description
		{
			[CompilerGenerated]
			get
			{
				return _003CDescription_003Ek__BackingField;
			}
		}

		public DictionaryData<int, LootNodeData> LootNodeStates
		{
			[CompilerGenerated]
			get
			{
				return _003CLootNodeStates_003Ek__BackingField;
			}
		}

		public DictionaryData<int, IPrimitiveData<bool>> StaticLootObjectStates
		{
			[CompilerGenerated]
			get
			{
				return _003CStaticLootObjectStates_003Ek__BackingField;
			}
		}

		public DictionaryData<int, RandomLootObjectData> RandomLootObjectStates
		{
			[CompilerGenerated]
			get
			{
				return _003CRandomLootObjectStates_003Ek__BackingField;
			}
		}

		public DictionaryData<int, PointOfInterestData> PointOfInterestStates
		{
			[CompilerGenerated]
			get
			{
				return _003CPointOfInterestStates_003Ek__BackingField;
			}
		}

		public LocationReplicationGroupData(LocationReplicationGroupDescription description, ComputedLocationDescription computedLocation, BattleModeDescription battleMode)
		{
		}

		private DictionaryData<int, TValue> AddGroupStates<TValue>(string name, int count, Func<int, TValue> build) where TValue : IData
		{
			return null;
		}
	}
}
