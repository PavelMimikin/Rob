using System;
using System.Runtime.CompilerServices;
using System.Text;

namespace Game.Battle.Map;

public abstract record MapMarkerBehavior
{
	public record None() : MapMarkerBehavior(null)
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
		public virtual bool Equals(None? other)
		{
			return false;
		}

		[CompilerGenerated]
		protected None(None original)
			: base(null)
		{
		}
	}

	public record Show(MapPoint MapPoint) : MapMarkerBehavior(null)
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

		public MapPoint MapPoint { get; set; }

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
		public virtual bool Equals(Show? other)
		{
			return false;
		}

		[CompilerGenerated]
		protected Show(Show original)
			: base(null)
		{
		}

		[CompilerGenerated]
		public void Deconstruct(out MapPoint MapPoint)
		{
			MapPoint = null;
		}
	}

	public record Hide() : MapMarkerBehavior(null)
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
		public virtual bool Equals(Hide? other)
		{
			return false;
		}

		[CompilerGenerated]
		protected Hide(Hide original)
			: base(null)
		{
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
	public virtual bool Equals(MapMarkerBehavior? other)
	{
		return false;
	}
}
