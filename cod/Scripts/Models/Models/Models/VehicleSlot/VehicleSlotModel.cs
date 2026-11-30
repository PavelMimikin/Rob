using System.Runtime.CompilerServices;
using Framework.Replication.Data.Primitive;

namespace Models.Models.VehicleSlot
{
	public class VehicleSlotModel<TVehicleSlotDescription, TVehicle>
	{
		[CompilerGenerated]
		private readonly TVehicleSlotDescription _003CDescription_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<TVehicle> _003CData_003Ek__BackingField;

		public TVehicleSlotDescription Description
		{
			[CompilerGenerated]
			get
			{
				return _003CDescription_003Ek__BackingField;
			}
		}

		public TVehicle Vehicle
		{
			get
			{
				return default(TVehicle);
			}
			set
			{
			}
		}

		public bool IsEmpty
		{
			get
			{
				return false;
			}
		}

		public IPrimitiveData<TVehicle> Data
		{
			[CompilerGenerated]
			get
			{
				return _003CData_003Ek__BackingField;
			}
		}

		public VehicleSlotModel(TVehicleSlotDescription description, IPrimitiveData<TVehicle> data)
		{
		}
	}
}
