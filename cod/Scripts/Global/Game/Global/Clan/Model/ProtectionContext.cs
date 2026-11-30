using System;
using System.Runtime.CompilerServices;
using System.Text;
using Models.Models.Realm;
using Models.References.ClanBattle;
using Models.References.Realm;

namespace Game.Global.Clan.Model
{
	public abstract class ProtectionContext : IEquatable<ProtectionContext>
	{
		public class ConquestObject : ProtectionContext, IEquatable<ConquestObject>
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

			public ClanConquestObjectTypeDescription Description { get; set; }

			public ConquestObject(ClanConquestObjectTypeDescription Description)
				: base(null, null)
			{
			}

			public override int GetBetMinAmount(RealmVersion realmVersion)
			{
				return 0;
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
			public static bool operator !=(ConquestObject left, ConquestObject right)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public static bool operator ==(ConquestObject left, ConquestObject right)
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
			public sealed override bool Equals(ProtectionContext other)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public virtual bool Equals(ConquestObject other)
			{
				return false;
			}

			[CompilerGenerated]
			protected ConquestObject([System.Runtime.CompilerServices.Nullable(1)] ConquestObject original)
				: base(null, null)
			{
			}

			[CompilerGenerated]
			public void Deconstruct(out ClanConquestObjectTypeDescription Description)
			{
				Description = null;
			}
		}

		public class Sector : ProtectionContext, IEquatable<Sector>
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

			public SectorDescription Description { get; set; }

			public Sector(SectorDescription Description)
				: base(null, null)
			{
			}

			public override int GetBetMinAmount(RealmVersion realmVersion)
			{
				return 0;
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
			public static bool operator !=(Sector left, Sector right)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public static bool operator ==(Sector left, Sector right)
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
			public sealed override bool Equals(ProtectionContext other)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public virtual bool Equals(Sector other)
			{
				return false;
			}

			[CompilerGenerated]
			protected Sector([System.Runtime.CompilerServices.Nullable(1)] Sector original)
				: base(null, null)
			{
			}

			[CompilerGenerated]
			public void Deconstruct(out SectorDescription Description)
			{
				Description = null;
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

		public ClanBattleAuctionPeriodConfig ClanBattleAuctionPeriodConfig { get; set; }

		public ClanBattleTierDescription ClanBattleTier { get; set; }

		protected ProtectionContext(ClanBattleAuctionPeriodConfig ClanBattleAuctionPeriodConfig, ClanBattleTierDescription ClanBattleTier)
		{
		}

		public abstract int GetBetMinAmount(RealmVersion realmVersion);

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
		public static bool operator !=(ProtectionContext left, ProtectionContext right)
		{
			return false;
		}

		[System.Runtime.CompilerServices.NullableContext(2)]
		[CompilerGenerated]
		public static bool operator ==(ProtectionContext left, ProtectionContext right)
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
		public virtual bool Equals(ProtectionContext other)
		{
			return false;
		}

		[CompilerGenerated]
		protected ProtectionContext([System.Runtime.CompilerServices.Nullable(1)] ProtectionContext original)
		{
		}

		[CompilerGenerated]
		public void Deconstruct(out ClanBattleAuctionPeriodConfig ClanBattleAuctionPeriodConfig, out ClanBattleTierDescription ClanBattleTier)
		{
			ClanBattleAuctionPeriodConfig = null;
			ClanBattleTier = null;
		}
	}
}
