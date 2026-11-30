using System.Runtime.CompilerServices;
using Framework.Replication.Data;
using Framework.Replication.Data.Primitive;
using Framework.Replication.Data.ReferenceMap;
using Models.References.Builder;
using Models.References.Car;
using Models.References.Helicopter;
using Models.References.Location;

namespace Game.Global.PlayerPrefsFile
{
	public class PlayerPrefsPresentationData : CompositeData
	{
		[CompilerGenerated]
		private readonly ReferenceMapData<CarSlotDescription, IPrimitiveData<bool>> _003CPresentedCars_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ReferenceMapData<HelicopterSlotDescription, IPrimitiveData<bool>> _003CPresentedHelicopters_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ReferenceMapData<MainBuildingDescription, IPrimitiveData<bool>> _003CPresentedMainBuildings_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ReferenceMapData<OutbuildingDescription, IPrimitiveData<bool>> _003CPresentedOutbuildings_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ReferenceMapData<CompoundWallDescription, IPrimitiveData<bool>> _003CPresentedCompoundWalls_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ReferenceMapData<LocationDescription, IPrimitiveData<bool>> _003CPresentedLocations_003Ek__BackingField;

		public ReferenceMapData<CarSlotDescription, IPrimitiveData<bool>> PresentedCars
		{
			[CompilerGenerated]
			get
			{
				return _003CPresentedCars_003Ek__BackingField;
			}
		}

		public ReferenceMapData<HelicopterSlotDescription, IPrimitiveData<bool>> PresentedHelicopters
		{
			[CompilerGenerated]
			get
			{
				return _003CPresentedHelicopters_003Ek__BackingField;
			}
		}

		public ReferenceMapData<MainBuildingDescription, IPrimitiveData<bool>> PresentedMainBuildings
		{
			[CompilerGenerated]
			get
			{
				return _003CPresentedMainBuildings_003Ek__BackingField;
			}
		}

		public ReferenceMapData<OutbuildingDescription, IPrimitiveData<bool>> PresentedOutbuildings
		{
			[CompilerGenerated]
			get
			{
				return _003CPresentedOutbuildings_003Ek__BackingField;
			}
		}

		public ReferenceMapData<CompoundWallDescription, IPrimitiveData<bool>> PresentedCompoundWalls
		{
			[CompilerGenerated]
			get
			{
				return _003CPresentedCompoundWalls_003Ek__BackingField;
			}
		}

		public ReferenceMapData<LocationDescription, IPrimitiveData<bool>> PresentedLocations
		{
			[CompilerGenerated]
			get
			{
				return _003CPresentedLocations_003Ek__BackingField;
			}
		}
	}
}
