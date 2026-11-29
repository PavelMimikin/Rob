using System;
using System.Runtime.CompilerServices;
using System.Text;
using Models.References.ClanBattle;
using Models.References.Realm;

namespace Models.References.Clan;

public abstract record ClanLogValue(ClanLogTypeDescription Type, long Ts)
{
	public record AddCoins(long Ts, string UserName, long PublicId, ClanRankDescription ClanRank, int CoinsAmount) : ClanLogValue(null, 0L)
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

		public long PublicId { get; set; }

		public ClanRankDescription ClanRank { get; set; }

		public int CoinsAmount { get; set; }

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
		public virtual bool Equals(AddCoins? other)
		{
			return false;
		}

		[CompilerGenerated]
		protected AddCoins(AddCoins original)
			: base(null, 0L)
		{
		}

		[CompilerGenerated]
		public void Deconstruct(out long Ts, out string UserName, out long PublicId, out ClanRankDescription ClanRank, out int CoinsAmount)
		{
			Ts = default;
			UserName = null;
			PublicId = default;
			ClanRank = null;
			CoinsAmount = default;
		}
	}

	public record ClanJoin(long Ts, string UserName, long PublicId, ClanRankDescription ClanRank) : ClanLogValue(null, 0L)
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

		public long PublicId { get; set; }

		public ClanRankDescription ClanRank { get; set; }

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
		public virtual bool Equals(ClanJoin? other)
		{
			return false;
		}

		[CompilerGenerated]
		protected ClanJoin(ClanJoin original)
			: base(null, 0L)
		{
		}

		[CompilerGenerated]
		public void Deconstruct(out long Ts, out string UserName, out long PublicId, out ClanRankDescription ClanRank)
		{
			Ts = default;
			UserName = null;
			PublicId = default;
			ClanRank = null;
		}
	}

	public record ClanLeave(long Ts, string UserName, long PublicId, ClanRankDescription ClanRank) : ClanLogValue(null, 0L)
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

		public long PublicId { get; set; }

		public ClanRankDescription ClanRank { get; set; }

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
		public virtual bool Equals(ClanLeave? other)
		{
			return false;
		}

		[CompilerGenerated]
		protected ClanLeave(ClanLeave original)
			: base(null, 0L)
		{
		}

		[CompilerGenerated]
		public void Deconstruct(out long Ts, out string UserName, out long PublicId, out ClanRankDescription ClanRank)
		{
			Ts = default;
			UserName = null;
			PublicId = default;
			ClanRank = null;
		}
	}

	public record ClanKick(long Ts, string UserName, long PublicId, ClanRankDescription ClanRank) : ClanLogValue(null, 0L)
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

		public long PublicId { get; set; }

		public ClanRankDescription ClanRank { get; set; }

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
		public virtual bool Equals(ClanKick? other)
		{
			return false;
		}

		[CompilerGenerated]
		protected ClanKick(ClanKick original)
			: base(null, 0L)
		{
		}

		[CompilerGenerated]
		public void Deconstruct(out long Ts, out string UserName, out long PublicId, out ClanRankDescription ClanRank)
		{
			Ts = default;
			UserName = null;
			PublicId = default;
			ClanRank = null;
		}
	}

	public record ClanChangeRank(long Ts, string UserName, long PublicId, ClanRankDescription ClanRank) : ClanLogValue(null, 0L)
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

		public long PublicId { get; set; }

		public ClanRankDescription ClanRank { get; set; }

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
		public virtual bool Equals(ClanChangeRank? other)
		{
			return false;
		}

		[CompilerGenerated]
		protected ClanChangeRank(ClanChangeRank original)
			: base(null, 0L)
		{
		}

		[CompilerGenerated]
		public void Deconstruct(out long Ts, out string UserName, out long PublicId, out ClanRankDescription ClanRank)
		{
			Ts = default;
			UserName = null;
			PublicId = default;
			ClanRank = null;
		}
	}

	public record AddObjectBet(long Ts, string UserName, long PublicId, ClanRankDescription ClanRank, ClanConquestObjectTypeDescription ClanConquestObject, int CoinsAmount) : ClanLogValue(null, 0L)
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

		public long PublicId { get; set; }

		public ClanRankDescription ClanRank { get; set; }

		public ClanConquestObjectTypeDescription ClanConquestObject { get; set; }

		public int CoinsAmount { get; set; }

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
		public virtual bool Equals(AddObjectBet? other)
		{
			return false;
		}

		[CompilerGenerated]
		protected AddObjectBet(AddObjectBet original)
			: base(null, 0L)
		{
		}

		[CompilerGenerated]
		public void Deconstruct(out long Ts, out string UserName, out long PublicId, out ClanRankDescription ClanRank, out ClanConquestObjectTypeDescription ClanConquestObject, out int CoinsAmount)
		{
			Ts = default;
			UserName = null;
			PublicId = default;
			ClanRank = null;
			ClanConquestObject = null;
			CoinsAmount = default;
		}
	}

	public record RemoveObjectBet(long Ts, string UserName, long PublicId, ClanRankDescription ClanRank, ClanConquestObjectTypeDescription ClanConquestObject, int CoinsAmount) : ClanLogValue(null, 0L)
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

		public long PublicId { get; set; }

		public ClanRankDescription ClanRank { get; set; }

		public ClanConquestObjectTypeDescription ClanConquestObject { get; set; }

		public int CoinsAmount { get; set; }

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
		public virtual bool Equals(RemoveObjectBet? other)
		{
			return false;
		}

		[CompilerGenerated]
		protected RemoveObjectBet(RemoveObjectBet original)
			: base(null, 0L)
		{
		}

		[CompilerGenerated]
		public void Deconstruct(out long Ts, out string UserName, out long PublicId, out ClanRankDescription ClanRank, out ClanConquestObjectTypeDescription ClanConquestObject, out int CoinsAmount)
		{
			Ts = default;
			UserName = null;
			PublicId = default;
			ClanRank = null;
			ClanConquestObject = null;
			CoinsAmount = default;
		}
	}

	public record ObjectBetWin(long Ts, ClanConquestObjectTypeDescription ClanConquestObject) : ClanLogValue(null, 0L)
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

		public ClanConquestObjectTypeDescription ClanConquestObject { get; set; }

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
		public virtual bool Equals(ObjectBetWin? other)
		{
			return false;
		}

		[CompilerGenerated]
		protected ObjectBetWin(ObjectBetWin original)
			: base(null, 0L)
		{
		}

		[CompilerGenerated]
		public void Deconstruct(out long Ts, out ClanConquestObjectTypeDescription ClanConquestObject)
		{
			Ts = default;
			ClanConquestObject = null;
		}
	}

	public record ObjectBetLose(long Ts, ClanConquestObjectTypeDescription ClanConquestObject) : ClanLogValue(null, 0L)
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

		public ClanConquestObjectTypeDescription ClanConquestObject { get; set; }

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
		public virtual bool Equals(ObjectBetLose? other)
		{
			return false;
		}

		[CompilerGenerated]
		protected ObjectBetLose(ObjectBetLose original)
			: base(null, 0L)
		{
		}

		[CompilerGenerated]
		public void Deconstruct(out long Ts, out ClanConquestObjectTypeDescription ClanConquestObject)
		{
			Ts = default;
			ClanConquestObject = null;
		}
	}

	public record ObjectAppointmentWin(long Ts, ClanConquestObjectTypeDescription ClanConquestObject) : ClanLogValue(null, 0L)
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

		public ClanConquestObjectTypeDescription ClanConquestObject { get; set; }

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
		public virtual bool Equals(ObjectAppointmentWin? other)
		{
			return false;
		}

		[CompilerGenerated]
		protected ObjectAppointmentWin(ObjectAppointmentWin original)
			: base(null, 0L)
		{
		}

		[CompilerGenerated]
		public void Deconstruct(out long Ts, out ClanConquestObjectTypeDescription ClanConquestObject)
		{
			Ts = default;
			ClanConquestObject = null;
		}
	}

	public record ObjectAppointmentLose(long Ts, ClanConquestObjectTypeDescription ClanConquestObject) : ClanLogValue(null, 0L)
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

		public ClanConquestObjectTypeDescription ClanConquestObject { get; set; }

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
		public virtual bool Equals(ObjectAppointmentLose? other)
		{
			return false;
		}

		[CompilerGenerated]
		protected ObjectAppointmentLose(ObjectAppointmentLose original)
			: base(null, 0L)
		{
		}

		[CompilerGenerated]
		public void Deconstruct(out long Ts, out ClanConquestObjectTypeDescription ClanConquestObject)
		{
			Ts = default;
			ClanConquestObject = null;
		}
	}

	public record AddOwnedClanConquestObjectByAppointmentWin(long Ts, ClanConquestObjectTypeDescription ClanConquestObject) : ClanLogValue(null, 0L)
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

		public ClanConquestObjectTypeDescription ClanConquestObject { get; set; }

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
		public virtual bool Equals(AddOwnedClanConquestObjectByAppointmentWin? other)
		{
			return false;
		}

		[CompilerGenerated]
		protected AddOwnedClanConquestObjectByAppointmentWin(AddOwnedClanConquestObjectByAppointmentWin original)
			: base(null, 0L)
		{
		}

		[CompilerGenerated]
		public void Deconstruct(out long Ts, out ClanConquestObjectTypeDescription ClanConquestObject)
		{
			Ts = default;
			ClanConquestObject = null;
		}
	}

	public record RemoveOwnedClanConquestObjectByAppointmentLose(long Ts, ClanConquestObjectTypeDescription ClanConquestObject) : ClanLogValue(null, 0L)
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

		public ClanConquestObjectTypeDescription ClanConquestObject { get; set; }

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
		public virtual bool Equals(RemoveOwnedClanConquestObjectByAppointmentLose? other)
		{
			return false;
		}

		[CompilerGenerated]
		protected RemoveOwnedClanConquestObjectByAppointmentLose(RemoveOwnedClanConquestObjectByAppointmentLose original)
			: base(null, 0L)
		{
		}

		[CompilerGenerated]
		public void Deconstruct(out long Ts, out ClanConquestObjectTypeDescription ClanConquestObject)
		{
			Ts = default;
			ClanConquestObject = null;
		}
	}

	public record AddOwnedClanConquestObjectByBetWin(long Ts, ClanConquestObjectTypeDescription ClanConquestObject) : ClanLogValue(null, 0L)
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

		public ClanConquestObjectTypeDescription ClanConquestObject { get; set; }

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
		public virtual bool Equals(AddOwnedClanConquestObjectByBetWin? other)
		{
			return false;
		}

		[CompilerGenerated]
		protected AddOwnedClanConquestObjectByBetWin(AddOwnedClanConquestObjectByBetWin original)
			: base(null, 0L)
		{
		}

		[CompilerGenerated]
		public void Deconstruct(out long Ts, out ClanConquestObjectTypeDescription ClanConquestObject)
		{
			Ts = default;
			ClanConquestObject = null;
		}
	}

	public record AddSectorBet(long Ts, string UserName, long PublicId, ClanRankDescription ClanRank, SectorDescription ClanConquestSector, int CoinsAmount) : ClanLogValue(null, 0L)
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

		public long PublicId { get; set; }

		public ClanRankDescription ClanRank { get; set; }

		public SectorDescription ClanConquestSector { get; set; }

		public int CoinsAmount { get; set; }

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
		public virtual bool Equals(AddSectorBet? other)
		{
			return false;
		}

		[CompilerGenerated]
		protected AddSectorBet(AddSectorBet original)
			: base(null, 0L)
		{
		}

		[CompilerGenerated]
		public void Deconstruct(out long Ts, out string UserName, out long PublicId, out ClanRankDescription ClanRank, out SectorDescription ClanConquestSector, out int CoinsAmount)
		{
			Ts = default;
			UserName = null;
			PublicId = default;
			ClanRank = null;
			ClanConquestSector = null;
			CoinsAmount = default;
		}
	}

	public record RemoveSectorBet(long Ts, string UserName, long PublicId, ClanRankDescription ClanRank, SectorDescription ClanConquestSector, int CoinsAmount) : ClanLogValue(null, 0L)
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

		public long PublicId { get; set; }

		public ClanRankDescription ClanRank { get; set; }

		public SectorDescription ClanConquestSector { get; set; }

		public int CoinsAmount { get; set; }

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
		public virtual bool Equals(RemoveSectorBet? other)
		{
			return false;
		}

		[CompilerGenerated]
		protected RemoveSectorBet(RemoveSectorBet original)
			: base(null, 0L)
		{
		}

		[CompilerGenerated]
		public void Deconstruct(out long Ts, out string UserName, out long PublicId, out ClanRankDescription ClanRank, out SectorDescription ClanConquestSector, out int CoinsAmount)
		{
			Ts = default;
			UserName = null;
			PublicId = default;
			ClanRank = null;
			ClanConquestSector = null;
			CoinsAmount = default;
		}
	}

	public record SectorBetWin(long Ts, SectorDescription ClanConquestSector) : ClanLogValue(null, 0L)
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

		public SectorDescription ClanConquestSector { get; set; }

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
		public virtual bool Equals(SectorBetWin? other)
		{
			return false;
		}

		[CompilerGenerated]
		protected SectorBetWin(SectorBetWin original)
			: base(null, 0L)
		{
		}

		[CompilerGenerated]
		public void Deconstruct(out long Ts, out SectorDescription ClanConquestSector)
		{
			Ts = default;
			ClanConquestSector = null;
		}
	}

	public record SectorBetLose(long Ts, SectorDescription ClanConquestSector) : ClanLogValue(null, 0L)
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

		public SectorDescription ClanConquestSector { get; set; }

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
		public virtual bool Equals(SectorBetLose? other)
		{
			return false;
		}

		[CompilerGenerated]
		protected SectorBetLose(SectorBetLose original)
			: base(null, 0L)
		{
		}

		[CompilerGenerated]
		public void Deconstruct(out long Ts, out SectorDescription ClanConquestSector)
		{
			Ts = default;
			ClanConquestSector = null;
		}
	}

	public record SectorAppointmentWin(long Ts, SectorDescription ClanConquestSector) : ClanLogValue(null, 0L)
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

		public SectorDescription ClanConquestSector { get; set; }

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
		public virtual bool Equals(SectorAppointmentWin? other)
		{
			return false;
		}

		[CompilerGenerated]
		protected SectorAppointmentWin(SectorAppointmentWin original)
			: base(null, 0L)
		{
		}

		[CompilerGenerated]
		public void Deconstruct(out long Ts, out SectorDescription ClanConquestSector)
		{
			Ts = default;
			ClanConquestSector = null;
		}
	}

	public record SectorAppointmentLose(long Ts, SectorDescription ClanConquestSector) : ClanLogValue(null, 0L)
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

		public SectorDescription ClanConquestSector { get; set; }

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
		public virtual bool Equals(SectorAppointmentLose? other)
		{
			return false;
		}

		[CompilerGenerated]
		protected SectorAppointmentLose(SectorAppointmentLose original)
			: base(null, 0L)
		{
		}

		[CompilerGenerated]
		public void Deconstruct(out long Ts, out SectorDescription ClanConquestSector)
		{
			Ts = default;
			ClanConquestSector = null;
		}
	}

	public record AddOwnedClanConquestSectorByAppointmentWin(long Ts, SectorDescription ClanConquestSector) : ClanLogValue(null, 0L)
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

		public SectorDescription ClanConquestSector { get; set; }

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
		public virtual bool Equals(AddOwnedClanConquestSectorByAppointmentWin? other)
		{
			return false;
		}

		[CompilerGenerated]
		protected AddOwnedClanConquestSectorByAppointmentWin(AddOwnedClanConquestSectorByAppointmentWin original)
			: base(null, 0L)
		{
		}

		[CompilerGenerated]
		public void Deconstruct(out long Ts, out SectorDescription ClanConquestSector)
		{
			Ts = default;
			ClanConquestSector = null;
		}
	}

	public record RemoveOwnedClanConquestSectorByAppointmentLose(long Ts, SectorDescription ClanConquestSector) : ClanLogValue(null, 0L)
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

		public SectorDescription ClanConquestSector { get; set; }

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
		public virtual bool Equals(RemoveOwnedClanConquestSectorByAppointmentLose? other)
		{
			return false;
		}

		[CompilerGenerated]
		protected RemoveOwnedClanConquestSectorByAppointmentLose(RemoveOwnedClanConquestSectorByAppointmentLose original)
			: base(null, 0L)
		{
		}

		[CompilerGenerated]
		public void Deconstruct(out long Ts, out SectorDescription ClanConquestSector)
		{
			Ts = default;
			ClanConquestSector = null;
		}
	}

	public record AddOwnedClanConquestSectorByBetWin(long Ts, SectorDescription ClanConquestSector) : ClanLogValue(null, 0L)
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

		public SectorDescription ClanConquestSector { get; set; }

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
		public virtual bool Equals(AddOwnedClanConquestSectorByBetWin? other)
		{
			return false;
		}

		[CompilerGenerated]
		protected AddOwnedClanConquestSectorByBetWin(AddOwnedClanConquestSectorByBetWin original)
			: base(null, 0L)
		{
		}

		[CompilerGenerated]
		public void Deconstruct(out long Ts, out SectorDescription ClanConquestSector)
		{
			Ts = default;
			ClanConquestSector = null;
		}
	}

	public record MemberPlotAlarm(long Ts, string UserName, long PublicId, ClanRankDescription ClanRank, SectorDescription Sector, SettlementDescription Settlement) : ClanLogValue(null, 0L)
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

		public long PublicId { get; set; }

		public ClanRankDescription ClanRank { get; set; }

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
		public virtual bool Equals(MemberPlotAlarm? other)
		{
			return false;
		}

		[CompilerGenerated]
		protected MemberPlotAlarm(MemberPlotAlarm original)
			: base(null, 0L)
		{
		}

		[CompilerGenerated]
		public void Deconstruct(out long Ts, out string UserName, out long PublicId, out ClanRankDescription ClanRank, out SectorDescription Sector, out SettlementDescription Settlement)
		{
			Ts = default;
			UserName = null;
			PublicId = default;
			ClanRank = null;
			Sector = null;
			Settlement = null;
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

	public ClanLogTypeDescription Type { get; set; }

	public long Ts { get; set; }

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
	public virtual bool Equals(ClanLogValue? other)
	{
		return false;
	}

	[CompilerGenerated]
	protected ClanLogValue(ClanLogValue original)
	{
	}

	[CompilerGenerated]
	public void Deconstruct(out ClanLogTypeDescription Type, out long Ts)
	{
		Type = null;
		Ts = default;
	}
}
