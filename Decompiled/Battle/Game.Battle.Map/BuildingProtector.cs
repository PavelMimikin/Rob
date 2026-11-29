using System;
using System.Runtime.CompilerServices;
using System.Text;
using Models.References.ClanBattle;

namespace Game.Battle.Map;

public abstract record BuildingProtector
{
	public record NoProtector() : BuildingProtector(null)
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
		public virtual bool Equals(NoProtector? other)
		{
			return false;
		}

		[CompilerGenerated]
		protected NoProtector(NoProtector original)
			: base(null)
		{
		}
	}

	public record BusinessProtector(ClanConquestObjectTypeDescription ClanConquestObjectTypeDescription) : BuildingProtector(null)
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

		public ClanConquestObjectTypeDescription ClanConquestObjectTypeDescription { get; set; }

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
		public virtual bool Equals(BusinessProtector? other)
		{
			return false;
		}

		[CompilerGenerated]
		protected BusinessProtector(BusinessProtector original)
			: base(null)
		{
		}

		[CompilerGenerated]
		public void Deconstruct(out ClanConquestObjectTypeDescription ClanConquestObjectTypeDescription)
		{
			ClanConquestObjectTypeDescription = null;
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
	public virtual bool Equals(BuildingProtector? other)
	{
		return false;
	}
}
