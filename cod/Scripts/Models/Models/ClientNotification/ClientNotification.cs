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

namespace Models.ClientNotification
{
	[System.Runtime.CompilerServices.NullableContext(1)]
	[System.Runtime.CompilerServices.Nullable(0)]
	public abstract class ClientNotification : IEquatable<ClientNotification>
	{
		[System.Runtime.CompilerServices.NullableContext(0)]
		public class CriminalFled : ClientNotification, IEquatable<CriminalFled>
		{
			[System.Runtime.CompilerServices.Nullable(1)]
			[CompilerGenerated]
			protected override Type EqualityContract
			{
				[System.Runtime.CompilerServices.NullableContext(1)]
				[CompilerGenerated]
				get
				{
					return null;
				}
			}

			public long PublicId { get; set; }

			public string Name { get; set; }

			public string ClanTag { get; set; }

			public CriminalFled(long PublicId, string Name, string ClanTag)
				: base(null)
			{
			}

			[System.Runtime.CompilerServices.NullableContext(1)]
			[CompilerGenerated]
			public override string ToString()
			{
				return null;
			}

			[System.Runtime.CompilerServices.NullableContext(1)]
			[CompilerGenerated]
			protected override bool PrintMembers(StringBuilder builder)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public static bool operator !=(CriminalFled left, CriminalFled right)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public static bool operator ==(CriminalFled left, CriminalFled right)
			{
				return false;
			}

			[CompilerGenerated]
			public override int GetHashCode()
			{
				return 0;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public override bool Equals(object obj)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public sealed override bool Equals(ClientNotification other)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public virtual bool Equals(CriminalFled other)
			{
				return false;
			}

			[CompilerGenerated]
			protected CriminalFled([System.Runtime.CompilerServices.Nullable(1)] CriminalFled original)
				: base(null)
			{
			}

			[CompilerGenerated]
			public void Deconstruct(out long PublicId, out string Name, out string ClanTag)
			{
				PublicId = default(long);
				Name = null;
				ClanTag = null;
			}
		}

		[System.Runtime.CompilerServices.NullableContext(0)]
		public class CriminalNeutralized : ClientNotification, IEquatable<CriminalNeutralized>
		{
			[System.Runtime.CompilerServices.Nullable(1)]
			[CompilerGenerated]
			protected override Type EqualityContract
			{
				[System.Runtime.CompilerServices.NullableContext(1)]
				[CompilerGenerated]
				get
				{
					return null;
				}
			}

			public long PublicId { get; set; }

			public string Name { get; set; }

			public string ClanTag { get; set; }

			public CriminalNeutralized(long PublicId, string Name, string ClanTag)
				: base(null)
			{
			}

			[System.Runtime.CompilerServices.NullableContext(1)]
			[CompilerGenerated]
			public override string ToString()
			{
				return null;
			}

			[System.Runtime.CompilerServices.NullableContext(1)]
			[CompilerGenerated]
			protected override bool PrintMembers(StringBuilder builder)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public static bool operator !=(CriminalNeutralized left, CriminalNeutralized right)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public static bool operator ==(CriminalNeutralized left, CriminalNeutralized right)
			{
				return false;
			}

			[CompilerGenerated]
			public override int GetHashCode()
			{
				return 0;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public override bool Equals(object obj)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public sealed override bool Equals(ClientNotification other)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public virtual bool Equals(CriminalNeutralized other)
			{
				return false;
			}

			[CompilerGenerated]
			protected CriminalNeutralized([System.Runtime.CompilerServices.Nullable(1)] CriminalNeutralized original)
				: base(null)
			{
			}

			[CompilerGenerated]
			public void Deconstruct(out long PublicId, out string Name, out string ClanTag)
			{
				PublicId = default(long);
				Name = null;
				ClanTag = null;
			}
		}

		[System.Runtime.CompilerServices.NullableContext(0)]
		public class CriminalNeutralizeReward : ClientNotification, IEquatable<CriminalNeutralizeReward>
		{
			[System.Runtime.CompilerServices.Nullable(1)]
			[CompilerGenerated]
			protected override Type EqualityContract
			{
				[System.Runtime.CompilerServices.NullableContext(1)]
				[CompilerGenerated]
				get
				{
					return null;
				}
			}

			public long PublicId { get; set; }

			public string Name { get; set; }

			public string ClanTag { get; set; }

			public CriminalNeutralizeReward(long PublicId, string Name, string ClanTag)
				: base(null)
			{
			}

			[System.Runtime.CompilerServices.NullableContext(1)]
			[CompilerGenerated]
			public override string ToString()
			{
				return null;
			}

			[System.Runtime.CompilerServices.NullableContext(1)]
			[CompilerGenerated]
			protected override bool PrintMembers(StringBuilder builder)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public static bool operator !=(CriminalNeutralizeReward left, CriminalNeutralizeReward right)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public static bool operator ==(CriminalNeutralizeReward left, CriminalNeutralizeReward right)
			{
				return false;
			}

			[CompilerGenerated]
			public override int GetHashCode()
			{
				return 0;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public override bool Equals(object obj)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public sealed override bool Equals(ClientNotification other)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public virtual bool Equals(CriminalNeutralizeReward other)
			{
				return false;
			}

			[CompilerGenerated]
			protected CriminalNeutralizeReward([System.Runtime.CompilerServices.Nullable(1)] CriminalNeutralizeReward original)
				: base(null)
			{
			}

			[CompilerGenerated]
			public void Deconstruct(out long PublicId, out string Name, out string ClanTag)
			{
				PublicId = default(long);
				Name = null;
				ClanTag = null;
			}
		}

		[System.Runtime.CompilerServices.NullableContext(0)]
		public class StartHiding : ClientNotification, IEquatable<StartHiding>
		{
			[System.Runtime.CompilerServices.Nullable(1)]
			[CompilerGenerated]
			protected override Type EqualityContract
			{
				[System.Runtime.CompilerServices.NullableContext(1)]
				[CompilerGenerated]
				get
				{
					return null;
				}
			}

			public LocationHideObjectDescription HideObject { get; set; }

			public StartHiding(LocationHideObjectDescription HideObject)
				: base(null)
			{
			}

			[System.Runtime.CompilerServices.NullableContext(1)]
			[CompilerGenerated]
			public override string ToString()
			{
				return null;
			}

			[System.Runtime.CompilerServices.NullableContext(1)]
			[CompilerGenerated]
			protected override bool PrintMembers(StringBuilder builder)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public static bool operator !=(StartHiding left, StartHiding right)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public static bool operator ==(StartHiding left, StartHiding right)
			{
				return false;
			}

			[CompilerGenerated]
			public override int GetHashCode()
			{
				return 0;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public override bool Equals(object obj)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public sealed override bool Equals(ClientNotification other)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public virtual bool Equals(StartHiding other)
			{
				return false;
			}

			[CompilerGenerated]
			protected StartHiding([System.Runtime.CompilerServices.Nullable(1)] StartHiding original)
				: base(null)
			{
			}

			[CompilerGenerated]
			public void Deconstruct(out LocationHideObjectDescription HideObject)
			{
				HideObject = null;
			}
		}

		[System.Runtime.CompilerServices.NullableContext(0)]
		public class StopHiding : ClientNotification, IEquatable<StopHiding>
		{
			[System.Runtime.CompilerServices.Nullable(1)]
			[CompilerGenerated]
			protected override Type EqualityContract
			{
				[System.Runtime.CompilerServices.NullableContext(1)]
				[CompilerGenerated]
				get
				{
					return null;
				}
			}

			public LocationHideObjectDescription HideObject { get; set; }

			public StopHiding(LocationHideObjectDescription HideObject)
				: base(null)
			{
			}

			[System.Runtime.CompilerServices.NullableContext(1)]
			[CompilerGenerated]
			public override string ToString()
			{
				return null;
			}

			[System.Runtime.CompilerServices.NullableContext(1)]
			[CompilerGenerated]
			protected override bool PrintMembers(StringBuilder builder)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public static bool operator !=(StopHiding left, StopHiding right)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public static bool operator ==(StopHiding left, StopHiding right)
			{
				return false;
			}

			[CompilerGenerated]
			public override int GetHashCode()
			{
				return 0;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public override bool Equals(object obj)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public sealed override bool Equals(ClientNotification other)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public virtual bool Equals(StopHiding other)
			{
				return false;
			}

			[CompilerGenerated]
			protected StopHiding([System.Runtime.CompilerServices.Nullable(1)] StopHiding original)
				: base(null)
			{
			}

			[CompilerGenerated]
			public void Deconstruct(out LocationHideObjectDescription HideObject)
			{
				HideObject = null;
			}
		}

		[System.Runtime.CompilerServices.NullableContext(0)]
		public class LootInfo : ClientNotification, IEquatable<LootInfo>
		{
			[System.Runtime.CompilerServices.Nullable(1)]
			[CompilerGenerated]
			protected override Type EqualityContract
			{
				[System.Runtime.CompilerServices.NullableContext(1)]
				[CompilerGenerated]
				get
				{
					return null;
				}
			}

			[TupleElementNames(new string[] { "Item", "Amount", "IsLost" })]
			[field: TupleElementNames(new string[] { "Item", "Amount", "IsLost" })]
			public IReadOnlyCollection<ValueTuple<InventoryItemDescription, int, bool>> Items
			{
				get; [param: TupleElementNames(new string[] { "Item", "Amount", "IsLost" })]
				set;
			}

			public LootInfo([TupleElementNames(new string[] { "Item", "Amount", "IsLost" })] IReadOnlyCollection<ValueTuple<InventoryItemDescription, int, bool>> Items)
				: base(null)
			{
			}

			[System.Runtime.CompilerServices.NullableContext(1)]
			[CompilerGenerated]
			public override string ToString()
			{
				return null;
			}

			[System.Runtime.CompilerServices.NullableContext(1)]
			[CompilerGenerated]
			protected override bool PrintMembers(StringBuilder builder)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public static bool operator !=(LootInfo left, LootInfo right)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public static bool operator ==(LootInfo left, LootInfo right)
			{
				return false;
			}

			[CompilerGenerated]
			public override int GetHashCode()
			{
				return 0;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public override bool Equals(object obj)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public sealed override bool Equals(ClientNotification other)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public virtual bool Equals(LootInfo other)
			{
				return false;
			}

			[CompilerGenerated]
			protected LootInfo([System.Runtime.CompilerServices.Nullable(1)] LootInfo original)
				: base(null)
			{
			}

			[CompilerGenerated]
			public void Deconstruct([TupleElementNames(new string[] { "Item", "Amount", "IsLost" })] out IReadOnlyCollection<ValueTuple<InventoryItemDescription, int, bool>> Items)
			{
				Items = null;
			}
		}

		[System.Runtime.CompilerServices.Nullable(0)]
		public class HideObjectChecked : ClientNotification, IEquatable<HideObjectChecked>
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

			public HideObjectChecked(bool IsEmpty)
				: base(null)
			{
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

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public static bool operator !=(HideObjectChecked left, HideObjectChecked right)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public static bool operator ==(HideObjectChecked left, HideObjectChecked right)
			{
				return false;
			}

			[CompilerGenerated]
			public override int GetHashCode()
			{
				return 0;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public override bool Equals(object obj)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public sealed override bool Equals(ClientNotification other)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public virtual bool Equals(HideObjectChecked other)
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
				IsEmpty = default(bool);
			}
		}

		[System.Runtime.CompilerServices.NullableContext(0)]
		public class InventoryItemUsed : ClientNotification, IEquatable<InventoryItemUsed>
		{
			[System.Runtime.CompilerServices.Nullable(1)]
			[CompilerGenerated]
			protected override Type EqualityContract
			{
				[System.Runtime.CompilerServices.NullableContext(1)]
				[CompilerGenerated]
				get
				{
					return null;
				}
			}

			public InventoryItemDescription Item { get; set; }

			public int Amount { get; set; }

			public InventoryItemUsed(InventoryItemDescription Item, int Amount)
				: base(null)
			{
			}

			[System.Runtime.CompilerServices.NullableContext(1)]
			[CompilerGenerated]
			public override string ToString()
			{
				return null;
			}

			[System.Runtime.CompilerServices.NullableContext(1)]
			[CompilerGenerated]
			protected override bool PrintMembers(StringBuilder builder)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public static bool operator !=(InventoryItemUsed left, InventoryItemUsed right)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public static bool operator ==(InventoryItemUsed left, InventoryItemUsed right)
			{
				return false;
			}

			[CompilerGenerated]
			public override int GetHashCode()
			{
				return 0;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public override bool Equals(object obj)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public sealed override bool Equals(ClientNotification other)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public virtual bool Equals(InventoryItemUsed other)
			{
				return false;
			}

			[CompilerGenerated]
			protected InventoryItemUsed([System.Runtime.CompilerServices.Nullable(1)] InventoryItemUsed original)
				: base(null)
			{
			}

			[CompilerGenerated]
			public void Deconstruct(out InventoryItemDescription Item, out int Amount)
			{
				Item = null;
				Amount = default(int);
			}
		}

		[System.Runtime.CompilerServices.Nullable(0)]
		public class NotEmptyHideObjectUsed : ClientNotification, IEquatable<NotEmptyHideObjectUsed>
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

			public NotEmptyHideObjectUsed()
				: base(null)
			{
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

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public static bool operator !=(NotEmptyHideObjectUsed left, NotEmptyHideObjectUsed right)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public static bool operator ==(NotEmptyHideObjectUsed left, NotEmptyHideObjectUsed right)
			{
				return false;
			}

			[CompilerGenerated]
			public override int GetHashCode()
			{
				return 0;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public override bool Equals(object obj)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public sealed override bool Equals(ClientNotification other)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public virtual bool Equals(NotEmptyHideObjectUsed other)
			{
				return false;
			}

			[CompilerGenerated]
			protected NotEmptyHideObjectUsed(NotEmptyHideObjectUsed original)
				: base(null)
			{
			}
		}

		[System.Runtime.CompilerServices.Nullable(0)]
		public class PartyKicked : ClientNotification, IEquatable<PartyKicked>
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

			public PartyKicked()
				: base(null)
			{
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

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public static bool operator !=(PartyKicked left, PartyKicked right)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public static bool operator ==(PartyKicked left, PartyKicked right)
			{
				return false;
			}

			[CompilerGenerated]
			public override int GetHashCode()
			{
				return 0;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public override bool Equals(object obj)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public sealed override bool Equals(ClientNotification other)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public virtual bool Equals(PartyKicked other)
			{
				return false;
			}

			[CompilerGenerated]
			protected PartyKicked(PartyKicked original)
				: base(null)
			{
			}
		}

		[System.Runtime.CompilerServices.NullableContext(0)]
		public class RobberArrested : ClientNotification, IEquatable<RobberArrested>
		{
			[System.Runtime.CompilerServices.Nullable(1)]
			[CompilerGenerated]
			protected override Type EqualityContract
			{
				[System.Runtime.CompilerServices.NullableContext(1)]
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

			public RobberArrested(long PublicId, string RobberName, string RobberClanTag, bool IsWanted)
				: base(null)
			{
			}

			[System.Runtime.CompilerServices.NullableContext(1)]
			[CompilerGenerated]
			public override string ToString()
			{
				return null;
			}

			[System.Runtime.CompilerServices.NullableContext(1)]
			[CompilerGenerated]
			protected override bool PrintMembers(StringBuilder builder)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public static bool operator !=(RobberArrested left, RobberArrested right)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public static bool operator ==(RobberArrested left, RobberArrested right)
			{
				return false;
			}

			[CompilerGenerated]
			public override int GetHashCode()
			{
				return 0;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public override bool Equals(object obj)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public sealed override bool Equals(ClientNotification other)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public virtual bool Equals(RobberArrested other)
			{
				return false;
			}

			[CompilerGenerated]
			protected RobberArrested([System.Runtime.CompilerServices.Nullable(1)] RobberArrested original)
				: base(null)
			{
			}

			[CompilerGenerated]
			public void Deconstruct(out long PublicId, out string RobberName, out string RobberClanTag, out bool IsWanted)
			{
				PublicId = default(long);
				RobberName = null;
				RobberClanTag = null;
				IsWanted = default(bool);
			}
		}

		[System.Runtime.CompilerServices.Nullable(0)]
		public class VigilantNpcCall : ClientNotification, IEquatable<VigilantNpcCall>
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

			public VigilantNpcCall()
				: base(null)
			{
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

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public static bool operator !=(VigilantNpcCall left, VigilantNpcCall right)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public static bool operator ==(VigilantNpcCall left, VigilantNpcCall right)
			{
				return false;
			}

			[CompilerGenerated]
			public override int GetHashCode()
			{
				return 0;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public override bool Equals(object obj)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public sealed override bool Equals(ClientNotification other)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public virtual bool Equals(VigilantNpcCall other)
			{
				return false;
			}

			[CompilerGenerated]
			protected VigilantNpcCall(VigilantNpcCall original)
				: base(null)
			{
			}
		}

		[System.Runtime.CompilerServices.Nullable(0)]
		public class PartySettlementLimit : ClientNotification, IEquatable<PartySettlementLimit>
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

			public PartySettlementLimit()
				: base(null)
			{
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

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public static bool operator !=(PartySettlementLimit left, PartySettlementLimit right)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public static bool operator ==(PartySettlementLimit left, PartySettlementLimit right)
			{
				return false;
			}

			[CompilerGenerated]
			public override int GetHashCode()
			{
				return 0;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public override bool Equals(object obj)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public sealed override bool Equals(ClientNotification other)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public virtual bool Equals(PartySettlementLimit other)
			{
				return false;
			}

			[CompilerGenerated]
			protected PartySettlementLimit(PartySettlementLimit original)
				: base(null)
			{
			}
		}

		[System.Runtime.CompilerServices.Nullable(0)]
		public class PartyEnterError : ClientNotification, IEquatable<PartyEnterError>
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

			public PartyEnterError()
				: base(null)
			{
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

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public static bool operator !=(PartyEnterError left, PartyEnterError right)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public static bool operator ==(PartyEnterError left, PartyEnterError right)
			{
				return false;
			}

			[CompilerGenerated]
			public override int GetHashCode()
			{
				return 0;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public override bool Equals(object obj)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public sealed override bool Equals(ClientNotification other)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public virtual bool Equals(PartyEnterError other)
			{
				return false;
			}

			[CompilerGenerated]
			protected PartyEnterError(PartyEnterError original)
				: base(null)
			{
			}
		}

		[System.Runtime.CompilerServices.Nullable(0)]
		public class FindBattleError : ClientNotification, IEquatable<FindBattleError>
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

			public FindBattleError()
				: base(null)
			{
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

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public static bool operator !=(FindBattleError left, FindBattleError right)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public static bool operator ==(FindBattleError left, FindBattleError right)
			{
				return false;
			}

			[CompilerGenerated]
			public override int GetHashCode()
			{
				return 0;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public override bool Equals(object obj)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public sealed override bool Equals(ClientNotification other)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public virtual bool Equals(FindBattleError other)
			{
				return false;
			}

			[CompilerGenerated]
			protected FindBattleError(FindBattleError original)
				: base(null)
			{
			}
		}

		[System.Runtime.CompilerServices.Nullable(0)]
		public class FindClanBattleLimit : ClientNotification, IEquatable<FindClanBattleLimit>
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

			public FindClanBattleLimit()
				: base(null)
			{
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

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public static bool operator !=(FindClanBattleLimit left, FindClanBattleLimit right)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public static bool operator ==(FindClanBattleLimit left, FindClanBattleLimit right)
			{
				return false;
			}

			[CompilerGenerated]
			public override int GetHashCode()
			{
				return 0;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public override bool Equals(object obj)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public sealed override bool Equals(ClientNotification other)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public virtual bool Equals(FindClanBattleLimit other)
			{
				return false;
			}

			[CompilerGenerated]
			protected FindClanBattleLimit(FindClanBattleLimit original)
				: base(null)
			{
			}
		}

		[System.Runtime.CompilerServices.Nullable(0)]
		public class JoinSettlementLimit : ClientNotification, IEquatable<JoinSettlementLimit>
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

			public JoinSettlementLimit()
				: base(null)
			{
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

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public static bool operator !=(JoinSettlementLimit left, JoinSettlementLimit right)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public static bool operator ==(JoinSettlementLimit left, JoinSettlementLimit right)
			{
				return false;
			}

			[CompilerGenerated]
			public override int GetHashCode()
			{
				return 0;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public override bool Equals(object obj)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public sealed override bool Equals(ClientNotification other)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public virtual bool Equals(JoinSettlementLimit other)
			{
				return false;
			}

			[CompilerGenerated]
			protected JoinSettlementLimit(JoinSettlementLimit original)
				: base(null)
			{
			}
		}

		[System.Runtime.CompilerServices.Nullable(0)]
		public class ChangePlotAddressFullSettlementError : ClientNotification, IEquatable<ChangePlotAddressFullSettlementError>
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

			public ChangePlotAddressFullSettlementError()
				: base(null)
			{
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

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public static bool operator !=(ChangePlotAddressFullSettlementError left, ChangePlotAddressFullSettlementError right)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public static bool operator ==(ChangePlotAddressFullSettlementError left, ChangePlotAddressFullSettlementError right)
			{
				return false;
			}

			[CompilerGenerated]
			public override int GetHashCode()
			{
				return 0;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public override bool Equals(object obj)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public sealed override bool Equals(ClientNotification other)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public virtual bool Equals(ChangePlotAddressFullSettlementError other)
			{
				return false;
			}

			[CompilerGenerated]
			protected ChangePlotAddressFullSettlementError(ChangePlotAddressFullSettlementError original)
				: base(null)
			{
			}
		}

		[System.Runtime.CompilerServices.Nullable(0)]
		public class ChangePlotAddressSlotOccupiedError : ClientNotification, IEquatable<ChangePlotAddressSlotOccupiedError>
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

			public ChangePlotAddressSlotOccupiedError()
				: base(null)
			{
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

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public static bool operator !=(ChangePlotAddressSlotOccupiedError left, ChangePlotAddressSlotOccupiedError right)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public static bool operator ==(ChangePlotAddressSlotOccupiedError left, ChangePlotAddressSlotOccupiedError right)
			{
				return false;
			}

			[CompilerGenerated]
			public override int GetHashCode()
			{
				return 0;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public override bool Equals(object obj)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public sealed override bool Equals(ClientNotification other)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public virtual bool Equals(ChangePlotAddressSlotOccupiedError other)
			{
				return false;
			}

			[CompilerGenerated]
			protected ChangePlotAddressSlotOccupiedError(ChangePlotAddressSlotOccupiedError original)
				: base(null)
			{
			}
		}

		[System.Runtime.CompilerServices.NullableContext(0)]
		public class TakeSettlementTax : ClientNotification, IEquatable<TakeSettlementTax>
		{
			[System.Runtime.CompilerServices.Nullable(1)]
			[CompilerGenerated]
			protected override Type EqualityContract
			{
				[System.Runtime.CompilerServices.NullableContext(1)]
				[CompilerGenerated]
				get
				{
					return null;
				}
			}

			public long PublicId { get; set; }

			public string OwnerName { get; set; }

			public string OwnerClanTag { get; set; }

			public TakeSettlementTax(long PublicId, string OwnerName, string OwnerClanTag)
				: base(null)
			{
			}

			[System.Runtime.CompilerServices.NullableContext(1)]
			[CompilerGenerated]
			public override string ToString()
			{
				return null;
			}

			[System.Runtime.CompilerServices.NullableContext(1)]
			[CompilerGenerated]
			protected override bool PrintMembers(StringBuilder builder)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public static bool operator !=(TakeSettlementTax left, TakeSettlementTax right)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public static bool operator ==(TakeSettlementTax left, TakeSettlementTax right)
			{
				return false;
			}

			[CompilerGenerated]
			public override int GetHashCode()
			{
				return 0;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public override bool Equals(object obj)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public sealed override bool Equals(ClientNotification other)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public virtual bool Equals(TakeSettlementTax other)
			{
				return false;
			}

			[CompilerGenerated]
			protected TakeSettlementTax([System.Runtime.CompilerServices.Nullable(1)] TakeSettlementTax original)
				: base(null)
			{
			}

			[CompilerGenerated]
			public void Deconstruct(out long PublicId, out string OwnerName, out string OwnerClanTag)
			{
				PublicId = default(long);
				OwnerName = null;
				OwnerClanTag = null;
			}
		}

		[System.Runtime.CompilerServices.NullableContext(0)]
		public class TakeConquestItemsCashReward : ClientNotification, IEquatable<TakeConquestItemsCashReward>
		{
			[System.Runtime.CompilerServices.Nullable(1)]
			[CompilerGenerated]
			protected override Type EqualityContract
			{
				[System.Runtime.CompilerServices.NullableContext(1)]
				[CompilerGenerated]
				get
				{
					return null;
				}
			}

			public string ClanName { get; set; }

			public TakeConquestItemsCashReward(string ClanName)
				: base(null)
			{
			}

			[System.Runtime.CompilerServices.NullableContext(1)]
			[CompilerGenerated]
			public override string ToString()
			{
				return null;
			}

			[System.Runtime.CompilerServices.NullableContext(1)]
			[CompilerGenerated]
			protected override bool PrintMembers(StringBuilder builder)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public static bool operator !=(TakeConquestItemsCashReward left, TakeConquestItemsCashReward right)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public static bool operator ==(TakeConquestItemsCashReward left, TakeConquestItemsCashReward right)
			{
				return false;
			}

			[CompilerGenerated]
			public override int GetHashCode()
			{
				return 0;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public override bool Equals(object obj)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public sealed override bool Equals(ClientNotification other)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public virtual bool Equals(TakeConquestItemsCashReward other)
			{
				return false;
			}

			[CompilerGenerated]
			protected TakeConquestItemsCashReward([System.Runtime.CompilerServices.Nullable(1)] TakeConquestItemsCashReward original)
				: base(null)
			{
			}

			[CompilerGenerated]
			public void Deconstruct(out string ClanName)
			{
				ClanName = null;
			}
		}

		[System.Runtime.CompilerServices.NullableContext(0)]
		public class ChargeCumulativeItems : ClientNotification, IEquatable<ChargeCumulativeItems>
		{
			[System.Runtime.CompilerServices.Nullable(1)]
			[CompilerGenerated]
			protected override Type EqualityContract
			{
				[System.Runtime.CompilerServices.NullableContext(1)]
				[CompilerGenerated]
				get
				{
					return null;
				}
			}

			public InventoryItemDescription Item { get; set; }

			public int EarnedPoints { get; set; }

			public bool IsCharged { get; set; }

			public ChargeCumulativeItems(InventoryItemDescription Item, int EarnedPoints, bool IsCharged)
				: base(null)
			{
			}

			[System.Runtime.CompilerServices.NullableContext(1)]
			[CompilerGenerated]
			public override string ToString()
			{
				return null;
			}

			[System.Runtime.CompilerServices.NullableContext(1)]
			[CompilerGenerated]
			protected override bool PrintMembers(StringBuilder builder)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public static bool operator !=(ChargeCumulativeItems left, ChargeCumulativeItems right)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public static bool operator ==(ChargeCumulativeItems left, ChargeCumulativeItems right)
			{
				return false;
			}

			[CompilerGenerated]
			public override int GetHashCode()
			{
				return 0;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public override bool Equals(object obj)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public sealed override bool Equals(ClientNotification other)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public virtual bool Equals(ChargeCumulativeItems other)
			{
				return false;
			}

			[CompilerGenerated]
			protected ChargeCumulativeItems([System.Runtime.CompilerServices.Nullable(1)] ChargeCumulativeItems original)
				: base(null)
			{
			}

			[CompilerGenerated]
			public void Deconstruct(out InventoryItemDescription Item, out int EarnedPoints, out bool IsCharged)
			{
				Item = null;
				EarnedPoints = default(int);
				IsCharged = default(bool);
			}
		}

		[System.Runtime.CompilerServices.NullableContext(0)]
		public class KillLog : ClientNotification, IEquatable<KillLog>
		{
			[System.Runtime.CompilerServices.Nullable(1)]
			[CompilerGenerated]
			protected override Type EqualityContract
			{
				[System.Runtime.CompilerServices.NullableContext(1)]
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

			public KillLog(long TargetPublicId, bool TargetIsDangerous, string TargetName, string TargetClanTag, PlayerRoleDescription TargetRole, long ActorPublicId, bool ActorIsDangerous, string ActorName, string ActorClanTag, PlayerRoleDescription ActorRole, KillLogReasonDescription Reason, WeaponDescription Weapon, GrenadeDescription Grenade)
				: base(null)
			{
			}

			[System.Runtime.CompilerServices.NullableContext(1)]
			[CompilerGenerated]
			public override string ToString()
			{
				return null;
			}

			[System.Runtime.CompilerServices.NullableContext(1)]
			[CompilerGenerated]
			protected override bool PrintMembers(StringBuilder builder)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public static bool operator !=(KillLog left, KillLog right)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public static bool operator ==(KillLog left, KillLog right)
			{
				return false;
			}

			[CompilerGenerated]
			public override int GetHashCode()
			{
				return 0;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public override bool Equals(object obj)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public sealed override bool Equals(ClientNotification other)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public virtual bool Equals(KillLog other)
			{
				return false;
			}

			[CompilerGenerated]
			protected KillLog([System.Runtime.CompilerServices.Nullable(1)] KillLog original)
				: base(null)
			{
			}

			[CompilerGenerated]
			public void Deconstruct(out long TargetPublicId, out bool TargetIsDangerous, out string TargetName, out string TargetClanTag, out PlayerRoleDescription TargetRole, out long ActorPublicId, out bool ActorIsDangerous, out string ActorName, out string ActorClanTag, out PlayerRoleDescription ActorRole, out KillLogReasonDescription Reason, out WeaponDescription Weapon, out GrenadeDescription Grenade)
			{
				TargetPublicId = default(long);
				TargetIsDangerous = default(bool);
				TargetName = null;
				TargetClanTag = null;
				TargetRole = null;
				ActorPublicId = default(long);
				ActorIsDangerous = default(bool);
				ActorName = null;
				ActorClanTag = null;
				ActorRole = null;
				Reason = null;
				Weapon = null;
				Grenade = null;
			}
		}

		[System.Runtime.CompilerServices.NullableContext(0)]
		public class LocationPlotAlarm : ClientNotification, IEquatable<LocationPlotAlarm>
		{
			[System.Runtime.CompilerServices.Nullable(1)]
			[CompilerGenerated]
			protected override Type EqualityContract
			{
				[System.Runtime.CompilerServices.NullableContext(1)]
				[CompilerGenerated]
				get
				{
					return null;
				}
			}

			public long OwnerPublicId { get; set; }

			public string OwnerName { get; set; }

			public LocationPlotAlarm(long OwnerPublicId, string OwnerName)
				: base(null)
			{
			}

			[System.Runtime.CompilerServices.NullableContext(1)]
			[CompilerGenerated]
			public override string ToString()
			{
				return null;
			}

			[System.Runtime.CompilerServices.NullableContext(1)]
			[CompilerGenerated]
			protected override bool PrintMembers(StringBuilder builder)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public static bool operator !=(LocationPlotAlarm left, LocationPlotAlarm right)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public static bool operator ==(LocationPlotAlarm left, LocationPlotAlarm right)
			{
				return false;
			}

			[CompilerGenerated]
			public override int GetHashCode()
			{
				return 0;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public override bool Equals(object obj)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public sealed override bool Equals(ClientNotification other)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public virtual bool Equals(LocationPlotAlarm other)
			{
				return false;
			}

			[CompilerGenerated]
			protected LocationPlotAlarm([System.Runtime.CompilerServices.Nullable(1)] LocationPlotAlarm original)
				: base(null)
			{
			}

			[CompilerGenerated]
			public void Deconstruct(out long OwnerPublicId, out string OwnerName)
			{
				OwnerPublicId = default(long);
				OwnerName = null;
			}
		}

		[System.Runtime.CompilerServices.Nullable(0)]
		public class PlotAlarm : ClientNotification, IEquatable<PlotAlarm>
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

			public PlotAlarm()
				: base(null)
			{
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

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public static bool operator !=(PlotAlarm left, PlotAlarm right)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public static bool operator ==(PlotAlarm left, PlotAlarm right)
			{
				return false;
			}

			[CompilerGenerated]
			public override int GetHashCode()
			{
				return 0;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public override bool Equals(object obj)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public sealed override bool Equals(ClientNotification other)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public virtual bool Equals(PlotAlarm other)
			{
				return false;
			}

			[CompilerGenerated]
			protected PlotAlarm(PlotAlarm original)
				: base(null)
			{
			}
		}

		[System.Runtime.CompilerServices.Nullable(0)]
		public class JoinSectorCenterLimit : ClientNotification, IEquatable<JoinSectorCenterLimit>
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

			public JoinSectorCenterLimit()
				: base(null)
			{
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

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public static bool operator !=(JoinSectorCenterLimit left, JoinSectorCenterLimit right)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public static bool operator ==(JoinSectorCenterLimit left, JoinSectorCenterLimit right)
			{
				return false;
			}

			[CompilerGenerated]
			public override int GetHashCode()
			{
				return 0;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public override bool Equals(object obj)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public sealed override bool Equals(ClientNotification other)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public virtual bool Equals(JoinSectorCenterLimit other)
			{
				return false;
			}

			[CompilerGenerated]
			protected JoinSectorCenterLimit(JoinSectorCenterLimit original)
				: base(null)
			{
			}
		}

		[System.Runtime.CompilerServices.Nullable(0)]
		public class PartySectorCenterLimit : ClientNotification, IEquatable<PartySectorCenterLimit>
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

			public PartySectorCenterLimit()
				: base(null)
			{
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

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public static bool operator !=(PartySectorCenterLimit left, PartySectorCenterLimit right)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public static bool operator ==(PartySectorCenterLimit left, PartySectorCenterLimit right)
			{
				return false;
			}

			[CompilerGenerated]
			public override int GetHashCode()
			{
				return 0;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public override bool Equals(object obj)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public sealed override bool Equals(ClientNotification other)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public virtual bool Equals(PartySectorCenterLimit other)
			{
				return false;
			}

			[CompilerGenerated]
			protected PartySectorCenterLimit(PartySectorCenterLimit original)
				: base(null)
			{
			}
		}

		[System.Runtime.CompilerServices.Nullable(0)]
		public class CopSalaryLimitReached : ClientNotification, IEquatable<CopSalaryLimitReached>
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

			public CopSalaryLimitReached()
				: base(null)
			{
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

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public static bool operator !=(CopSalaryLimitReached left, CopSalaryLimitReached right)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public static bool operator ==(CopSalaryLimitReached left, CopSalaryLimitReached right)
			{
				return false;
			}

			[CompilerGenerated]
			public override int GetHashCode()
			{
				return 0;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public override bool Equals(object obj)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public sealed override bool Equals(ClientNotification other)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public virtual bool Equals(CopSalaryLimitReached other)
			{
				return false;
			}

			[CompilerGenerated]
			protected CopSalaryLimitReached(CopSalaryLimitReached original)
				: base(null)
			{
			}
		}

		[System.Runtime.CompilerServices.NullableContext(0)]
		public class GrandHeist : ClientNotification, IEquatable<GrandHeist>
		{
			[System.Runtime.CompilerServices.Nullable(1)]
			[CompilerGenerated]
			protected override Type EqualityContract
			{
				[System.Runtime.CompilerServices.NullableContext(1)]
				[CompilerGenerated]
				get
				{
					return null;
				}
			}

			public GrandHeistDescription GrandHeistDescription { get; set; }

			public GrandHeist(GrandHeistDescription GrandHeistDescription)
				: base(null)
			{
			}

			[System.Runtime.CompilerServices.NullableContext(1)]
			[CompilerGenerated]
			public override string ToString()
			{
				return null;
			}

			[System.Runtime.CompilerServices.NullableContext(1)]
			[CompilerGenerated]
			protected override bool PrintMembers(StringBuilder builder)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public static bool operator !=(GrandHeist left, GrandHeist right)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public static bool operator ==(GrandHeist left, GrandHeist right)
			{
				return false;
			}

			[CompilerGenerated]
			public override int GetHashCode()
			{
				return 0;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public override bool Equals(object obj)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public sealed override bool Equals(ClientNotification other)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public virtual bool Equals(GrandHeist other)
			{
				return false;
			}

			[CompilerGenerated]
			protected GrandHeist([System.Runtime.CompilerServices.Nullable(1)] GrandHeist original)
				: base(null)
			{
			}

			[CompilerGenerated]
			public void Deconstruct(out GrandHeistDescription GrandHeistDescription)
			{
				GrandHeistDescription = null;
			}
		}

		[System.Runtime.CompilerServices.Nullable(0)]
		public class InventorySpaceIsOver : ClientNotification, IEquatable<InventorySpaceIsOver>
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

			public InventorySpaceIsOver()
				: base(null)
			{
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

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public static bool operator !=(InventorySpaceIsOver left, InventorySpaceIsOver right)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public static bool operator ==(InventorySpaceIsOver left, InventorySpaceIsOver right)
			{
				return false;
			}

			[CompilerGenerated]
			public override int GetHashCode()
			{
				return 0;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public override bool Equals(object obj)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public sealed override bool Equals(ClientNotification other)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public virtual bool Equals(InventorySpaceIsOver other)
			{
				return false;
			}

			[CompilerGenerated]
			protected InventorySpaceIsOver(InventorySpaceIsOver original)
				: base(null)
			{
			}
		}

		[System.Runtime.CompilerServices.Nullable(0)]
		public class EvictionFailed : ClientNotification, IEquatable<EvictionFailed>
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

			public EvictionFailed()
				: base(null)
			{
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

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public static bool operator !=(EvictionFailed left, EvictionFailed right)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public static bool operator ==(EvictionFailed left, EvictionFailed right)
			{
				return false;
			}

			[CompilerGenerated]
			public override int GetHashCode()
			{
				return 0;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public override bool Equals(object obj)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public sealed override bool Equals(ClientNotification other)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public virtual bool Equals(EvictionFailed other)
			{
				return false;
			}

			[CompilerGenerated]
			protected EvictionFailed(EvictionFailed original)
				: base(null)
			{
			}
		}

		[System.Runtime.CompilerServices.NullableContext(0)]
		public class RouletteBigWin : ClientNotification, IEquatable<RouletteBigWin>
		{
			[System.Runtime.CompilerServices.Nullable(1)]
			[CompilerGenerated]
			protected override Type EqualityContract
			{
				[System.Runtime.CompilerServices.NullableContext(1)]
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

			public RouletteBigWin(long PublicId, string Name, string ClanTag, int Amount)
				: base(null)
			{
			}

			[System.Runtime.CompilerServices.NullableContext(1)]
			[CompilerGenerated]
			public override string ToString()
			{
				return null;
			}

			[System.Runtime.CompilerServices.NullableContext(1)]
			[CompilerGenerated]
			protected override bool PrintMembers(StringBuilder builder)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public static bool operator !=(RouletteBigWin left, RouletteBigWin right)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public static bool operator ==(RouletteBigWin left, RouletteBigWin right)
			{
				return false;
			}

			[CompilerGenerated]
			public override int GetHashCode()
			{
				return 0;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public override bool Equals(object obj)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public sealed override bool Equals(ClientNotification other)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public virtual bool Equals(RouletteBigWin other)
			{
				return false;
			}

			[CompilerGenerated]
			protected RouletteBigWin([System.Runtime.CompilerServices.Nullable(1)] RouletteBigWin original)
				: base(null)
			{
			}

			[CompilerGenerated]
			public void Deconstruct(out long PublicId, out string Name, out string ClanTag, out int Amount)
			{
				PublicId = default(long);
				Name = null;
				ClanTag = null;
				Amount = default(int);
			}
		}

		[System.Runtime.CompilerServices.Nullable(0)]
		public class RouletteWinningNumber : ClientNotification, IEquatable<RouletteWinningNumber>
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

			public RouletteWinningNumber(int RouletteEntityId, int WinningNumber)
				: base(null)
			{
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

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public static bool operator !=(RouletteWinningNumber left, RouletteWinningNumber right)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public static bool operator ==(RouletteWinningNumber left, RouletteWinningNumber right)
			{
				return false;
			}

			[CompilerGenerated]
			public override int GetHashCode()
			{
				return 0;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public override bool Equals(object obj)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public sealed override bool Equals(ClientNotification other)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public virtual bool Equals(RouletteWinningNumber other)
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
				RouletteEntityId = default(int);
				WinningNumber = default(int);
			}
		}

		[System.Runtime.CompilerServices.NullableContext(0)]
		public class RouletteRoundResult : ClientNotification, IEquatable<RouletteRoundResult>
		{
			[System.Runtime.CompilerServices.Nullable(1)]
			[CompilerGenerated]
			protected override Type EqualityContract
			{
				[System.Runtime.CompilerServices.NullableContext(1)]
				[CompilerGenerated]
				get
				{
					return null;
				}
			}

			public int RouletteEntityId { get; set; }

			[TupleElementNames(new string[] { "CharacterEntityId", "Reward" })]
			[field: TupleElementNames(new string[] { "CharacterEntityId", "Reward" })]
			public IReadOnlyCollection<ValueTuple<int, int>> Winners
			{
				get; [param: TupleElementNames(new string[] { "CharacterEntityId", "Reward" })]
				set;
			}

			public RouletteRoundResult(int RouletteEntityId, [TupleElementNames(new string[] { "CharacterEntityId", "Reward" })] IReadOnlyCollection<ValueTuple<int, int>> Winners)
				: base(null)
			{
			}

			[System.Runtime.CompilerServices.NullableContext(1)]
			[CompilerGenerated]
			public override string ToString()
			{
				return null;
			}

			[System.Runtime.CompilerServices.NullableContext(1)]
			[CompilerGenerated]
			protected override bool PrintMembers(StringBuilder builder)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public static bool operator !=(RouletteRoundResult left, RouletteRoundResult right)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public static bool operator ==(RouletteRoundResult left, RouletteRoundResult right)
			{
				return false;
			}

			[CompilerGenerated]
			public override int GetHashCode()
			{
				return 0;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public override bool Equals(object obj)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public sealed override bool Equals(ClientNotification other)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public virtual bool Equals(RouletteRoundResult other)
			{
				return false;
			}

			[CompilerGenerated]
			protected RouletteRoundResult([System.Runtime.CompilerServices.Nullable(1)] RouletteRoundResult original)
				: base(null)
			{
			}

			[CompilerGenerated]
			public void Deconstruct(out int RouletteEntityId, [TupleElementNames(new string[] { "CharacterEntityId", "Reward" })] out IReadOnlyCollection<ValueTuple<int, int>> Winners)
			{
				RouletteEntityId = default(int);
				Winners = null;
			}
		}

		[System.Runtime.CompilerServices.Nullable(0)]
		public class ConsumableItemEmptyResult : ClientNotification, IEquatable<ConsumableItemEmptyResult>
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

			public ConsumableItemEmptyResult()
				: base(null)
			{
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

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public static bool operator !=(ConsumableItemEmptyResult left, ConsumableItemEmptyResult right)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public static bool operator ==(ConsumableItemEmptyResult left, ConsumableItemEmptyResult right)
			{
				return false;
			}

			[CompilerGenerated]
			public override int GetHashCode()
			{
				return 0;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public override bool Equals(object obj)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public sealed override bool Equals(ClientNotification other)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public virtual bool Equals(ConsumableItemEmptyResult other)
			{
				return false;
			}

			[CompilerGenerated]
			protected ConsumableItemEmptyResult(ConsumableItemEmptyResult original)
				: base(null)
			{
			}
		}

		[System.Runtime.CompilerServices.Nullable(0)]
		public class PointOfInterestEmpty : ClientNotification, IEquatable<PointOfInterestEmpty>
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

			public PointOfInterestEmpty()
				: base(null)
			{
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

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public static bool operator !=(PointOfInterestEmpty left, PointOfInterestEmpty right)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public static bool operator ==(PointOfInterestEmpty left, PointOfInterestEmpty right)
			{
				return false;
			}

			[CompilerGenerated]
			public override int GetHashCode()
			{
				return 0;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public override bool Equals(object obj)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public sealed override bool Equals(ClientNotification other)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public virtual bool Equals(PointOfInterestEmpty other)
			{
				return false;
			}

			[CompilerGenerated]
			protected PointOfInterestEmpty(PointOfInterestEmpty original)
				: base(null)
			{
			}
		}

		[System.Runtime.CompilerServices.NullableContext(0)]
		public class DetentionPointsIncreased : ClientNotification, IEquatable<DetentionPointsIncreased>
		{
			[System.Runtime.CompilerServices.Nullable(1)]
			[CompilerGenerated]
			protected override Type EqualityContract
			{
				[System.Runtime.CompilerServices.NullableContext(1)]
				[CompilerGenerated]
				get
				{
					return null;
				}
			}

			public DetentionPointsActionTypeDescription ActionType { get; set; }

			public DetentionPointsIncreased(DetentionPointsActionTypeDescription ActionType)
				: base(null)
			{
			}

			[System.Runtime.CompilerServices.NullableContext(1)]
			[CompilerGenerated]
			public override string ToString()
			{
				return null;
			}

			[System.Runtime.CompilerServices.NullableContext(1)]
			[CompilerGenerated]
			protected override bool PrintMembers(StringBuilder builder)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public static bool operator !=(DetentionPointsIncreased left, DetentionPointsIncreased right)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public static bool operator ==(DetentionPointsIncreased left, DetentionPointsIncreased right)
			{
				return false;
			}

			[CompilerGenerated]
			public override int GetHashCode()
			{
				return 0;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public override bool Equals(object obj)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public sealed override bool Equals(ClientNotification other)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public virtual bool Equals(DetentionPointsIncreased other)
			{
				return false;
			}

			[CompilerGenerated]
			protected DetentionPointsIncreased([System.Runtime.CompilerServices.Nullable(1)] DetentionPointsIncreased original)
				: base(null)
			{
			}

			[CompilerGenerated]
			public void Deconstruct(out DetentionPointsActionTypeDescription ActionType)
			{
				ActionType = null;
			}
		}

		[System.Runtime.CompilerServices.NullableContext(0)]
		public class AchievementUnlocked : ClientNotification, IEquatable<AchievementUnlocked>
		{
			[System.Runtime.CompilerServices.Nullable(1)]
			[CompilerGenerated]
			protected override Type EqualityContract
			{
				[System.Runtime.CompilerServices.NullableContext(1)]
				[CompilerGenerated]
				get
				{
					return null;
				}
			}

			public AchievementDescription Achievement { get; set; }

			public AchievementUnlocked(AchievementDescription Achievement)
				: base(null)
			{
			}

			[System.Runtime.CompilerServices.NullableContext(1)]
			[CompilerGenerated]
			public override string ToString()
			{
				return null;
			}

			[System.Runtime.CompilerServices.NullableContext(1)]
			[CompilerGenerated]
			protected override bool PrintMembers(StringBuilder builder)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public static bool operator !=(AchievementUnlocked left, AchievementUnlocked right)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public static bool operator ==(AchievementUnlocked left, AchievementUnlocked right)
			{
				return false;
			}

			[CompilerGenerated]
			public override int GetHashCode()
			{
				return 0;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public override bool Equals(object obj)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public sealed override bool Equals(ClientNotification other)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public virtual bool Equals(AchievementUnlocked other)
			{
				return false;
			}

			[CompilerGenerated]
			protected AchievementUnlocked([System.Runtime.CompilerServices.Nullable(1)] AchievementUnlocked original)
				: base(null)
			{
			}

			[CompilerGenerated]
			public void Deconstruct(out AchievementDescription Achievement)
			{
				Achievement = null;
			}
		}

		[System.Runtime.CompilerServices.Nullable(0)]
		public class NewRealmCreated : ClientNotification, IEquatable<NewRealmCreated>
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

			public NewRealmCreated(int RealmId, int FirstWordIndex, int SecondWordIndex, long StartTs, RealmVersion RealmVersion)
				: base(null)
			{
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

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public static bool operator !=(NewRealmCreated left, NewRealmCreated right)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public static bool operator ==(NewRealmCreated left, NewRealmCreated right)
			{
				return false;
			}

			[CompilerGenerated]
			public override int GetHashCode()
			{
				return 0;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public override bool Equals(object obj)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public sealed override bool Equals(ClientNotification other)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public virtual bool Equals(NewRealmCreated other)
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
				RealmId = default(int);
				FirstWordIndex = default(int);
				SecondWordIndex = default(int);
				StartTs = default(long);
				RealmVersion = default(RealmVersion);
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
		protected virtual bool PrintMembers(StringBuilder builder)
		{
			return false;
		}

		[System.Runtime.CompilerServices.NullableContext(2)]
		[CompilerGenerated]
		public static bool operator !=(ClientNotification left, ClientNotification right)
		{
			return false;
		}

		[System.Runtime.CompilerServices.NullableContext(2)]
		[CompilerGenerated]
		public static bool operator ==(ClientNotification left, ClientNotification right)
		{
			return false;
		}

		[CompilerGenerated]
		public override int GetHashCode()
		{
			return 0;
		}

		[System.Runtime.CompilerServices.NullableContext(2)]
		[CompilerGenerated]
		public override bool Equals(object obj)
		{
			return false;
		}

		[System.Runtime.CompilerServices.NullableContext(2)]
		[CompilerGenerated]
		public virtual bool Equals(ClientNotification other)
		{
			return false;
		}

		[CompilerGenerated]
		protected ClientNotification(ClientNotification original)
		{
		}

		protected ClientNotification()
		{
		}
	}
}
