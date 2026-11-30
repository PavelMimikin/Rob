using System.Runtime.CompilerServices;
using Framework.Replication.Data;
using Framework.Replication.Data.Primitive;

namespace Models.Data.Car
{
	public class CarTransmissionData : CompositeData
	{
		[CompilerGenerated]
		private readonly IPrimitiveData<int> _003CGear_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<bool> _003CGearShiftInProcess_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<long> _003CGearShiftOverTs_003Ek__BackingField;

		public IPrimitiveData<int> Gear
		{
			[CompilerGenerated]
			get
			{
				return _003CGear_003Ek__BackingField;
			}
		}

		public IPrimitiveData<bool> GearShiftInProcess
		{
			[CompilerGenerated]
			get
			{
				return _003CGearShiftInProcess_003Ek__BackingField;
			}
		}

		public IPrimitiveData<long> GearShiftOverTs
		{
			[CompilerGenerated]
			get
			{
				return _003CGearShiftOverTs_003Ek__BackingField;
			}
		}
	}
}
