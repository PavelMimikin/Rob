using System;
using System.Runtime.CompilerServices;
using System.Text;
using Models.References.Clan;

namespace Game.Global.Clan.ClanSearch;

public abstract record ClanSearchFilter
{
	public record ByName() : ClanSearchFilter(null)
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
		public virtual bool Equals(ByName? other)
		{
			return false;
		}

		[CompilerGenerated]
		protected ByName(ByName original)
			: base(null)
		{
		}
	}

	public record ByParameters(bool OpenedOnly, ClanLanguageDescription Language) : ClanSearchFilter(null)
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

		public bool OpenedOnly { get; set; }

		public ClanLanguageDescription Language { get; set; }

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
		public virtual bool Equals(ByParameters? other)
		{
			return false;
		}

		[CompilerGenerated]
		protected ByParameters(ByParameters original)
			: base(null)
		{
		}

		[CompilerGenerated]
		public void Deconstruct(out bool OpenedOnly, out ClanLanguageDescription Language)
		{
			OpenedOnly = default;
			Language = null;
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
	public virtual bool Equals(ClanSearchFilter? other)
	{
		return false;
	}
}
