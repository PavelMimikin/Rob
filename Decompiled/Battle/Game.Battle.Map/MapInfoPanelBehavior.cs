using System;
using System.Runtime.CompilerServices;
using System.Text;

namespace Game.Battle.Map;

public abstract record MapInfoPanelBehavior
{
	public record None() : MapInfoPanelBehavior(null)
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

	public record Show(IMapMarkerModel Building) : MapInfoPanelBehavior(null)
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

		public IMapMarkerModel Building { get; set; }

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
		public void Deconstruct(out IMapMarkerModel Building)
		{
			Building = null;
		}
	}

	public record ShowInfo(IMapMarkerModel MapMarkerModel) : MapInfoPanelBehavior(null)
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

		public IMapMarkerModel MapMarkerModel { get; set; }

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
		public virtual bool Equals(ShowInfo? other)
		{
			return false;
		}

		[CompilerGenerated]
		protected ShowInfo(ShowInfo original)
			: base(null)
		{
		}

		[CompilerGenerated]
		public void Deconstruct(out IMapMarkerModel MapMarkerModel)
		{
			MapMarkerModel = null;
		}
	}

	public record Hide() : MapInfoPanelBehavior(null)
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
	public virtual bool Equals(MapInfoPanelBehavior? other)
	{
		return false;
	}
}
