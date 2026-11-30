using System;
using System.Runtime.CompilerServices;
using System.Text;

namespace Models.References.Clan
{
	[System.Runtime.CompilerServices.NullableContext(1)]
	[System.Runtime.CompilerServices.Nullable(0)]
	public class ClanPresetConfig : IEquatable<ClanPresetConfig>
	{
		[CompilerGenerated]
		protected virtual Type EqualityContract
		{
			[CompilerGenerated]
			get
			{
				return null;
			}
		}

		public long CreateClanCooldown { get; set; }

		public long JoinClanCooldown { get; set; }

		public ClanPresetConfig(long CreateClanCooldown, long JoinClanCooldown)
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
		public static bool operator !=(ClanPresetConfig left, ClanPresetConfig right)
		{
			return false;
		}

		[System.Runtime.CompilerServices.NullableContext(2)]
		[CompilerGenerated]
		public static bool operator ==(ClanPresetConfig left, ClanPresetConfig right)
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
		public virtual bool Equals(ClanPresetConfig other)
		{
			return false;
		}

		[CompilerGenerated]
		protected ClanPresetConfig(ClanPresetConfig original)
		{
		}

		[CompilerGenerated]
		public void Deconstruct(out long CreateClanCooldown, out long JoinClanCooldown)
		{
			CreateClanCooldown = default(long);
			JoinClanCooldown = default(long);
		}
	}
}
