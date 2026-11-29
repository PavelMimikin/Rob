using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using Models.Models.Realm;
using Models.References;
using Models.References.Achievement;
using Models.References.Battle;
using Models.References.DetentionPoints;
using Models.References.GrandHeist;
using Models.References.Grenade;
using Models.References.HideObject;
using Models.References.Inventory;
using Models.References.Weapon;

namespace Models.ClientNotification;

public abstract record ClientNotification
{
	public record CriminalFled(long PublicId, string Name, string ClanTag) : ClientNotification(null)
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

		public long PublicId { get; set; }

		public string Name { get; set; }

		public string ClanTag { get; set; }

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
		public virtual bool Equals(CriminalFled? other)
		{
			return false;
		}

		[CompilerGenerated]
		protected CriminalFled(CriminalFled original)
			: base(null)
		{
		}

		[CompilerGenerated]
		public void Deconstruct(out long PublicId, out string Name, out string ClanTag)
		{
			PublicId = default;
			Name = null;
			ClanTag = null;
		}
	}

	public record CriminalNeutralized(long PublicId, string Name, string ClanTag) : ClientNotification(null)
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

		public long PublicId { get; set; }

		public string Name { get; set; }

		public string ClanTag { get; set; }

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
		public virtual bool Equals(CriminalNeutralized? other)
		{
			return false;
		}

		[CompilerGenerated]
		protected CriminalNeutralized(CriminalNeutralized original)
			: base(null)
		{
		}

		[CompilerGenerated]
		public void Deconstruct(out long PublicId, out string Name, out string ClanTag)
		{
			PublicId = default;
			Name = null;
			ClanTag = null;
		}
	}

	public record CriminalNeutralizeReward(long PublicId, string Name, string ClanTag) : ClientNotification(null)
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

		public long PublicId { get; set; }

		public string Name { get; set; }

		public string ClanTag { get; set; }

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
		public virtual bool Equals(CriminalNeutralizeReward? other)
		{
			return false;
		}

		[CompilerGenerated]
		protected CriminalNeutralizeReward(CriminalNeutralizeReward original)
			: base(null)
		{
		}

		[CompilerGenerated]
		public void Deconstruct(out long PublicId, out string Name, out string ClanTag)
		{
			PublicId = default;
			Name = null;
			ClanTag = null;
		}
	}

	public record StartHiding(LocationHideObjectDescription HideObject) : ClientNotification(null)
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

		public LocationHideObjectDescription HideObject { get; set; }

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
		public virtual bool Equals(StartHiding? other)
		{
			return false;
		}

		[CompilerGenerated]
		protected StartHiding(StartHiding original)
			: base(null)
		{
		}

		[CompilerGenerated]
		public void Deconstruct(out LocationHideObjectDescription HideObject)
		{
			HideObject = null;
		}
	}

	public record StopHiding(LocationHideObjectDescription HideObject) : ClientNotification(null)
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

		public LocationHideObjectDescription HideObject { get; set; }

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
		public virtual bool Equals(StopHiding? other)
		{
			return false;
		}

		[CompilerGenerated]
		protected StopHiding(StopHiding original)
			: base(null)
		{
		}

		[CompilerGenerated]
		public void Deconstruct(out LocationHideObjectDescription HideObject)
		{
			HideObject = null;
		}
	}

	public record LootInfo(IReadOnlyCollection<(InventoryItemDescription Item, int Amount, bool IsLost)> Items) : ClientNotification(null)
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

		public IReadOnlyCollection<(InventoryItemDescription Item, int Amount, bool IsLost)> Items { get; set; }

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
		public virtual bool Equals(LootInfo? other)
		{
			return false;
		}

		[CompilerGenerated]
		protected LootInfo(LootInfo original)
			: base(null)
		{
		}

		[CompilerGenerated]
		public void Deconstruct(out IReadOnlyCollection<(InventoryItemDescription Item, int Amount, bool IsLost)> Items)
		{
			Items = null;
		}
	}

	public record HideObjectChecked(bool IsEmpty) : ClientNotification(null)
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

		public bool IsEmpty { get; set; }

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
		public virtual bool Equals(HideObjectChecked? other)
		{
			return false;
		}

		[CompilerGenerated]
		protected HideObjectChecked(HideObjectChecked original)
			: base(null)
		{
		}

		[CompilerGenerated]
		public void Deconstruct(out bool IsEmpty)
		{
			IsEmpty = default;
		}
	}

	public record InventoryItemUsed(InventoryItemDescription Item, int Amount) : ClientNotification(null)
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

		public InventoryItemDescription Item { get; set; }

		public int Amount { get; set; }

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
		public virtual bool Equals(InventoryItemUsed? other)
		{
			return false;
		}

		[CompilerGenerated]
		protected InventoryItemUsed(InventoryItemUsed original)
			: base(null)
		{
		}

		[CompilerGenerated]
		public void Deconstruct(out InventoryItemDescription Item, out int Amount)
		{
			Item = null;
			Amount = default;
		}
	}

	public record NotEmptyHideObjectUsed() : ClientNotification(null)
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
		public virtual bool Equals(NotEmptyHideObjectUsed? other)
		{
			return false;
		}

		[CompilerGenerated]
		protected NotEmptyHideObjectUsed(NotEmptyHideObjectUsed original)
			: base(null)
		{
		}
	}

	public record PartyKicked() : ClientNotification(null)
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
		public virtual bool Equals(PartyKicked? other)
		{
			return false;
		}

		[CompilerGenerated]
		protected PartyKicked(PartyKicked original)
			: base(null)
		{
		}
	}

	public record RobberArrested(long PublicId, string RobberName, string RobberClanTag, bool IsWanted) : ClientNotification(null)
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

		public long PublicId { get; set; }

		public string RobberName { get; set; }

		public string RobberClanTag { get; set; }

		public bool IsWanted { get; set; }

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
		public virtual bool Equals(RobberArrested? other)
		{
			return false;
		}

		[CompilerGenerated]
		protected RobberArrested(RobberArrested original)
			: base(null)
		{
		}

		[CompilerGenerated]
		public void Deconstruct(out long PublicId, out string RobberName, out string RobberClanTag, out bool IsWanted)
		{
			PublicId = default;
			RobberName = null;
			RobberClanTag = null;
			IsWanted = default;
		}
	}

	public record VigilantNpcCall() : ClientNotification(null)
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
		public virtual bool Equals(VigilantNpcCall? other)
		{
			return false;
		}

		[CompilerGenerated]
		protected VigilantNpcCall(VigilantNpcCall original)
			: base(null)
		{
		}
	}

	public record PartySettlementLimit() : ClientNotification(null)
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
		public virtual bool Equals(PartySettlementLimit? other)
		{
			return false;
		}

		[CompilerGenerated]
		protected PartySettlementLimit(PartySettlementLimit original)
			: base(null)
		{
		}
	}

	public record PartyEnterError() : ClientNotification(null)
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
		public virtual bool Equals(PartyEnterError? other)
		{
			return false;
		}

		[CompilerGenerated]
		protected PartyEnterError(PartyEnterError original)
			: base(null)
		{
		}
	}

	public record FindBattleError() : ClientNotification(null)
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
		public virtual bool Equals(FindBattleError? other)
		{
			return false;
		}

		[CompilerGenerated]
		protected FindBattleError(FindBattleError original)
			: base(null)
		{
		}
	}

	public record FindClanBattleLimit() : ClientNotification(null)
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
		public virtual bool Equals(FindClanBattleLimit? other)
		{
			return false;
		}

		[CompilerGenerated]
		protected FindClanBattleLimit(FindClanBattleLimit original)
			: base(null)
		{
		}
	}

	public record JoinSettlementLimit() : ClientNotification(null)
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
		public virtual bool Equals(JoinSettlementLimit? other)
		{
			return false;
		}

		[CompilerGenerated]
		protected JoinSettlementLimit(JoinSettlementLimit original)
			: base(null)
		{
		}
	}

	public record ChangePlotAddressFullSettlementError() : ClientNotification(null)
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
		public virtual bool Equals(ChangePlotAddressFullSettlementError? other)
		{
			return false;
		}

		[CompilerGenerated]
		protected ChangePlotAddressFullSettlementError(ChangePlotAddressFullSettlementError original)
			: base(null)
		{
		}
	}

	public record ChangePlotAddressSlotOccupiedError() : ClientNotification(null)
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
		public virtual bool Equals(ChangePlotAddressSlotOccupiedError? other)
		{
			return false;
		}

		[CompilerGenerated]
		protected ChangePlotAddressSlotOccupiedError(ChangePlotAddressSlotOccupiedError original)
			: base(null)
		{
		}
	}

	public record TakeSettlementTax(long PublicId, string OwnerName, string OwnerClanTag) : ClientNotification(null)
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

		public long PublicId { get; set; }

		public string OwnerName { get; set; }

		public string OwnerClanTag { get; set; }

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
		public virtual bool Equals(TakeSettlementTax? other)
		{
			return false;
		}

		[CompilerGenerated]
		protected TakeSettlementTax(TakeSettlementTax original)
			: base(null)
		{
		}

		[CompilerGenerated]
		public void Deconstruct(out long PublicId, out string OwnerName, out string OwnerClanTag)
		{
			PublicId = default;
			OwnerName = null;
			OwnerClanTag = null;
		}
	}

	public record TakeConquestItemsCashReward(string ClanName) : ClientNotification(null)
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

		public string ClanName { get; set; }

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
		public virtual bool Equals(TakeConquestItemsCashReward? other)
		{
			return false;
		}

		[CompilerGenerated]
		protected TakeConquestItemsCashReward(TakeConquestItemsCashReward original)
			: base(null)
		{
		}

		[CompilerGenerated]
		public void Deconstruct(out string ClanName)
		{
			ClanName = null;
		}
	}

	public record ChargeCumulativeItems(InventoryItemDescription Item, int EarnedPoints, bool IsCharged) : ClientNotification(null)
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

		public InventoryItemDescription Item { get; set; }

		public int EarnedPoints { get; set; }

		public bool IsCharged { get; set; }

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
		public virtual bool Equals(ChargeCumulativeItems? other)
		{
			return false;
		}

		[CompilerGenerated]
		protected ChargeCumulativeItems(ChargeCumulativeItems original)
			: base(null)
		{
		}

		[CompilerGenerated]
		public void Deconstruct(out InventoryItemDescription Item, out int EarnedPoints, out bool IsCharged)
		{
			Item = null;
			EarnedPoints = default;
			IsCharged = default;
		}
	}

	public record KillLog(long TargetPublicId, bool TargetIsDangerous, string TargetName, string TargetClanTag, PlayerRoleDescription TargetRole, long ActorPublicId, bool ActorIsDangerous, string ActorName, string ActorClanTag, PlayerRoleDescription ActorRole, KillLogReasonDescription Reason, WeaponDescription Weapon, GrenadeDescription Grenade) : ClientNotification(null)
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

		public long TargetPublicId { get; set; }

		public bool TargetIsDangerous { get; set; }

		public string TargetName { get; set; }

		public string TargetClanTag { get; set; }

		public PlayerRoleDescription TargetRole { get; set; }

		public long ActorPublicId { get; set; }

		public bool ActorIsDangerous { get; set; }

		public string ActorName { get; set; }

		public string ActorClanTag { get; set; }

		public PlayerRoleDescription ActorRole { get; set; }

		public KillLogReasonDescription Reason { get; set; }

		public WeaponDescription Weapon { get; set; }

		public GrenadeDescription Grenade { get; set; }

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
		public virtual bool Equals(KillLog? other)
		{
			return false;
		}

		[CompilerGenerated]
		protected KillLog(KillLog original)
			: base(null)
		{
		}

		[CompilerGenerated]
		public void Deconstruct(out long TargetPublicId, out bool TargetIsDangerous, out string TargetName, out string TargetClanTag, out PlayerRoleDescription TargetRole, out long ActorPublicId, out bool ActorIsDangerous, out string ActorName, out string ActorClanTag, out PlayerRoleDescription ActorRole, out KillLogReasonDescription Reason, out WeaponDescription Weapon, out GrenadeDescription Grenade)
		{
			TargetPublicId = default;
			TargetIsDangerous = default;
			TargetName = null;
			TargetClanTag = null;
			TargetRole = null;
			ActorPublicId = default;
			ActorIsDangerous = default;
			ActorName = null;
			ActorClanTag = null;
			ActorRole = null;
			Reason = null;
			Weapon = null;
			Grenade = null;
		}
	}

	public record LocationPlotAlarm(long OwnerPublicId, string OwnerName) : ClientNotification(null)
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

		public long OwnerPublicId { get; set; }

		public string OwnerName { get; set; }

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
		public virtual bool Equals(LocationPlotAlarm? other)
		{
			return false;
		}

		[CompilerGenerated]
		protected LocationPlotAlarm(LocationPlotAlarm original)
			: base(null)
		{
		}

		[CompilerGenerated]
		public void Deconstruct(out long OwnerPublicId, out string OwnerName)
		{
			OwnerPublicId = default;
			OwnerName = null;
		}
	}

	public record PlotAlarm() : ClientNotification(null)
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
		public virtual bool Equals(PlotAlarm? other)
		{
			return false;
		}

		[CompilerGenerated]
		protected PlotAlarm(PlotAlarm original)
			: base(null)
		{
		}
	}

	public record JoinSectorCenterLimit() : ClientNotification(null)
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
		public virtual bool Equals(JoinSectorCenterLimit? other)
		{
			return false;
		}

		[CompilerGenerated]
		protected JoinSectorCenterLimit(JoinSectorCenterLimit original)
			: base(null)
		{
		}
	}

	public record PartySectorCenterLimit() : ClientNotification(null)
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
		public virtual bool Equals(PartySectorCenterLimit? other)
		{
			return false;
		}

		[CompilerGenerated]
		protected PartySectorCenterLimit(PartySectorCenterLimit original)
			: base(null)
		{
		}
	}

	public record CopSalaryLimitReached() : ClientNotification(null)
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
		public virtual bool Equals(CopSalaryLimitReached? other)
		{
			return false;
		}

		[CompilerGenerated]
		protected CopSalaryLimitReached(CopSalaryLimitReached original)
			: base(null)
		{
		}
	}

	public record GrandHeist(GrandHeistDescription GrandHeistDescription) : ClientNotification(null)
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

		public GrandHeistDescription GrandHeistDescription { get; set; }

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
		public virtual bool Equals(GrandHeist? other)
		{
			return false;
		}

		[CompilerGenerated]
		protected GrandHeist(GrandHeist original)
			: base(null)
		{
		}

		[CompilerGenerated]
		public void Deconstruct(out GrandHeistDescription GrandHeistDescription)
		{
			GrandHeistDescription = null;
		}
	}

	public record InventorySpaceIsOver() : ClientNotification(null)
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
		public virtual bool Equals(InventorySpaceIsOver? other)
		{
			return false;
		}

		[CompilerGenerated]
		protected InventorySpaceIsOver(InventorySpaceIsOver original)
			: base(null)
		{
		}
	}

	public record EvictionFailed() : ClientNotification(null)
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
		public virtual bool Equals(EvictionFailed? other)
		{
			return false;
		}

		[CompilerGenerated]
		protected EvictionFailed(EvictionFailed original)
			: base(null)
		{
		}
	}

	public record RouletteBigWin(long PublicId, string Name, string ClanTag, int Amount) : ClientNotification(null)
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

		public long PublicId { get; set; }

		public string Name { get; set; }

		public string ClanTag { get; set; }

		public int Amount { get; set; }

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
		public virtual bool Equals(RouletteBigWin? other)
		{
			return false;
		}

		[CompilerGenerated]
		protected RouletteBigWin(RouletteBigWin original)
			: base(null)
		{
		}

		[CompilerGenerated]
		public void Deconstruct(out long PublicId, out string Name, out string ClanTag, out int Amount)
		{
			PublicId = default;
			Name = null;
			ClanTag = null;
			Amount = default;
		}
	}

	public record RouletteWinningNumber(int RouletteEntityId, int WinningNumber) : ClientNotification(null)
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

		public int RouletteEntityId { get; set; }

		public int WinningNumber { get; set; }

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
		public virtual bool Equals(RouletteWinningNumber? other)
		{
			return false;
		}

		[CompilerGenerated]
		protected RouletteWinningNumber(RouletteWinningNumber original)
			: base(null)
		{
		}

		[CompilerGenerated]
		public void Deconstruct(out int RouletteEntityId, out int WinningNumber)
		{
			RouletteEntityId = default;
			WinningNumber = default;
		}
	}

	public record RouletteRoundResult(int RouletteEntityId, IReadOnlyCollection<(int CharacterEntityId, int Reward)> Winners) : ClientNotification(null)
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

		public int RouletteEntityId { get; set; }

		public IReadOnlyCollection<(int CharacterEntityId, int Reward)> Winners { get; set; }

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
		public virtual bool Equals(RouletteRoundResult? other)
		{
			return false;
		}

		[CompilerGenerated]
		protected RouletteRoundResult(RouletteRoundResult original)
			: base(null)
		{
		}

		[CompilerGenerated]
		public void Deconstruct(out int RouletteEntityId, out IReadOnlyCollection<(int CharacterEntityId, int Reward)> Winners)
		{
			RouletteEntityId = default;
			Winners = null;
		}
	}

	public record ConsumableItemEmptyResult() : ClientNotification(null)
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
		public virtual bool Equals(ConsumableItemEmptyResult? other)
		{
			return false;
		}

		[CompilerGenerated]
		protected ConsumableItemEmptyResult(ConsumableItemEmptyResult original)
			: base(null)
		{
		}
	}

	public record PointOfInterestEmpty() : ClientNotification(null)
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
		public virtual bool Equals(PointOfInterestEmpty? other)
		{
			return false;
		}

		[CompilerGenerated]
		protected PointOfInterestEmpty(PointOfInterestEmpty original)
			: base(null)
		{
		}
	}

	public record DetentionPointsIncreased(DetentionPointsActionTypeDescription ActionType) : ClientNotification(null)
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

		public DetentionPointsActionTypeDescription ActionType { get; set; }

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
		public virtual bool Equals(DetentionPointsIncreased? other)
		{
			return false;
		}

		[CompilerGenerated]
		protected DetentionPointsIncreased(DetentionPointsIncreased original)
			: base(null)
		{
		}

		[CompilerGenerated]
		public void Deconstruct(out DetentionPointsActionTypeDescription ActionType)
		{
			ActionType = null;
		}
	}

	public record AchievementUnlocked(AchievementDescription Achievement) : ClientNotification(null)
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

		public AchievementDescription Achievement { get; set; }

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
		public virtual bool Equals(AchievementUnlocked? other)
		{
			return false;
		}

		[CompilerGenerated]
		protected AchievementUnlocked(AchievementUnlocked original)
			: base(null)
		{
		}

		[CompilerGenerated]
		public void Deconstruct(out AchievementDescription Achievement)
		{
			Achievement = null;
		}
	}

	public record NewRealmCreated(int RealmId, int FirstWordIndex, int SecondWordIndex, long StartTs, RealmVersion RealmVersion) : ClientNotification(null)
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

		public int RealmId { get; set; }

		public int FirstWordIndex { get; set; }

		public int SecondWordIndex { get; set; }

		public long StartTs { get; set; }

		public RealmVersion RealmVersion { get; set; }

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
		public virtual bool Equals(NewRealmCreated? other)
		{
			return false;
		}

		[CompilerGenerated]
		protected NewRealmCreated(NewRealmCreated original)
			: base(null)
		{
		}

		[CompilerGenerated]
		public void Deconstruct(out int RealmId, out int FirstWordIndex, out int SecondWordIndex, out long StartTs, out RealmVersion RealmVersion)
		{
			RealmId = default;
			FirstWordIndex = default;
			SecondWordIndex = default;
			StartTs = default;
			RealmVersion = default;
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

	[CompilerGenerated]
	public override string ToString()
	{
		return null;
	}

	[CompilerGenerated]
	public virtual bool Equals(ClientNotification? other)
	{
		return false;
	}
}
