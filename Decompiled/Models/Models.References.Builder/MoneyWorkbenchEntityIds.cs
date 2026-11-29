using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using Models.References.MoneyWorkbench;

namespace Models.References.Builder;

public record MoneyWorkbenchEntityIds(int ModelEntityId, IReadOnlyDictionary<MoneyWorkbenchSpeedupUpgradeSlotDescription, int> UpgradeSpeedupSlotEntityIds)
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

	public int ModelEntityId { get; set; }

	public IReadOnlyDictionary<MoneyWorkbenchSpeedupUpgradeSlotDescription, int> UpgradeSpeedupSlotEntityIds { get; set; }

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

	[CompilerGenerated]
	public virtual bool Equals(MoneyWorkbenchEntityIds? other)
	{
		return false;
	}

	[CompilerGenerated]
	protected MoneyWorkbenchEntityIds(MoneyWorkbenchEntityIds original)
	{
	}

	[CompilerGenerated]
	public void Deconstruct(out int ModelEntityId, out IReadOnlyDictionary<MoneyWorkbenchSpeedupUpgradeSlotDescription, int> UpgradeSpeedupSlotEntityIds)
	{
		ModelEntityId = default;
		UpgradeSpeedupSlotEntityIds = null;
	}
}
