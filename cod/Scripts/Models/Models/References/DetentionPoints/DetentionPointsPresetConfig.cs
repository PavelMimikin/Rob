using System;
using System.Runtime.CompilerServices;
using System.Text;

namespace Models.References.DetentionPoints
{
	[System.Runtime.CompilerServices.NullableContext(1)]
	[System.Runtime.CompilerServices.Nullable(0)]
	public class DetentionPointsPresetConfig : IEquatable<DetentionPointsPresetConfig>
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

		public int MaxAmount { get; set; }

		public DetentionPointsPresetConfig(int MaxAmount)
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
		public static bool operator !=(DetentionPointsPresetConfig left, DetentionPointsPresetConfig right)
		{
			return false;
		}

		[System.Runtime.CompilerServices.NullableContext(2)]
		[CompilerGenerated]
		public static bool operator ==(DetentionPointsPresetConfig left, DetentionPointsPresetConfig right)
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
		public virtual bool Equals(DetentionPointsPresetConfig other)
		{
			return false;
		}

		[CompilerGenerated]
		protected DetentionPointsPresetConfig(DetentionPointsPresetConfig original)
		{
		}

		[CompilerGenerated]
		public void Deconstruct(out int MaxAmount)
		{
			MaxAmount = default(int);
		}
	}
}
