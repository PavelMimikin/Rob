using System;
using System.Runtime.CompilerServices;
using System.Text;
using Game.Targets;
using UnityEngine.Localization;

namespace Game.Battle.Target
{
	public class TargetLocalizedItem : TargetName, IEquatable<TargetLocalizedItem>
	{
		[System.Runtime.CompilerServices.Nullable(1)]
		[CompilerGenerated]
		protected override Type EqualityContract
		{
			[System.Runtime.CompilerServices.NullableContext(1)]
			[CompilerGenerated]
			get
			{
				return null;
			}
		}

		public LocalizedString Item { get; set; }

		public TargetLocalizedItem(LocalizedString Item)
			: base(null)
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
		protected override bool PrintMembers(StringBuilder builder)
		{
			return false;
		}

		[System.Runtime.CompilerServices.NullableContext(2)]
		[CompilerGenerated]
		public static bool operator !=(TargetLocalizedItem left, TargetLocalizedItem right)
		{
			return false;
		}

		[System.Runtime.CompilerServices.NullableContext(2)]
		[CompilerGenerated]
		public static bool operator ==(TargetLocalizedItem left, TargetLocalizedItem right)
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
		public sealed override bool Equals(TargetName other)
		{
			return false;
		}

		[System.Runtime.CompilerServices.NullableContext(2)]
		[CompilerGenerated]
		public virtual bool Equals(TargetLocalizedItem other)
		{
			return false;
		}

		[CompilerGenerated]
		protected TargetLocalizedItem([System.Runtime.CompilerServices.Nullable(1)] TargetLocalizedItem original)
			: base(null)
		{
		}

		[CompilerGenerated]
		public void Deconstruct(out LocalizedString Item)
		{
			Item = null;
		}
	}
}
