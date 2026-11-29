using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using Models.References.CryptoFarm;

namespace Models.References.Builder;

public record CryptoWorkbenchEntityIds(int PublicModelEntityId, int PrivateModelEntityId, IReadOnlyDictionary<CryptoWorkbenchVideoCardSlotDescription, int> VideoCardSlotsEntityIds, IReadOnlyDictionary<CryptoWorkbenchEfficiencyUpgradeSlotDescription, int> CoolingSlotsEntityIds, IReadOnlyDictionary<CryptoWorkbenchSpeedupUpgradeSlotDescription, int> SpeedupSlotsEntityIds)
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

	public int PublicModelEntityId { get; set; }

	public int PrivateModelEntityId { get; set; }

	public IReadOnlyDictionary<CryptoWorkbenchVideoCardSlotDescription, int> VideoCardSlotsEntityIds { get; set; }

	public IReadOnlyDictionary<CryptoWorkbenchEfficiencyUpgradeSlotDescription, int> CoolingSlotsEntityIds { get; set; }

	public IReadOnlyDictionary<CryptoWorkbenchSpeedupUpgradeSlotDescription, int> SpeedupSlotsEntityIds { get; set; }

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
	public virtual bool Equals(CryptoWorkbenchEntityIds? other)
	{
		return false;
	}

	[CompilerGenerated]
	protected CryptoWorkbenchEntityIds(CryptoWorkbenchEntityIds original)
	{
	}

	[CompilerGenerated]
	public void Deconstruct(out int PublicModelEntityId, out int PrivateModelEntityId, out IReadOnlyDictionary<CryptoWorkbenchVideoCardSlotDescription, int> VideoCardSlotsEntityIds, out IReadOnlyDictionary<CryptoWorkbenchEfficiencyUpgradeSlotDescription, int> CoolingSlotsEntityIds, out IReadOnlyDictionary<CryptoWorkbenchSpeedupUpgradeSlotDescription, int> SpeedupSlotsEntityIds)
	{
		PublicModelEntityId = default;
		PrivateModelEntityId = default;
		VideoCardSlotsEntityIds = null;
		CoolingSlotsEntityIds = null;
		SpeedupSlotsEntityIds = null;
	}
}
