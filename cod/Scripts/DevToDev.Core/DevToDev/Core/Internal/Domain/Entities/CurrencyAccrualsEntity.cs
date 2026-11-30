using System.Collections.Generic;

namespace DevToDev.Core.Internal.Domain.Entities
{
	internal class CurrencyAccrualsEntity
	{
		public readonly long UserId;

		public readonly long UpdateSessionId;

		public readonly long UpdateTimestamp;

		public readonly IReadOnlyDictionary<string, IReadOnlyDictionary<string, long>> Bought;

		public readonly IReadOnlyDictionary<string, IReadOnlyDictionary<string, long>> Earned;

		public bool IsEmpty
		{
			get
			{
				return false;
			}
		}

		public CurrencyAccrualsEntity(long userid, long updateSessionId, long updateTimestamp, IReadOnlyDictionary<string, IReadOnlyDictionary<string, long>> bought, IReadOnlyDictionary<string, IReadOnlyDictionary<string, long>> earned)
		{
		}
	}
}
