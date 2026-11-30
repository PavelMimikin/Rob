using System.Runtime.CompilerServices;
using Framework.Replication.Data;
using Framework.Replication.Data.Primitive;
using Models.Models.LocationBounds;
using Models.References.Vehicle;

namespace Models.Data.Vehicle
{
	public class MapVehicleData : CompositeData
	{
		[CompilerGenerated]
		private readonly IPrimitiveData<int> _003CX_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<int> _003CZ_003Ek__BackingField;

		[CompilerGenerated]
		private readonly BattleEntityIdData _003CEntityId_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<VehicleTypeDescription> _003CVehicleSpawnedType_003Ek__BackingField;

		public IPrimitiveData<int> X
		{
			[CompilerGenerated]
			get
			{
				return _003CX_003Ek__BackingField;
			}
		}

		public IPrimitiveData<int> Z
		{
			[CompilerGenerated]
			get
			{
				return _003CZ_003Ek__BackingField;
			}
		}

		public BattleEntityIdData EntityId
		{
			[CompilerGenerated]
			get
			{
				return _003CEntityId_003Ek__BackingField;
			}
		}

		public IPrimitiveData<VehicleTypeDescription> VehicleSpawnedType
		{
			[CompilerGenerated]
			get
			{
				return _003CVehicleSpawnedType_003Ek__BackingField;
			}
		}

		public MapVehicleData(LocationBoundsModel locationBoundsModel)
		{
		}
	}
}
