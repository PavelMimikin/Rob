using System;
using System.Runtime.CompilerServices;
using System.Text;
using Models.Models.Realm;
using Models.References.ClanBattle;
using Models.References.Realm;

namespace Game.Global.Clan.Model;

public abstract record ProtectionContext(ClanBattleAuctionPeriodConfig ClanBattleAuctionPeriodConfig, ClanBattleTierDescription ClanBattleTier)
{
	public record ConquestObject(ClanConquestObjectTypeDescription Description) : ProtectionContext(null, null)
	{
		[CompilerGenerated]
		protected override Type EqualityContract
		{
			[CompilerGenerated]
			get
			{
				return null;
			}
		}

		public ClanConquestObjectTypeDescription Description { get; set; }

		public override int GetBetMinAmount(RealmVersion realmVersion)
		{
			return 0;
		}

		[CompilerGenerated]
		public override string ToString()
		{
			return null;
		}

		[CompilerGenerated]
		protected override bool PrintMembers(StringBuilder builder)
		{
			return false;
		}

		[CompilerGenerated]
		public virtual bool Equals(ConquestObject? other)
		{
			return false;
		}

		[CompilerGenerated]
		protected ConquestObject(ConquestObject original)
			: base(null, null)
		{
		}

		[CompilerGenerated]
		public void Deconstruct(out ClanConquestObjectTypeDescription Description)
		{
			Description = null;
		}
	}

	public record Sector(SectorDescription Description) : ProtectionContext(null, null)
	{
		[CompilerGenerated]
		protected override Type EqualityContract
		{
			[CompilerGenerated]
			get
			{
				return null;
			}
		}

		public SectorDescription Description { get; set; }

		public override int GetBetMinAmount(RealmVersion realmVersion)
		{
			return 0;
		}

		[CompilerGenerated]
		public override string ToString()
		{
			return null;
		}

		[CompilerGenerated]
		protected override bool PrintMembers(StringBuilder builder)
		{
			return false;
		}

		[CompilerGenerated]
		public virtual bool Equals(Sector? other)
		{
			return false;
		}

		[CompilerGenerated]
		protected Sector(Sector original)
			: base(null, null)
		{
		}

		[CompilerGenerated]
		public void Deconstruct(out SectorDescription Description)
		{
			Description = null;
		}
	}

	[CompilerGenerated]
	protected virtual Type EqualityContract
	{
		[CompilerGenerated]
		get
		{
			return null;
		}
	}

	public ClanBattleAuctionPeriodConfig ClanBattleAuctionPeriodConfig { get; set; }

	public ClanBattleTierDescription ClanBattleTier { get; set; }

	public abstract int GetBetMinAmount(RealmVersion realmVersion);

	[CompilerGenerated]
	public override string ToString()
	{
		return null;
	}

	[CompilerGenerated]
	protected virtual bool PrintMembers(StringBuilder builder)
	{
		return false;
	}

	[CompilerGenerated]
	public virtual bool Equals(ProtectionContext? other)
	{
		return false;
	}

	[CompilerGenerated]
	protected ProtectionContext(ProtectionContext original)
	{
	}

	[CompilerGenerated]
	public void Deconstruct(out ClanBattleAuctionPeriodConfig ClanBattleAuctionPeriodConfig, out ClanBattleTierDescription ClanBattleTier)
	{
		ClanBattleAuctionPeriodConfig = null;
		ClanBattleTier = null;
	}
}
