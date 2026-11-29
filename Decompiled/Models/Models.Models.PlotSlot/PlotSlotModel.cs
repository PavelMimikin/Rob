using Models.Data.Settlement;
using Models.Models.SettlementPlotBaseModel;
using Models.References;

namespace Models.Models.PlotSlot;

public class PlotSlotModel : global::Models.Models.SettlementPlotBaseModel.SettlementPlotBaseModel, ISettlementPlotBaseModel
{
	private readonly SettlementPlotCommonPartData _commonPartData;

	private readonly SettlementPlotClientPartData _clientPartData;

	public PlotSlotDescription PlotSlotDescription { get; }

	public int SpotIndex => 0;

	public bool IsLocked => false;

	public bool IsReservedForMove => false;

	public bool HasOwner => false;

	public long OwnerPublicId => 0L;

	public string OwnerNickname => null;

	public string OwnerClanId => null;

	public string OwnerClanName => null;

	public string OwnerClanTag => null;

	public bool HasLockedSpot => false;

	public int LockedSpotIndex => 0;

	public bool IsPlotUnderConstruction => false;

	public bool IsBlockingColliderActive => false;

	public bool CanSpawn => false;

	public PlotSlotModel(PlotSlotDescription plotSlotDescription, PlotSlotData plotSlotData)
		: base(null, null)
	{
	}

	public bool IsOwner(long publicId)
	{
		return false;
	}
}
