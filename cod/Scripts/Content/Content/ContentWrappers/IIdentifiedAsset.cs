namespace Content.ContentWrappers
{
	public interface IIdentifiedAsset
	{
		string Id { get; }

		string SubAsset { get; }
	}
}
