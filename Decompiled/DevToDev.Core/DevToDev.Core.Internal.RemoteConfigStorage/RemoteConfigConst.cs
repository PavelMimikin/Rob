namespace DevToDev.Core.Internal.RemoteConfigStorage;

internal struct RemoteConfigConst(bool _)
{
	public const string APref = "DTD_Active_";

	public const string DPref = "DTD_Default_";

	public const string New = "NewConfig";

	public const string Active = "ActiveConfig";

	public const string NewTestConfig = "NewTestConfig";

	public const string ActiveTestConfig = "ActiveTestConfig";

	public const string DeviceCounting = "DeviceCounting";

	public const string DevToDevRemotes = "devtodev_remotes";

	public readonly int ASize = 0;

	public readonly int DSize = 0;
}
