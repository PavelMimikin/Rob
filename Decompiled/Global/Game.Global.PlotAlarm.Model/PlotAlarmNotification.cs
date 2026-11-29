using System;
using System.Runtime.CompilerServices;
using System.Text;
using Models.References;
using Models.References.Clan;
using Models.References.Realm;

namespace Game.Global.PlotAlarm.Model;

public abstract record PlotAlarmNotification(long Ts, long PublicId, int Priory)
{
	public record User(long Ts, long PublicId, string UserName) : PlotAlarmNotification(0L, 0L, 0)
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

		public string UserName { get; set; }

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
		public virtual bool Equals(User? other)
		{
			return false;
		}

		[CompilerGenerated]
		protected User(User original)
			: base(0L, 0L, 0)
		{
		}

		[CompilerGenerated]
		public void Deconstruct(out long Ts, out long PublicId, out string UserName)
		{
			Ts = default;
			PublicId = default;
			UserName = null;
		}
	}

	public record UserWithSettlement(long Ts, long PublicId, ClanRankDescription ClanRank, string UserName, SectorDescription Sector, SettlementDescription Settlement) : PlotAlarmNotification(0L, 0L, 0)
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

		public ClanRankDescription ClanRank { get; set; }

		public string UserName { get; set; }

		public SectorDescription Sector { get; set; }

		public SettlementDescription Settlement { get; set; }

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
		public virtual bool Equals(UserWithSettlement? other)
		{
			return false;
		}

		[CompilerGenerated]
		protected UserWithSettlement(UserWithSettlement original)
			: base(0L, 0L, 0)
		{
		}

		[CompilerGenerated]
		public void Deconstruct(out long Ts, out long PublicId, out ClanRankDescription ClanRank, out string UserName, out SectorDescription Sector, out SettlementDescription Settlement)
		{
			Ts = default;
			PublicId = default;
			ClanRank = null;
			UserName = null;
			Sector = null;
			Settlement = null;
		}
	}

	public record Self(long Ts, long PublicId) : PlotAlarmNotification(0L, 0L, 0)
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
		public virtual bool Equals(Self? other)
		{
			return false;
		}

		[CompilerGenerated]
		protected Self(Self original)
			: base(0L, 0L, 0)
		{
		}

		[CompilerGenerated]
		public void Deconstruct(out long Ts, out long PublicId)
		{
			Ts = default;
			PublicId = default;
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

	public long Ts { get; set; }

	public long PublicId { get; set; }

	public int Priory { get; set; }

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
	public virtual bool Equals(PlotAlarmNotification? other)
	{
		return false;
	}

	[CompilerGenerated]
	protected PlotAlarmNotification(PlotAlarmNotification original)
	{
	}

	[CompilerGenerated]
	public void Deconstruct(out long Ts, out long PublicId, out int Priory)
	{
		Ts = default;
		PublicId = default;
		Priory = default;
	}
}
