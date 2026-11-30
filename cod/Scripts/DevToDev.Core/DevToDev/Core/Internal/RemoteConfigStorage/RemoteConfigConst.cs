namespace DevToDev.Core.Internal.RemoteConfigStorage
{
	internal struct RemoteConfigConst
	{
		public const string APref = "DTD_Active_";

		public const string DPref = "DTD_Default_";

		public const string New = "NewConfig";

		public const string Active = "ActiveConfig";

		public const string NewTestConfig = "NewTestConfig";

		public const string ActiveTestConfig = "ActiveTestConfig";

		public const string DeviceCounting = "DeviceCounting";

		public const string DevToDevRemotes = "devtodev_remotes";

		public readonly int ASize;

		public readonly int DSize;

		public RemoteConfigConst(bool _)
		{
			ASize = 0;
			DSize = 0;
		}
	}
}
