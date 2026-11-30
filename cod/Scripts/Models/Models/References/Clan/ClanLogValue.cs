using System;
using System.Runtime.CompilerServices;
using System.Text;
using Models.References.ClanBattle;
using Models.References.Realm;

namespace Models.References.Clan
{
	public abstract class ClanLogValue : IEquatable<ClanLogValue>
	{
		public class AddCoins : ClanLogValue, IEquatable<AddCoins>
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

			public string UserName { get; set; }

			public long PublicId { get; set; }

			public ClanRankDescription ClanRank { get; set; }

			public int CoinsAmount { get; set; }

			public AddCoins(long Ts, string UserName, long PublicId, ClanRankDescription ClanRank, int CoinsAmount)
				: base(null, 0L)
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
			public static bool operator !=(AddCoins left, AddCoins right)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public static bool operator ==(AddCoins left, AddCoins right)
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
			public sealed override bool Equals(ClanLogValue other)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public virtual bool Equals(AddCoins other)
			{
				return false;
			}

			[CompilerGenerated]
			protected AddCoins([System.Runtime.CompilerServices.Nullable(1)] AddCoins original)
				: base(null, 0L)
			{
			}

			[CompilerGenerated]
			public void Deconstruct(out long Ts, out string UserName, out long PublicId, out ClanRankDescription ClanRank, out int CoinsAmount)
			{
				Ts = default(long);
				UserName = null;
				PublicId = default(long);
				ClanRank = null;
				CoinsAmount = default(int);
			}
		}

		public class ClanJoin : ClanLogValue, IEquatable<ClanJoin>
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

			public string UserName { get; set; }

			public long PublicId { get; set; }

			public ClanRankDescription ClanRank { get; set; }

			public ClanJoin(long Ts, string UserName, long PublicId, ClanRankDescription ClanRank)
				: base(null, 0L)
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
			public static bool operator !=(ClanJoin left, ClanJoin right)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public static bool operator ==(ClanJoin left, ClanJoin right)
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
			public sealed override bool Equals(ClanLogValue other)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public virtual bool Equals(ClanJoin other)
			{
				return false;
			}

			[CompilerGenerated]
			protected ClanJoin([System.Runtime.CompilerServices.Nullable(1)] ClanJoin original)
				: base(null, 0L)
			{
			}

			[CompilerGenerated]
			public void Deconstruct(out long Ts, out string UserName, out long PublicId, out ClanRankDescription ClanRank)
			{
				Ts = default(long);
				UserName = null;
				PublicId = default(long);
				ClanRank = null;
			}
		}

		public class ClanLeave : ClanLogValue, IEquatable<ClanLeave>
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

			public string UserName { get; set; }

			public long PublicId { get; set; }

			public ClanRankDescription ClanRank { get; set; }

			public ClanLeave(long Ts, string UserName, long PublicId, ClanRankDescription ClanRank)
				: base(null, 0L)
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
			public static bool operator !=(ClanLeave left, ClanLeave right)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public static bool operator ==(ClanLeave left, ClanLeave right)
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
			public sealed override bool Equals(ClanLogValue other)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public virtual bool Equals(ClanLeave other)
			{
				return false;
			}

			[CompilerGenerated]
			protected ClanLeave([System.Runtime.CompilerServices.Nullable(1)] ClanLeave original)
				: base(null, 0L)
			{
			}

			[CompilerGenerated]
			public void Deconstruct(out long Ts, out string UserName, out long PublicId, out ClanRankDescription ClanRank)
			{
				Ts = default(long);
				UserName = null;
				PublicId = default(long);
				ClanRank = null;
			}
		}

		public class ClanKick : ClanLogValue, IEquatable<ClanKick>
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

			public string UserName { get; set; }

			public long PublicId { get; set; }

			public ClanRankDescription ClanRank { get; set; }

			public ClanKick(long Ts, string UserName, long PublicId, ClanRankDescription ClanRank)
				: base(null, 0L)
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
			public static bool operator !=(ClanKick left, ClanKick right)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public static bool operator ==(ClanKick left, ClanKick right)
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
			public sealed override bool Equals(ClanLogValue other)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public virtual bool Equals(ClanKick other)
			{
				return false;
			}

			[CompilerGenerated]
			protected ClanKick([System.Runtime.CompilerServices.Nullable(1)] ClanKick original)
				: base(null, 0L)
			{
			}

			[CompilerGenerated]
			public void Deconstruct(out long Ts, out string UserName, out long PublicId, out ClanRankDescription ClanRank)
			{
				Ts = default(long);
				UserName = null;
				PublicId = default(long);
				ClanRank = null;
			}
		}

		public class ClanChangeRank : ClanLogValue, IEquatable<ClanChangeRank>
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

			public string UserName { get; set; }

			public long PublicId { get; set; }

			public ClanRankDescription ClanRank { get; set; }

			public ClanChangeRank(long Ts, string UserName, long PublicId, ClanRankDescription ClanRank)
				: base(null, 0L)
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
			public static bool operator !=(ClanChangeRank left, ClanChangeRank right)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public static bool operator ==(ClanChangeRank left, ClanChangeRank right)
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
			public sealed override bool Equals(ClanLogValue other)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public virtual bool Equals(ClanChangeRank other)
			{
				return false;
			}

			[CompilerGenerated]
			protected ClanChangeRank([System.Runtime.CompilerServices.Nullable(1)] ClanChangeRank original)
				: base(null, 0L)
			{
			}

			[CompilerGenerated]
			public void Deconstruct(out long Ts, out string UserName, out long PublicId, out ClanRankDescription ClanRank)
			{
				Ts = default(long);
				UserName = null;
				PublicId = default(long);
				ClanRank = null;
			}
		}

		public class AddObjectBet : ClanLogValue, IEquatable<AddObjectBet>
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

			public string UserName { get; set; }

			public long PublicId { get; set; }

			public ClanRankDescription ClanRank { get; set; }

			public ClanConquestObjectTypeDescription ClanConquestObject { get; set; }

			public int CoinsAmount { get; set; }

			public AddObjectBet(long Ts, string UserName, long PublicId, ClanRankDescription ClanRank, ClanConquestObjectTypeDescription ClanConquestObject, int CoinsAmount)
				: base(null, 0L)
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
			public static bool operator !=(AddObjectBet left, AddObjectBet right)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public static bool operator ==(AddObjectBet left, AddObjectBet right)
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
			public sealed override bool Equals(ClanLogValue other)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public virtual bool Equals(AddObjectBet other)
			{
				return false;
			}

			[CompilerGenerated]
			protected AddObjectBet([System.Runtime.CompilerServices.Nullable(1)] AddObjectBet original)
				: base(null, 0L)
			{
			}

			[CompilerGenerated]
			public void Deconstruct(out long Ts, out string UserName, out long PublicId, out ClanRankDescription ClanRank, out ClanConquestObjectTypeDescription ClanConquestObject, out int CoinsAmount)
			{
				Ts = default(long);
				UserName = null;
				PublicId = default(long);
				ClanRank = null;
				ClanConquestObject = null;
				CoinsAmount = default(int);
			}
		}

		public class RemoveObjectBet : ClanLogValue, IEquatable<RemoveObjectBet>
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

			public string UserName { get; set; }

			public long PublicId { get; set; }

			public ClanRankDescription ClanRank { get; set; }

			public ClanConquestObjectTypeDescription ClanConquestObject { get; set; }

			public int CoinsAmount { get; set; }

			public RemoveObjectBet(long Ts, string UserName, long PublicId, ClanRankDescription ClanRank, ClanConquestObjectTypeDescription ClanConquestObject, int CoinsAmount)
				: base(null, 0L)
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
			public static bool operator !=(RemoveObjectBet left, RemoveObjectBet right)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public static bool operator ==(RemoveObjectBet left, RemoveObjectBet right)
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
			public sealed override bool Equals(ClanLogValue other)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public virtual bool Equals(RemoveObjectBet other)
			{
				return false;
			}

			[CompilerGenerated]
			protected RemoveObjectBet([System.Runtime.CompilerServices.Nullable(1)] RemoveObjectBet original)
				: base(null, 0L)
			{
			}

			[CompilerGenerated]
			public void Deconstruct(out long Ts, out string UserName, out long PublicId, out ClanRankDescription ClanRank, out ClanConquestObjectTypeDescription ClanConquestObject, out int CoinsAmount)
			{
				Ts = default(long);
				UserName = null;
				PublicId = default(long);
				ClanRank = null;
				ClanConquestObject = null;
				CoinsAmount = default(int);
			}
		}

		public class ObjectBetWin : ClanLogValue, IEquatable<ObjectBetWin>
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

			public ClanConquestObjectTypeDescription ClanConquestObject { get; set; }

			public ObjectBetWin(long Ts, ClanConquestObjectTypeDescription ClanConquestObject)
				: base(null, 0L)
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
			public static bool operator !=(ObjectBetWin left, ObjectBetWin right)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public static bool operator ==(ObjectBetWin left, ObjectBetWin right)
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
			public sealed override bool Equals(ClanLogValue other)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public virtual bool Equals(ObjectBetWin other)
			{
				return false;
			}

			[CompilerGenerated]
			protected ObjectBetWin([System.Runtime.CompilerServices.Nullable(1)] ObjectBetWin original)
				: base(null, 0L)
			{
			}

			[CompilerGenerated]
			public void Deconstruct(out long Ts, out ClanConquestObjectTypeDescription ClanConquestObject)
			{
				Ts = default(long);
				ClanConquestObject = null;
			}
		}

		public class ObjectBetLose : ClanLogValue, IEquatable<ObjectBetLose>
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

			public ClanConquestObjectTypeDescription ClanConquestObject { get; set; }

			public ObjectBetLose(long Ts, ClanConquestObjectTypeDescription ClanConquestObject)
				: base(null, 0L)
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
			public static bool operator !=(ObjectBetLose left, ObjectBetLose right)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public static bool operator ==(ObjectBetLose left, ObjectBetLose right)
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
			public sealed override bool Equals(ClanLogValue other)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public virtual bool Equals(ObjectBetLose other)
			{
				return false;
			}

			[CompilerGenerated]
			protected ObjectBetLose([System.Runtime.CompilerServices.Nullable(1)] ObjectBetLose original)
				: base(null, 0L)
			{
			}

			[CompilerGenerated]
			public void Deconstruct(out long Ts, out ClanConquestObjectTypeDescription ClanConquestObject)
			{
				Ts = default(long);
				ClanConquestObject = null;
			}
		}

		public class ObjectAppointmentWin : ClanLogValue, IEquatable<ObjectAppointmentWin>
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

			public ClanConquestObjectTypeDescription ClanConquestObject { get; set; }

			public ObjectAppointmentWin(long Ts, ClanConquestObjectTypeDescription ClanConquestObject)
				: base(null, 0L)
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
			public static bool operator !=(ObjectAppointmentWin left, ObjectAppointmentWin right)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public static bool operator ==(ObjectAppointmentWin left, ObjectAppointmentWin right)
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
			public sealed override bool Equals(ClanLogValue other)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public virtual bool Equals(ObjectAppointmentWin other)
			{
				return false;
			}

			[CompilerGenerated]
			protected ObjectAppointmentWin([System.Runtime.CompilerServices.Nullable(1)] ObjectAppointmentWin original)
				: base(null, 0L)
			{
			}

			[CompilerGenerated]
			public void Deconstruct(out long Ts, out ClanConquestObjectTypeDescription ClanConquestObject)
			{
				Ts = default(long);
				ClanConquestObject = null;
			}
		}

		public class ObjectAppointmentLose : ClanLogValue, IEquatable<ObjectAppointmentLose>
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

			public ClanConquestObjectTypeDescription ClanConquestObject { get; set; }

			public ObjectAppointmentLose(long Ts, ClanConquestObjectTypeDescription ClanConquestObject)
				: base(null, 0L)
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
			public static bool operator !=(ObjectAppointmentLose left, ObjectAppointmentLose right)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public static bool operator ==(ObjectAppointmentLose left, ObjectAppointmentLose right)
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
			public sealed override bool Equals(ClanLogValue other)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public virtual bool Equals(ObjectAppointmentLose other)
			{
				return false;
			}

			[CompilerGenerated]
			protected ObjectAppointmentLose([System.Runtime.CompilerServices.Nullable(1)] ObjectAppointmentLose original)
				: base(null, 0L)
			{
			}

			[CompilerGenerated]
			public void Deconstruct(out long Ts, out ClanConquestObjectTypeDescription ClanConquestObject)
			{
				Ts = default(long);
				ClanConquestObject = null;
			}
		}

		public class AddOwnedClanConquestObjectByAppointmentWin : ClanLogValue, IEquatable<AddOwnedClanConquestObjectByAppointmentWin>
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

			public ClanConquestObjectTypeDescription ClanConquestObject { get; set; }

			public AddOwnedClanConquestObjectByAppointmentWin(long Ts, ClanConquestObjectTypeDescription ClanConquestObject)
				: base(null, 0L)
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
			public static bool operator !=(AddOwnedClanConquestObjectByAppointmentWin left, AddOwnedClanConquestObjectByAppointmentWin right)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public static bool operator ==(AddOwnedClanConquestObjectByAppointmentWin left, AddOwnedClanConquestObjectByAppointmentWin right)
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
			public sealed override bool Equals(ClanLogValue other)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public virtual bool Equals(AddOwnedClanConquestObjectByAppointmentWin other)
			{
				return false;
			}

			[CompilerGenerated]
			protected AddOwnedClanConquestObjectByAppointmentWin([System.Runtime.CompilerServices.Nullable(1)] AddOwnedClanConquestObjectByAppointmentWin original)
				: base(null, 0L)
			{
			}

			[CompilerGenerated]
			public void Deconstruct(out long Ts, out ClanConquestObjectTypeDescription ClanConquestObject)
			{
				Ts = default(long);
				ClanConquestObject = null;
			}
		}

		public class RemoveOwnedClanConquestObjectByAppointmentLose : ClanLogValue, IEquatable<RemoveOwnedClanConquestObjectByAppointmentLose>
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

			public ClanConquestObjectTypeDescription ClanConquestObject { get; set; }

			public RemoveOwnedClanConquestObjectByAppointmentLose(long Ts, ClanConquestObjectTypeDescription ClanConquestObject)
				: base(null, 0L)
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
			public static bool operator !=(RemoveOwnedClanConquestObjectByAppointmentLose left, RemoveOwnedClanConquestObjectByAppointmentLose right)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public static bool operator ==(RemoveOwnedClanConquestObjectByAppointmentLose left, RemoveOwnedClanConquestObjectByAppointmentLose right)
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
			public sealed override bool Equals(ClanLogValue other)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public virtual bool Equals(RemoveOwnedClanConquestObjectByAppointmentLose other)
			{
				return false;
			}

			[CompilerGenerated]
			protected RemoveOwnedClanConquestObjectByAppointmentLose([System.Runtime.CompilerServices.Nullable(1)] RemoveOwnedClanConquestObjectByAppointmentLose original)
				: base(null, 0L)
			{
			}

			[CompilerGenerated]
			public void Deconstruct(out long Ts, out ClanConquestObjectTypeDescription ClanConquestObject)
			{
				Ts = default(long);
				ClanConquestObject = null;
			}
		}

		public class AddOwnedClanConquestObjectByBetWin : ClanLogValue, IEquatable<AddOwnedClanConquestObjectByBetWin>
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

			public ClanConquestObjectTypeDescription ClanConquestObject { get; set; }

			public AddOwnedClanConquestObjectByBetWin(long Ts, ClanConquestObjectTypeDescription ClanConquestObject)
				: base(null, 0L)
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
			public static bool operator !=(AddOwnedClanConquestObjectByBetWin left, AddOwnedClanConquestObjectByBetWin right)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public static bool operator ==(AddOwnedClanConquestObjectByBetWin left, AddOwnedClanConquestObjectByBetWin right)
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
			public sealed override bool Equals(ClanLogValue other)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public virtual bool Equals(AddOwnedClanConquestObjectByBetWin other)
			{
				return false;
			}

			[CompilerGenerated]
			protected AddOwnedClanConquestObjectByBetWin([System.Runtime.CompilerServices.Nullable(1)] AddOwnedClanConquestObjectByBetWin original)
				: base(null, 0L)
			{
			}

			[CompilerGenerated]
			public void Deconstruct(out long Ts, out ClanConquestObjectTypeDescription ClanConquestObject)
			{
				Ts = default(long);
				ClanConquestObject = null;
			}
		}

		public class AddSectorBet : ClanLogValue, IEquatable<AddSectorBet>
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

			public string UserName { get; set; }

			public long PublicId { get; set; }

			public ClanRankDescription ClanRank { get; set; }

			public SectorDescription ClanConquestSector { get; set; }

			public int CoinsAmount { get; set; }

			public AddSectorBet(long Ts, string UserName, long PublicId, ClanRankDescription ClanRank, SectorDescription ClanConquestSector, int CoinsAmount)
				: base(null, 0L)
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
			public static bool operator !=(AddSectorBet left, AddSectorBet right)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public static bool operator ==(AddSectorBet left, AddSectorBet right)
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
			public sealed override bool Equals(ClanLogValue other)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public virtual bool Equals(AddSectorBet other)
			{
				return false;
			}

			[CompilerGenerated]
			protected AddSectorBet([System.Runtime.CompilerServices.Nullable(1)] AddSectorBet original)
				: base(null, 0L)
			{
			}

			[CompilerGenerated]
			public void Deconstruct(out long Ts, out string UserName, out long PublicId, out ClanRankDescription ClanRank, out SectorDescription ClanConquestSector, out int CoinsAmount)
			{
				Ts = default(long);
				UserName = null;
				PublicId = default(long);
				ClanRank = null;
				ClanConquestSector = null;
				CoinsAmount = default(int);
			}
		}

		public class RemoveSectorBet : ClanLogValue, IEquatable<RemoveSectorBet>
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

			public string UserName { get; set; }

			public long PublicId { get; set; }

			public ClanRankDescription ClanRank { get; set; }

			public SectorDescription ClanConquestSector { get; set; }

			public int CoinsAmount { get; set; }

			public RemoveSectorBet(long Ts, string UserName, long PublicId, ClanRankDescription ClanRank, SectorDescription ClanConquestSector, int CoinsAmount)
				: base(null, 0L)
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
			public static bool operator !=(RemoveSectorBet left, RemoveSectorBet right)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public static bool operator ==(RemoveSectorBet left, RemoveSectorBet right)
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
			public sealed override bool Equals(ClanLogValue other)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public virtual bool Equals(RemoveSectorBet other)
			{
				return false;
			}

			[CompilerGenerated]
			protected RemoveSectorBet([System.Runtime.CompilerServices.Nullable(1)] RemoveSectorBet original)
				: base(null, 0L)
			{
			}

			[CompilerGenerated]
			public void Deconstruct(out long Ts, out string UserName, out long PublicId, out ClanRankDescription ClanRank, out SectorDescription ClanConquestSector, out int CoinsAmount)
			{
				Ts = default(long);
				UserName = null;
				PublicId = default(long);
				ClanRank = null;
				ClanConquestSector = null;
				CoinsAmount = default(int);
			}
		}

		public class SectorBetWin : ClanLogValue, IEquatable<SectorBetWin>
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

			public SectorDescription ClanConquestSector { get; set; }

			public SectorBetWin(long Ts, SectorDescription ClanConquestSector)
				: base(null, 0L)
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
			public static bool operator !=(SectorBetWin left, SectorBetWin right)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public static bool operator ==(SectorBetWin left, SectorBetWin right)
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
			public sealed override bool Equals(ClanLogValue other)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public virtual bool Equals(SectorBetWin other)
			{
				return false;
			}

			[CompilerGenerated]
			protected SectorBetWin([System.Runtime.CompilerServices.Nullable(1)] SectorBetWin original)
				: base(null, 0L)
			{
			}

			[CompilerGenerated]
			public void Deconstruct(out long Ts, out SectorDescription ClanConquestSector)
			{
				Ts = default(long);
				ClanConquestSector = null;
			}
		}

		public class SectorBetLose : ClanLogValue, IEquatable<SectorBetLose>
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

			public SectorDescription ClanConquestSector { get; set; }

			public SectorBetLose(long Ts, SectorDescription ClanConquestSector)
				: base(null, 0L)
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
			public static bool operator !=(SectorBetLose left, SectorBetLose right)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public static bool operator ==(SectorBetLose left, SectorBetLose right)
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
			public sealed override bool Equals(ClanLogValue other)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public virtual bool Equals(SectorBetLose other)
			{
				return false;
			}

			[CompilerGenerated]
			protected SectorBetLose([System.Runtime.CompilerServices.Nullable(1)] SectorBetLose original)
				: base(null, 0L)
			{
			}

			[CompilerGenerated]
			public void Deconstruct(out long Ts, out SectorDescription ClanConquestSector)
			{
				Ts = default(long);
				ClanConquestSector = null;
			}
		}

		public class SectorAppointmentWin : ClanLogValue, IEquatable<SectorAppointmentWin>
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

			public SectorDescription ClanConquestSector { get; set; }

			public SectorAppointmentWin(long Ts, SectorDescription ClanConquestSector)
				: base(null, 0L)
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
			public static bool operator !=(SectorAppointmentWin left, SectorAppointmentWin right)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public static bool operator ==(SectorAppointmentWin left, SectorAppointmentWin right)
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
			public sealed override bool Equals(ClanLogValue other)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public virtual bool Equals(SectorAppointmentWin other)
			{
				return false;
			}

			[CompilerGenerated]
			protected SectorAppointmentWin([System.Runtime.CompilerServices.Nullable(1)] SectorAppointmentWin original)
				: base(null, 0L)
			{
			}

			[CompilerGenerated]
			public void Deconstruct(out long Ts, out SectorDescription ClanConquestSector)
			{
				Ts = default(long);
				ClanConquestSector = null;
			}
		}

		public class SectorAppointmentLose : ClanLogValue, IEquatable<SectorAppointmentLose>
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

			public SectorDescription ClanConquestSector { get; set; }

			public SectorAppointmentLose(long Ts, SectorDescription ClanConquestSector)
				: base(null, 0L)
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
			public static bool operator !=(SectorAppointmentLose left, SectorAppointmentLose right)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public static bool operator ==(SectorAppointmentLose left, SectorAppointmentLose right)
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
			public sealed override bool Equals(ClanLogValue other)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public virtual bool Equals(SectorAppointmentLose other)
			{
				return false;
			}

			[CompilerGenerated]
			protected SectorAppointmentLose([System.Runtime.CompilerServices.Nullable(1)] SectorAppointmentLose original)
				: base(null, 0L)
			{
			}

			[CompilerGenerated]
			public void Deconstruct(out long Ts, out SectorDescription ClanConquestSector)
			{
				Ts = default(long);
				ClanConquestSector = null;
			}
		}

		public class AddOwnedClanConquestSectorByAppointmentWin : ClanLogValue, IEquatable<AddOwnedClanConquestSectorByAppointmentWin>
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

			public SectorDescription ClanConquestSector { get; set; }

			public AddOwnedClanConquestSectorByAppointmentWin(long Ts, SectorDescription ClanConquestSector)
				: base(null, 0L)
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
			public static bool operator !=(AddOwnedClanConquestSectorByAppointmentWin left, AddOwnedClanConquestSectorByAppointmentWin right)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public static bool operator ==(AddOwnedClanConquestSectorByAppointmentWin left, AddOwnedClanConquestSectorByAppointmentWin right)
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
			public sealed override bool Equals(ClanLogValue other)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public virtual bool Equals(AddOwnedClanConquestSectorByAppointmentWin other)
			{
				return false;
			}

			[CompilerGenerated]
			protected AddOwnedClanConquestSectorByAppointmentWin([System.Runtime.CompilerServices.Nullable(1)] AddOwnedClanConquestSectorByAppointmentWin original)
				: base(null, 0L)
			{
			}

			[CompilerGenerated]
			public void Deconstruct(out long Ts, out SectorDescription ClanConquestSector)
			{
				Ts = default(long);
				ClanConquestSector = null;
			}
		}

		public class RemoveOwnedClanConquestSectorByAppointmentLose : ClanLogValue, IEquatable<RemoveOwnedClanConquestSectorByAppointmentLose>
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

			public SectorDescription ClanConquestSector { get; set; }

			public RemoveOwnedClanConquestSectorByAppointmentLose(long Ts, SectorDescription ClanConquestSector)
				: base(null, 0L)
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
			public static bool operator !=(RemoveOwnedClanConquestSectorByAppointmentLose left, RemoveOwnedClanConquestSectorByAppointmentLose right)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public static bool operator ==(RemoveOwnedClanConquestSectorByAppointmentLose left, RemoveOwnedClanConquestSectorByAppointmentLose right)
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
			public sealed override bool Equals(ClanLogValue other)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public virtual bool Equals(RemoveOwnedClanConquestSectorByAppointmentLose other)
			{
				return false;
			}

			[CompilerGenerated]
			protected RemoveOwnedClanConquestSectorByAppointmentLose([System.Runtime.CompilerServices.Nullable(1)] RemoveOwnedClanConquestSectorByAppointmentLose original)
				: base(null, 0L)
			{
			}

			[CompilerGenerated]
			public void Deconstruct(out long Ts, out SectorDescription ClanConquestSector)
			{
				Ts = default(long);
				ClanConquestSector = null;
			}
		}

		public class AddOwnedClanConquestSectorByBetWin : ClanLogValue, IEquatable<AddOwnedClanConquestSectorByBetWin>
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

			public SectorDescription ClanConquestSector { get; set; }

			public AddOwnedClanConquestSectorByBetWin(long Ts, SectorDescription ClanConquestSector)
				: base(null, 0L)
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
			public static bool operator !=(AddOwnedClanConquestSectorByBetWin left, AddOwnedClanConquestSectorByBetWin right)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public static bool operator ==(AddOwnedClanConquestSectorByBetWin left, AddOwnedClanConquestSectorByBetWin right)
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
			public sealed override bool Equals(ClanLogValue other)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public virtual bool Equals(AddOwnedClanConquestSectorByBetWin other)
			{
				return false;
			}

			[CompilerGenerated]
			protected AddOwnedClanConquestSectorByBetWin([System.Runtime.CompilerServices.Nullable(1)] AddOwnedClanConquestSectorByBetWin original)
				: base(null, 0L)
			{
			}

			[CompilerGenerated]
			public void Deconstruct(out long Ts, out SectorDescription ClanConquestSector)
			{
				Ts = default(long);
				ClanConquestSector = null;
			}
		}

		public class MemberPlotAlarm : ClanLogValue, IEquatable<MemberPlotAlarm>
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

			public string UserName { get; set; }

			public long PublicId { get; set; }

			public ClanRankDescription ClanRank { get; set; }

			public SectorDescription Sector { get; set; }

			public SettlementDescription Settlement { get; set; }

			public MemberPlotAlarm(long Ts, string UserName, long PublicId, ClanRankDescription ClanRank, SectorDescription Sector, SettlementDescription Settlement)
				: base(null, 0L)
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
			public static bool operator !=(MemberPlotAlarm left, MemberPlotAlarm right)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public static bool operator ==(MemberPlotAlarm left, MemberPlotAlarm right)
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
			public sealed override bool Equals(ClanLogValue other)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public virtual bool Equals(MemberPlotAlarm other)
			{
				return false;
			}

			[CompilerGenerated]
			protected MemberPlotAlarm([System.Runtime.CompilerServices.Nullable(1)] MemberPlotAlarm original)
				: base(null, 0L)
			{
			}

			[CompilerGenerated]
			public void Deconstruct(out long Ts, out string UserName, out long PublicId, out ClanRankDescription ClanRank, out SectorDescription Sector, out SettlementDescription Settlement)
			{
				Ts = default(long);
				UserName = null;
				PublicId = default(long);
				ClanRank = null;
				Sector = null;
				Settlement = null;
			}
		}

		[System.Runtime.CompilerServices.Nullable(1)]
		[CompilerGenerated]
		protected virtual Type EqualityContract
		{
			[System.Runtime.CompilerServices.NullableContext(1)]
			[CompilerGenerated]
			get
			{
				return null;
			}
		}

		public ClanLogTypeDescription Type { get; set; }

		public long Ts { get; set; }

		protected ClanLogValue(ClanLogTypeDescription Type, long Ts)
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
		protected virtual bool PrintMembers(StringBuilder builder)
		{
			return false;
		}

		[System.Runtime.CompilerServices.NullableContext(2)]
		[CompilerGenerated]
		public static bool operator !=(ClanLogValue left, ClanLogValue right)
		{
			return false;
		}

		[System.Runtime.CompilerServices.NullableContext(2)]
		[CompilerGenerated]
		public static bool operator ==(ClanLogValue left, ClanLogValue right)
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
		public virtual bool Equals(ClanLogValue other)
		{
			return false;
		}

		[CompilerGenerated]
		protected ClanLogValue([System.Runtime.CompilerServices.Nullable(1)] ClanLogValue original)
		{
		}

		[CompilerGenerated]
		public void Deconstruct(out ClanLogTypeDescription Type, out long Ts)
		{
			Type = null;
			Ts = default(long);
		}
	}
}
