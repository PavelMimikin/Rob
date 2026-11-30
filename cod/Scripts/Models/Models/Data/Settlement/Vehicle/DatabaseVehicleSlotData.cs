using System.Runtime.CompilerServices;
using Framework.Replication.Data;
using Framework.Replication.Data.Primitive;
using Framework.Replication.Enum;
using Framework.Replication.EnumItem;
using Models.Data.Vehicle;

namespace Models.Data.Settlement.Vehicle
{
	public abstract class DatabaseVehicleSlotData<T> : CompositeData where T : class, IEnumItem
	{
		[CompilerGenerated]
		private readonly IPrimitiveData<bool> _003CIsVehicleSpawned_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<T> _003CDescription_003Ek__BackingField;

		[CompilerGenerated]
		private readonly VehicleTrunkData _003CTrunkData_003Ek__BackingField;

		[CompilerGenerated]
		private readonly BreachEntityData _003CTrunkBreachData_003Ek__BackingField;

		public IPrimitiveData<bool> IsVehicleSpawned
		{
			[CompilerGenerated]
			get
			{
				return _003CIsVehicleSpawned_003Ek__BackingField;
			}
		}

		public IPrimitiveData<T> Description
		{
			[CompilerGenerated]
			get
			{
				return _003CDescription_003Ek__BackingField;
			}
		}

		public VehicleTrunkData TrunkData
		{
			[CompilerGenerated]
			get
			{
				return _003CTrunkData_003Ek__BackingField;
			}
		}

		public BreachEntityData TrunkBreachData
		{
			[CompilerGenerated]
			get
			{
				return _003CTrunkBreachData_003Ek__BackingField;
			}
		}

		protected DatabaseVehicleSlotData(ReadOnlyEnum<T> @enum)
		{
		}
	}
}
