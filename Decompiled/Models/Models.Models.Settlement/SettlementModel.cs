using System.Collections.Generic;
using Models.Data.Settlement;
using Models.Models.PlotSlot;
using Models.Models.PrimitiveModel;
using Models.References;

namespace Models.Models.Settlement;

public class SettlementModel
{
	private readonly SettlementCommonPartData _commonPartData;

	public IReadOnlyDictionary<PlotSlotDescription, PlotSlotModel> Slots { get; }

	public IPrimitiveModel<int> SpotsPresetIndex { get; }

	public bool HasOwner => false;

	public long OwnerPublicId => 0L;

	public string OwnerNickname => null;

	public string OwnerClanTag => null;

	public bool IsSectorHasOwner => false;

	public bool IsCentralSectorHasOwner => false;

	public SettlementModel(SettlementData settlementData)
	{
	}

	public bool IsOwner(long publicId)
	{
		return false;
	}

	public bool IsSettler(long publicId)
	{
		return false;
	}
}
