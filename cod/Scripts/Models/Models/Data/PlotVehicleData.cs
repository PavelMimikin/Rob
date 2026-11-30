using System.Runtime.CompilerServices;
using Framework.Replication.Data;
using Framework.Replication.Data.Primitive;
using Framework.Replication.EnumItem;
using Models.Data.Settlement.Vehicle;

namespace Models.Data
{
	public abstract class PlotVehicleData<T> : CompositeData where T : class, IEnumItem
	{
		[CompilerGenerated]
		private readonly IPrimitiveData<bool> _003CIsVehicleSpawned_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<T> _003CDescription_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<bool> _003CIsTrunkOpened_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<bool> _003CIsTrunkEmpty_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<bool> _003CHasFreeCargoSlot_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<bool> _003CHasCargo_003Ek__BackingField;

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

		public IPrimitiveData<bool> IsTrunkOpened
		{
			[CompilerGenerated]
			get
			{
				return _003CIsTrunkOpened_003Ek__BackingField;
			}
		}

		public IPrimitiveData<bool> IsTrunkEmpty
		{
			[CompilerGenerated]
			get
			{
				return _003CIsTrunkEmpty_003Ek__BackingField;
			}
		}

		public IPrimitiveData<bool> HasFreeCargoSlot
		{
			[CompilerGenerated]
			get
			{
				return _003CHasFreeCargoSlot_003Ek__BackingField;
			}
		}

		public IPrimitiveData<bool> HasCargo
		{
			[CompilerGenerated]
			get
			{
				return _003CHasCargo_003Ek__BackingField;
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

		protected PlotVehicleData(DatabaseVehicleSlotData<T> data)
		{
		}
	}
}
