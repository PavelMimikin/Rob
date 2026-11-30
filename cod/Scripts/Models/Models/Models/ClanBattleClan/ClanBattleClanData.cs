using System;
using System.Runtime.CompilerServices;
using System.Text;
using Models.References.Clan;

namespace Models.Models.ClanBattleClan
{
	public class ClanBattleClanData : IEquatable<ClanBattleClanData>
	{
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

		public string Id { get; set; }

		public string Name { get; set; }

		public string Tag { get; set; }

		public ClanEmblemDescription Emblem { get; set; }

		public ClanBattleClanData(string Id, string Name, string Tag, ClanEmblemDescription Emblem)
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
		public static bool operator !=(ClanBattleClanData left, ClanBattleClanData right)
		{
			return false;
		}

		[System.Runtime.CompilerServices.NullableContext(2)]
		[CompilerGenerated]
		public static bool operator ==(ClanBattleClanData left, ClanBattleClanData right)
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
		public virtual bool Equals(ClanBattleClanData other)
		{
			return false;
		}

		[CompilerGenerated]
		protected ClanBattleClanData([System.Runtime.CompilerServices.Nullable(1)] ClanBattleClanData original)
		{
		}

		[CompilerGenerated]
		public void Deconstruct(out string Id, out string Name, out string Tag, out ClanEmblemDescription Emblem)
		{
			Id = null;
			Name = null;
			Tag = null;
			Emblem = null;
		}
	}
}
