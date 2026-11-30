using System;
using System.Runtime.CompilerServices;
using System.Text;
using UnityEngine;

namespace Game.Global.UI.Map
{
	[System.Runtime.CompilerServices.NullableContext(1)]
	[System.Runtime.CompilerServices.Nullable(0)]
	public abstract class MapPosition : IEquatable<MapPosition>
	{
		[System.Runtime.CompilerServices.Nullable(0)]
		public class ViewPortNormalizedPosition : MapPosition, IEquatable<ViewPortNormalizedPosition>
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

			public Vector2 Value { get; set; }

			public ViewPortNormalizedPosition(Vector2 Value)
				: base(null)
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
			public static bool operator !=(ViewPortNormalizedPosition left, ViewPortNormalizedPosition right)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public static bool operator ==(ViewPortNormalizedPosition left, ViewPortNormalizedPosition right)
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
			public sealed override bool Equals(MapPosition other)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public virtual bool Equals(ViewPortNormalizedPosition other)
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
				Value = default(Vector2);
			}
		}

		[System.Runtime.CompilerServices.Nullable(0)]
		public class MapNormalizedPosition : MapPosition, IEquatable<MapNormalizedPosition>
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

			public Vector2 Value { get; set; }

			public MapNormalizedPosition(Vector2 Value)
				: base(null)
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
			public static bool operator !=(MapNormalizedPosition left, MapNormalizedPosition right)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public static bool operator ==(MapNormalizedPosition left, MapNormalizedPosition right)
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
			public sealed override bool Equals(MapPosition other)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public virtual bool Equals(MapNormalizedPosition other)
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
				Value = default(Vector2);
			}
		}

		[System.Runtime.CompilerServices.Nullable(0)]
		public class MapContentPosition : MapPosition, IEquatable<MapContentPosition>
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

			public Vector2 Value { get; set; }

			public MapContentPosition(Vector2 Value)
				: base(null)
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
			public static bool operator !=(MapContentPosition left, MapContentPosition right)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public static bool operator ==(MapContentPosition left, MapContentPosition right)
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
			public sealed override bool Equals(MapPosition other)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public virtual bool Equals(MapContentPosition other)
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
				Value = default(Vector2);
			}
		}

		[System.Runtime.CompilerServices.Nullable(0)]
		public class ScreenPosition : MapPosition, IEquatable<ScreenPosition>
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

			public Vector2 Value { get; set; }

			public ScreenPosition(Vector2 Value)
				: base(null)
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
			public static bool operator !=(ScreenPosition left, ScreenPosition right)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public static bool operator ==(ScreenPosition left, ScreenPosition right)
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
			public sealed override bool Equals(MapPosition other)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public virtual bool Equals(ScreenPosition other)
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
				Value = default(Vector2);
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
		protected virtual bool PrintMembers(StringBuilder builder)
		{
			return false;
		}

		[System.Runtime.CompilerServices.NullableContext(2)]
		[CompilerGenerated]
		public static bool operator !=(MapPosition left, MapPosition right)
		{
			return false;
		}

		[System.Runtime.CompilerServices.NullableContext(2)]
		[CompilerGenerated]
		public static bool operator ==(MapPosition left, MapPosition right)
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
		public virtual bool Equals(MapPosition other)
		{
			return false;
		}

		[CompilerGenerated]
		protected MapPosition(MapPosition original)
		{
		}

		protected MapPosition()
		{
		}
	}
}
