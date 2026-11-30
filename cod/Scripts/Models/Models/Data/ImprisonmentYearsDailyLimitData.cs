using System.Runtime.CompilerServices;
using Framework.Replication.Data;
using Framework.Replication.Data.Primitive;

namespace Models.Data
{
	public class ImprisonmentYearsDailyLimitData : CompositeData
	{
		[CompilerGenerated]
		private readonly IPrimitiveData<long> _003CTs_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<int> _003CAmount_003Ek__BackingField;

		public IPrimitiveData<long> Ts
		{
			[CompilerGenerated]
			get
			{
				return _003CTs_003Ek__BackingField;
			}
		}

		public IPrimitiveData<int> Amount
		{
			[CompilerGenerated]
			get
			{
				return _003CAmount_003Ek__BackingField;
			}
		}
	}
}
