using System;
using System.Runtime.CompilerServices;
using System.Text;
using Game.Targets;
using Models.References.Inventory;
using UnityEngine.Localization.SmartFormat.PersistentVariables;

namespace Game.Battle.Target
{
	public class TargetParameterizedNameItem : TargetName, IEquatable<TargetParameterizedNameItem>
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

		public IVariable FirstVariable { get; set; }

		public IVariable SecondVariable { get; set; }

		public RarityItem Rarity { get; set; }

		public TargetParameterizedNameItem(IVariable FirstVariable, IVariable SecondVariable, RarityItem Rarity = RarityItem.NoRare)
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
		public static bool operator !=(TargetParameterizedNameItem left, TargetParameterizedNameItem right)
		{
			return false;
		}

		[System.Runtime.CompilerServices.NullableContext(2)]
		[CompilerGenerated]
		public static bool operator ==(TargetParameterizedNameItem left, TargetParameterizedNameItem right)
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
		public virtual bool Equals(TargetParameterizedNameItem other)
		{
			return false;
		}

		[CompilerGenerated]
		protected TargetParameterizedNameItem([System.Runtime.CompilerServices.Nullable(1)] TargetParameterizedNameItem original)
			: base(null)
		{
		}

		[CompilerGenerated]
		public void Deconstruct(out IVariable FirstVariable, out IVariable SecondVariable, out RarityItem Rarity)
		{
			FirstVariable = null;
			SecondVariable = null;
			Rarity = default(RarityItem);
		}
	}
}
