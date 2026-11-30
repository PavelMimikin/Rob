using System;
using System.Runtime.CompilerServices;
using System.Text;
using Game.Targets;
using Models.References.Inventory;

namespace Game.Battle.Target
{
	public class TargetItemWithRarity : TargetName, IEquatable<TargetItemWithRarity>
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

		public TargetName Item { get; set; }

		public RarityItem Rarity { get; set; }

		public TargetItemWithRarity(TargetName Item, RarityItem Rarity)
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
		public static bool operator !=(TargetItemWithRarity left, TargetItemWithRarity right)
		{
			return false;
		}

		[System.Runtime.CompilerServices.NullableContext(2)]
		[CompilerGenerated]
		public static bool operator ==(TargetItemWithRarity left, TargetItemWithRarity right)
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
		public virtual bool Equals(TargetItemWithRarity other)
		{
			return false;
		}

		[CompilerGenerated]
		protected TargetItemWithRarity([System.Runtime.CompilerServices.Nullable(1)] TargetItemWithRarity original)
			: base(null)
		{
		}

		[CompilerGenerated]
		public void Deconstruct(out TargetName Item, out RarityItem Rarity)
		{
			Item = null;
			Rarity = default(RarityItem);
		}
	}
}
