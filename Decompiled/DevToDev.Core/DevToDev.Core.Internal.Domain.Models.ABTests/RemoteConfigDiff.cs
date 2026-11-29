using System.Collections.Generic;

namespace DevToDev.Core.Internal.Domain.Models.ABTests;

internal sealed class RemoteConfigDiff
{
	public HashSet<string> UpdatedKeys { get; }

	public HashSet<string> DeletedKeys { get; }

	public void Add(RemoteConfigDiff diff)
	{
	}
}
