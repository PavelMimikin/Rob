using System.Runtime.CompilerServices;
using Framework.Replication.Data;
using Framework.Replication.Data.Primitive;

namespace Models.Data
{
	public class CopInfoData : CompositeData
	{
		[CompilerGenerated]
		private readonly IPrimitiveData<int> _003CArrestedBagTrigger_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<long> _003CChangeRoleCooldownEndTs_003Ek__BackingField;

		public IPrimitiveData<int> ArrestedBagTrigger
		{
			[CompilerGenerated]
			get
			{
				return _003CArrestedBagTrigger_003Ek__BackingField;
			}
		}

		public IPrimitiveData<long> ChangeRoleCooldownEndTs
		{
			[CompilerGenerated]
			get
			{
				return _003CChangeRoleCooldownEndTs_003Ek__BackingField;
			}
		}
	}
}
