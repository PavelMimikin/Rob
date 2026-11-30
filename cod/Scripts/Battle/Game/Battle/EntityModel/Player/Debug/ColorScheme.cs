using System;
using System.Runtime.CompilerServices;
using System.Text;
using UnityEngine;

namespace Game.Battle.EntityModel.Player.Debug
{
	[System.Runtime.CompilerServices.NullableContext(1)]
	[System.Runtime.CompilerServices.Nullable(0)]
	public class ColorScheme : IEquatable<ColorScheme>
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

		public Color Trace { get; set; }

		public Color HitMarker { get; set; }

		public Color HitBoxShapes { get; set; }

		public ColorScheme(Color Trace, Color HitMarker, Color HitBoxShapes)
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
		public static bool operator !=(ColorScheme left, ColorScheme right)
		{
			return false;
		}

		[System.Runtime.CompilerServices.NullableContext(2)]
		[CompilerGenerated]
		public static bool operator ==(ColorScheme left, ColorScheme right)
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
		public virtual bool Equals(ColorScheme other)
		{
			return false;
		}

		[CompilerGenerated]
		protected ColorScheme(ColorScheme original)
		{
		}

		[CompilerGenerated]
		public void Deconstruct(out Color Trace, out Color HitMarker, out Color HitBoxShapes)
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			//IL_000f: Unknown result type (might be due to invalid IL or missing references)
			Trace = default(Color);
			HitMarker = default(Color);
			HitBoxShapes = default(Color);
		}
	}
}
