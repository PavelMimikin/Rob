using System.Runtime.CompilerServices;
using Framework.Replication.Data;
using Framework.Replication.Data.Primitive;
using Models.References.VigilantNpc;

namespace Models.Data
{
	public class VigilantNpcData : CompositeData
	{
		[CompilerGenerated]
		private readonly IPrimitiveData<VigilantNpcStateDescription> _003CState_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<int> _003CProgress_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<long> _003CCallTs_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<bool> _003CCashWithdrawalEventToggle_003Ek__BackingField;

		public IPrimitiveData<VigilantNpcStateDescription> State
		{
			[CompilerGenerated]
			get
			{
				return _003CState_003Ek__BackingField;
			}
		}

		public IPrimitiveData<int> Progress
		{
			[CompilerGenerated]
			get
			{
				return _003CProgress_003Ek__BackingField;
			}
		}

		public IPrimitiveData<long> CallTs
		{
			[CompilerGenerated]
			get
			{
				return _003CCallTs_003Ek__BackingField;
			}
		}

		public IPrimitiveData<bool> CashWithdrawalEventToggle
		{
			[CompilerGenerated]
			get
			{
				return _003CCashWithdrawalEventToggle_003Ek__BackingField;
			}
		}

		public VigilantNpcData(LocationVigilantNpcDescription vigilantNpcDescription)
		{
		}
	}
}
