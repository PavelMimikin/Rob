namespace Models.References
{
	public static class SerializationDescription
	{
		public const int MTU = 1400;

		public const int PrivateIdLength = 36;

		public const int IpAddressLength = 45;

		public const int MaxCargoCumulativePoints = 100;

		public const int MaxCargoCount = 60;

		public const int MaxGrenadeCount = 40;

		public static readonly int MaxStoragesCount;

		public static readonly int MaxPlotContainerCount;

		public static readonly int MaxPlotKinematicObjectsControllersCount;

		public static readonly int MaxCargoOpenWorkbenchSlotsCount;

		public static readonly int MaxSettlementCashCount;

		public static readonly int MaxRaidIdLength;

		public const long PublicIdMaxValue = 17179869184L;

		public const int MaxHealth = 1000;

		public const int GuidBytesLength = 16;

		public const int MaxDamageAmount = 1000;

		public const int BattleRoomLength = 128;

		public const int PartyIdLength = 128;

		public const int HostLength = 128;

		public const int TokenLength = 64;

		public const int PortMaxValue = 65535;

		public const int ReplicateDataMaxLength = int.MaxValue;

		public const int BattleSlotVersionMaxValue = int.MaxValue;

		public const int ReasonMaxLength = 500;

		public const int RequestIdMaxValue = int.MaxValue;

		public const int ClanIdLength = 36;

		private const int VehicleWheelSpringLengthQuantizeBits = 7;

		public const int VehicleWheelSpringLengthQuantizeRange = 127;

		private const int VehicleWheelSlipRatioQuantizeBits = 7;

		public const int VehicleWheelSlipRatioQuantizeRange = 127;

		private const int VehicleWheelSlipAngleQuantizeBits = 7;

		public const int VehicleWheelSlipAngleQuantizeRange = 127;

		private const int BreakableColliderHitLocalPositionQuantizeBits = 7;

		public const int BreakableColliderHitLocalPositionQuantizeRange = 127;

		private const int BreakableColliderHitLocalDirectionQuantizeBits = 7;

		public const int BreakableColliderHitLocalDirectionQuantizeRange = 127;

		public const int VehicleDirtLevelQuantizeRange = 127;

		private const int AnimatorNativeMotionTimeValueQuantizeBits = 7;

		public const int AnimatorNativeMotionTimeValueQuantizeRange = 127;

		public const int ClanBattleBetMaxValue = int.MaxValue;

		public const int DatasetIdLength = 255;

		public const int DatasetDataKeyLength = 255;

		public static readonly int MaxCarUpgradeSlotsCount;

		public static readonly int MaxDetentionPoints;

		public static readonly int MaxItemAmountNotified;

		public const int EOSProductUserIdLength = 32;

		public const int EOSJWTLength = 8192;

		public const int EOSClientBaseUrlLength = 1024;

		public const int EOSRoomTokenLength = 4096;

		public const int EOSClientViolationTypeMaxValue = 31;

		public const int EOSAntiCheatMessageLength = 512;

		public const int SettlementDatabaseIdLength = 36;

		public static int MaxPlotCount
		{
			get
			{
				return 0;
			}
		}

		public static int MaxPlotCarTrunksCount
		{
			get
			{
				return 0;
			}
		}

		public static int MaxPlotHelicopterTrunksCount
		{
			get
			{
				return 0;
			}
		}

		public static int MaxPlotBuildingDefenseBlocksCount
		{
			get
			{
				return 0;
			}
		}

		public static int MaxBuilderLootCount
		{
			get
			{
				return 0;
			}
		}

		public static int MaxPlotFurnitureLootCount
		{
			get
			{
				return 0;
			}
		}

		public static int MaxPlotCryptoWorkbenchCount
		{
			get
			{
				return 0;
			}
		}

		public static int RealmMaxClansCount
		{
			get
			{
				return 0;
			}
		}

		public static int MaxSlotsCount
		{
			get
			{
				return 0;
			}
		}

		public static int ClanBattlePeriodMax
		{
			get
			{
				return 0;
			}
		}
	}
}
