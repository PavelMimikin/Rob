using System;
using System.Runtime.CompilerServices;
using System.Text;
using Game.Targets;
using Models.Models.BattleCharacterSlots;

namespace Game.Battle.Target
{
	public class TargetLocalizedTagNameItem : TargetName, IEquatable<TargetLocalizedTagNameItem>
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

		public BattleCharacterSlotModel BattleCharacterSlotModel { get; set; }

		public TargetLocalizedTagNameItem(BattleCharacterSlotModel BattleCharacterSlotModel)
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
		public static bool operator !=(TargetLocalizedTagNameItem left, TargetLocalizedTagNameItem right)
		{
			return false;
		}

		[System.Runtime.CompilerServices.NullableContext(2)]
		[CompilerGenerated]
		public static bool operator ==(TargetLocalizedTagNameItem left, TargetLocalizedTagNameItem right)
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
		public virtual bool Equals(TargetLocalizedTagNameItem other)
		{
			return false;
		}

		[CompilerGenerated]
		protected TargetLocalizedTagNameItem([System.Runtime.CompilerServices.Nullable(1)] TargetLocalizedTagNameItem original)
			: base(null)
		{
		}

		[CompilerGenerated]
		public void Deconstruct(out BattleCharacterSlotModel BattleCharacterSlotModel)
		{
			BattleCharacterSlotModel = null;
		}
	}
}
