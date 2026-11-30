using System;
using System.Runtime.CompilerServices;
using Models.References.Location;
using References.Attributes;

namespace Models.References.ClanBattle
{
	[BinarySerializable]
	public class ClanBattleConfig
	{
		[CompilerGenerated]
		private readonly Func<ClanBattleTierDescription> _003CSectorsClanBattleTierFunc_003Ek__BackingField;

		[CompilerGenerated]
		private readonly int _003CCaptureFlagMaxProgress_003Ek__BackingField;

		[CompilerGenerated]
		private readonly int _003CCaptureFlagTickProgressHeatAmount_003Ek__BackingField;

		[CompilerGenerated]
		private readonly int _003CCaptureFlagTickProgressChillAmount_003Ek__BackingField;

		[CompilerGenerated]
		private readonly long _003CClanBattleJoinCooldown_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Func<LocationDescription> _003CSectorClanBattleLocationFunc_003Ek__BackingField;

		public Func<ClanBattleTierDescription> SectorsClanBattleTierFunc
		{
			[CompilerGenerated]
			get
			{
				return _003CSectorsClanBattleTierFunc_003Ek__BackingField;
			}
		}

		public ClanBattleTierDescription SectorsClanBattleTier
		{
			get
			{
				return null;
			}
		}

		public int CaptureFlagMaxProgress
		{
			[CompilerGenerated]
			get
			{
				return _003CCaptureFlagMaxProgress_003Ek__BackingField;
			}
		}

		public int CaptureFlagTickProgressHeatAmount
		{
			[CompilerGenerated]
			get
			{
				return _003CCaptureFlagTickProgressHeatAmount_003Ek__BackingField;
			}
		}

		public int CaptureFlagTickProgressChillAmount
		{
			[CompilerGenerated]
			get
			{
				return _003CCaptureFlagTickProgressChillAmount_003Ek__BackingField;
			}
		}

		public long ClanBattleJoinCooldown
		{
			[CompilerGenerated]
			get
			{
				return _003CClanBattleJoinCooldown_003Ek__BackingField;
			}
		}

		public Func<LocationDescription> SectorClanBattleLocationFunc
		{
			[CompilerGenerated]
			get
			{
				return _003CSectorClanBattleLocationFunc_003Ek__BackingField;
			}
		}

		public LocationDescription SectorClanBattleLocation
		{
			get
			{
				return null;
			}
		}

		public ClanBattleConfig(Func<ClanBattleTierDescription> sectorsClanBattleTierFunc, int captureFlagMaxProgress, int captureFlagTickProgressHeatAmount, int captureFlagTickProgressChillAmount, long clanBattleJoinCooldown, Func<LocationDescription> sectorClanBattleLocationFunc)
		{
		}
	}
}
