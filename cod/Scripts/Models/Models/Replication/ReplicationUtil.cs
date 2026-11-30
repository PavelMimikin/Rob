using Models.References.Replication;

namespace Models.Replication
{
	public static class ReplicationUtil
	{
		public const float Epsilon = 1E-05f;

		public static readonly long MinTs;

		public static readonly long MaxTs;

		public const long MaxTickIndex = 536870911L;

		public const int MaxInputsCount = 15;

		public const int MaxEntitiesCount = 255;

		public const int MinEntityIndex = -1;

		public const int MaxEntityIndex = 1048574;

		public const int MinInputBufferTime = -512;

		public const int MaxInputBufferTime = 511;

		public const int MaxEntityBytesLength = 1023;

		public const int MaxDamageHits = 18;

		public const byte BattleNetworkPacketTypeMinValue = 0;

		public static readonly byte BattleNetworkPacketTypeMaxValue;

		public static readonly byte RealmInfoSourceMaxValue;

		public static int MaxInventoryTakeCommandsCount
		{
			get
			{
				return 0;
			}
		}

		public static int MaxMailClaimItemAttachmentCommandsCount
		{
			get
			{
				return 0;
			}
		}

		public static ReplicationGridLayer LootReplicationGridLayer
		{
			get
			{
				return ReplicationGridLayer.MidRangeDynamic;
			}
		}
	}
}
