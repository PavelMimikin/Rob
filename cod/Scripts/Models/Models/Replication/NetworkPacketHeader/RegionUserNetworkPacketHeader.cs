namespace Models.Replication.NetworkPacketHeader
{
	public static class RegionUserNetworkPacketHeader
	{
		public const byte Whole = 0;

		public const byte Diff = 1;

		public const byte Notification = 2;

		public const byte DelayedResponse = 3;

		public const byte ClanSearchResult = 4;

		public const byte MaxValue = 4;
	}
}
