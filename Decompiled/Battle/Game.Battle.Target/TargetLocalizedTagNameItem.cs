using System;
using System.Runtime.CompilerServices;
using System.Text;
using Game.Targets;
using Models.Models.BattleCharacterSlots;

namespace Game.Battle.Target;

public record TargetLocalizedTagNameItem(BattleCharacterSlotModel BattleCharacterSlotModel) : TargetName(null)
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

	public BattleCharacterSlotModel BattleCharacterSlotModel { get; set; }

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
	public virtual bool Equals(TargetLocalizedTagNameItem? other)
	{
		return false;
	}

	[CompilerGenerated]
	protected TargetLocalizedTagNameItem(TargetLocalizedTagNameItem original)
		: base(null)
	{
	}

	[CompilerGenerated]
	public void Deconstruct(out BattleCharacterSlotModel BattleCharacterSlotModel)
	{
		BattleCharacterSlotModel = null;
	}
}
