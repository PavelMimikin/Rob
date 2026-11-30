using System.Runtime.CompilerServices;
using Framework.Replication.Data;
using Framework.Replication.Data.Primitive;
using Models.References.Transaction;

namespace Models.Data.Transaction
{
	public class TransactionData : CompositeData
	{
		[CompilerGenerated]
		private readonly IPrimitiveData<TransactionTierDescription> _003CTier_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<long> _003CTs_003Ek__BackingField;

		public IPrimitiveData<TransactionTierDescription> Tier
		{
			[CompilerGenerated]
			get
			{
				return _003CTier_003Ek__BackingField;
			}
		}

		public IPrimitiveData<long> Ts
		{
			[CompilerGenerated]
			get
			{
				return _003CTs_003Ek__BackingField;
			}
		}
	}
}
