using Models.Data;
using Models.Models.PrimitiveModel;
using Models.References.CumulativeObjects;

namespace Models.Models.CumulativeCharger;

public class CumulativeChargerModel
{
	public LocationCumulativeChargerDescription Description { get; }

	public IPrimitiveModel<bool> ChargeReadyModel { get; }

	public CumulativeChargerModel(CumulativeChargerData data, LocationCumulativeChargerDescription description)
	{
	}

	public void Reset()
	{
	}
}
