using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace DevToDev.Core.Internal.Domain.Models.ABTests
{
	internal sealed class RemoteConfigDiff
	{
		[CompilerGenerated]
		private readonly HashSet<string> _003CUpdatedKeys_003Ek__BackingField;

		[CompilerGenerated]
		private readonly HashSet<string> _003CDeletedKeys_003Ek__BackingField;

		public HashSet<string> UpdatedKeys
		{
			[CompilerGenerated]
			get
			{
				return _003CUpdatedKeys_003Ek__BackingField;
			}
		}

		public HashSet<string> DeletedKeys
		{
			[CompilerGenerated]
			get
			{
				return _003CDeletedKeys_003Ek__BackingField;
			}
		}

		public void Add(RemoteConfigDiff diff)
		{
		}
	}
}
