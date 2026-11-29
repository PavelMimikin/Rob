namespace DevToDev.Core.Internal.Domain.Entities;

internal sealed class LocationEntity
{
	public string Name { get; }

	public string Source { get; }

	public int? Difficulty { get; }

	public long StartTimestampInMilliseconds { get; }

	public LocationEntity(string name, string source, int? difficulty, long startTimestampInMilliseconds)
	{
	}
}
