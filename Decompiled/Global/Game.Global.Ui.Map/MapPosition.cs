using System;
using System.Runtime.CompilerServices;
using System.Text;
using UnityEngine;

namespace Game.Global.UI.Map;

public abstract record MapPosition
{
	public record ViewPortNormalizedPosition(Vector2 Value) : MapPosition(null)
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

		public Vector2 Value
		{
			[CompilerGenerated]
			get
			{
				//IL_0001: Unknown result type (might be due to invalid IL or missing references)
				return field;
			}
			[CompilerGenerated]
			set
			{
				//IL_0001: Unknown result type (might be due to invalid IL or missing references)
				//IL_0002: Unknown result type (might be due to invalid IL or missing references)
				field = value;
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
		public virtual bool Equals(ViewPortNormalizedPosition? other)
		{
			return false;
		}

		[CompilerGenerated]
		protected ViewPortNormalizedPosition(ViewPortNormalizedPosition original)
			: base(null)
		{
		}

		[CompilerGenerated]
		public void Deconstruct(out Vector2 Value)
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			Value = default;
		}
	}

	public record MapNormalizedPosition(Vector2 Value) : MapPosition(null)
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

		public Vector2 Value
		{
			[CompilerGenerated]
			get
			{
				//IL_0001: Unknown result type (might be due to invalid IL or missing references)
				return field;
			}
			[CompilerGenerated]
			set
			{
				//IL_0001: Unknown result type (might be due to invalid IL or missing references)
				//IL_0002: Unknown result type (might be due to invalid IL or missing references)
				field = value;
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
		public virtual bool Equals(MapNormalizedPosition? other)
		{
			return false;
		}

		[CompilerGenerated]
		protected MapNormalizedPosition(MapNormalizedPosition original)
			: base(null)
		{
		}

		[CompilerGenerated]
		public void Deconstruct(out Vector2 Value)
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			Value = default;
		}
	}

	public record MapContentPosition(Vector2 Value) : MapPosition(null)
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

		public Vector2 Value
		{
			[CompilerGenerated]
			get
			{
				//IL_0001: Unknown result type (might be due to invalid IL or missing references)
				return field;
			}
			[CompilerGenerated]
			set
			{
				//IL_0001: Unknown result type (might be due to invalid IL or missing references)
				//IL_0002: Unknown result type (might be due to invalid IL or missing references)
				field = value;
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
		public virtual bool Equals(MapContentPosition? other)
		{
			return false;
		}

		[CompilerGenerated]
		protected MapContentPosition(MapContentPosition original)
			: base(null)
		{
		}

		[CompilerGenerated]
		public void Deconstruct(out Vector2 Value)
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			Value = default;
		}
	}

	public record ScreenPosition(Vector2 Value) : MapPosition(null)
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

		public Vector2 Value
		{
			[CompilerGenerated]
			get
			{
				//IL_0001: Unknown result type (might be due to invalid IL or missing references)
				return field;
			}
			[CompilerGenerated]
			set
			{
				//IL_0001: Unknown result type (might be due to invalid IL or missing references)
				//IL_0002: Unknown result type (might be due to invalid IL or missing references)
				field = value;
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
		public virtual bool Equals(ScreenPosition? other)
		{
			return false;
		}

		[CompilerGenerated]
		protected ScreenPosition(ScreenPosition original)
			: base(null)
		{
		}

		[CompilerGenerated]
		public void Deconstruct(out Vector2 Value)
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			Value = default;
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
	public virtual bool Equals(MapPosition? other)
	{
		return false;
	}
}
