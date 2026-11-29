using System;
using System.Runtime.CompilerServices;
using System.Text;
using Models.References;

namespace Game.Battle.Map;

public abstract record BuildingOwner
{
	public record CantBeOwned() : BuildingOwner(null)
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
		public virtual bool Equals(CantBeOwned? other)
		{
			return false;
		}

		[CompilerGenerated]
		protected CantBeOwned(CantBeOwned original)
			: base(null)
		{
		}
	}

	public record NoOwner() : BuildingOwner(null)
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
		public virtual bool Equals(NoOwner? other)
		{
			return false;
		}

		[CompilerGenerated]
		protected NoOwner(NoOwner original)
			: base(null)
		{
		}
	}

	public record PlotOwner(PlotSlotDescription PlotSlotDescription) : BuildingOwner(null)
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

		public PlotSlotDescription PlotSlotDescription { get; set; }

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
		public virtual bool Equals(PlotOwner? other)
		{
			return false;
		}

		[CompilerGenerated]
		protected PlotOwner(PlotOwner original)
			: base(null)
		{
		}

		[CompilerGenerated]
		public void Deconstruct(out PlotSlotDescription PlotSlotDescription)
		{
			PlotSlotDescription = null;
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
	public virtual bool Equals(BuildingOwner? other)
	{
		return false;
	}
}
