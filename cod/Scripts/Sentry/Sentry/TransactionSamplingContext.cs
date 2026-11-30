using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace Sentry
{
	[NullableContext(1)]
	[Nullable(0)]
	public class TransactionSamplingContext
	{
		[CompilerGenerated]
		private readonly ITransactionContext _003CTransactionContext_003Ek__BackingField;

		[Nullable(new byte[] { 1, 1, 2 })]
		[CompilerGenerated]
		private readonly IReadOnlyDictionary<string, object> _003CCustomSamplingContext_003Ek__BackingField;

		public ITransactionContext TransactionContext
		{
			[CompilerGenerated]
			get
			{
				return _003CTransactionContext_003Ek__BackingField;
			}
		}

		[Nullable(new byte[] { 1, 1, 2 })]
		public IReadOnlyDictionary<string, object> CustomSamplingContext
		{
			[CompilerGenerated]
			get
			{
				return _003CCustomSamplingContext_003Ek__BackingField;
			}
		}

		public TransactionSamplingContext(ITransactionContext transactionContext, [Nullable(new byte[] { 1, 1, 2 })] IReadOnlyDictionary<string, object> customSamplingContext)
		{
		}
	}
}
