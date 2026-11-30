using System;
using System.Runtime.CompilerServices;
using System.Text;
using Models.References;
using Models.References.Clan;
using Models.References.Realm;

namespace Game.Global.PlotAlarm.Model
{
	[System.Runtime.CompilerServices.NullableContext(1)]
	[System.Runtime.CompilerServices.Nullable(0)]
	public abstract class PlotAlarmNotification : IEquatable<PlotAlarmNotification>
	{
		[System.Runtime.CompilerServices.NullableContext(0)]
		public class User : PlotAlarmNotification, IEquatable<User>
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

			public User(long Ts, long PublicId, string UserName)
				: base(0L, 0L, 0)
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
			public static bool operator !=(User left, User right)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public static bool operator ==(User left, User right)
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
			public sealed override bool Equals(PlotAlarmNotification other)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public virtual bool Equals(User other)
			{
				return false;
			}

			[CompilerGenerated]
			protected User([System.Runtime.CompilerServices.Nullable(1)] User original)
				: base(0L, 0L, 0)
			{
			}

			[CompilerGenerated]
			public void Deconstruct(out long Ts, out long PublicId, out string UserName)
			{
				Ts = default(long);
				PublicId = default(long);
				UserName = null;
			}
		}

		[System.Runtime.CompilerServices.NullableContext(0)]
		public class UserWithSettlement : PlotAlarmNotification, IEquatable<UserWithSettlement>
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

			public ClanRankDescription ClanRank { get; set; }

			public string UserName { get; set; }

			public SectorDescription Sector { get; set; }

			public SettlementDescription Settlement { get; set; }

			public UserWithSettlement(long Ts, long PublicId, ClanRankDescription ClanRank, string UserName, SectorDescription Sector, SettlementDescription Settlement)
				: base(0L, 0L, 0)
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
			public static bool operator !=(UserWithSettlement left, UserWithSettlement right)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public static bool operator ==(UserWithSettlement left, UserWithSettlement right)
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
			public sealed override bool Equals(PlotAlarmNotification other)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public virtual bool Equals(UserWithSettlement other)
			{
				return false;
			}

			[CompilerGenerated]
			protected UserWithSettlement([System.Runtime.CompilerServices.Nullable(1)] UserWithSettlement original)
				: base(0L, 0L, 0)
			{
			}

			[CompilerGenerated]
			public void Deconstruct(out long Ts, out long PublicId, out ClanRankDescription ClanRank, out string UserName, out SectorDescription Sector, out SettlementDescription Settlement)
			{
				Ts = default(long);
				PublicId = default(long);
				ClanRank = null;
				UserName = null;
				Sector = null;
				Settlement = null;
			}
		}

		[System.Runtime.CompilerServices.Nullable(0)]
		public class Self : PlotAlarmNotification, IEquatable<Self>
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

			public Self(long Ts, long PublicId)
				: base(0L, 0L, 0)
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
			public static bool operator !=(Self left, Self right)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public static bool operator ==(Self left, Self right)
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
			public sealed override bool Equals(PlotAlarmNotification other)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public virtual bool Equals(Self other)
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
				Ts = default(long);
				PublicId = default(long);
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

		protected PlotAlarmNotification(long Ts, long PublicId, int Priory)
		{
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
		public static bool operator !=(PlotAlarmNotification left, PlotAlarmNotification right)
		{
			return false;
		}

		[System.Runtime.CompilerServices.NullableContext(2)]
		[CompilerGenerated]
		public static bool operator ==(PlotAlarmNotification left, PlotAlarmNotification right)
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
		public virtual bool Equals(PlotAlarmNotification other)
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
			Ts = default(long);
			PublicId = default(long);
			Priory = default(int);
		}
	}
}
