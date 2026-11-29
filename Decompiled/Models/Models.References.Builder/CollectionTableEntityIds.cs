using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using Models.References.Collection;

namespace Models.References.Builder;

public record CollectionTableEntityIds(int ModelEntityId, int RewardEntityId, IReadOnlyDictionary<CollectionTableUpgradeSlotDescription, int> UpgradeSlotsEntityIds)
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

	public int RewardEntityId { get; set; }

	public IReadOnlyDictionary<CollectionTableUpgradeSlotDescription, int> UpgradeSlotsEntityIds { get; set; }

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
	public virtual bool Equals(CollectionTableEntityIds? other)
	{
		return false;
	}

	[CompilerGenerated]
	protected CollectionTableEntityIds(CollectionTableEntityIds original)
	{
	}

	[CompilerGenerated]
	public void Deconstruct(out int ModelEntityId, out int RewardEntityId, out IReadOnlyDictionary<CollectionTableUpgradeSlotDescription, int> UpgradeSlotsEntityIds)
	{
		ModelEntityId = default;
		RewardEntityId = default;
		UpgradeSlotsEntityIds = null;
	}
}
