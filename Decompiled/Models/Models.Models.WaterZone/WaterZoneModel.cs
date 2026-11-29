using Models.Models.DescriptionModel;
using Models.Models.WaterZoneDestroy;
using Models.Models.WaterZoneInitialize;
using Models.References.Water;
using Models.Utils.Data.Colliders;

namespace Models.Models.WaterZone;

public class WaterZoneModel
{
	private readonly DescriptionModel<WaterZoneEntityDescription> _descriptionModel;

	public bool IsInitialized => false;

	public int Id => 0;

	public WaterZoneDescription Description => null;

	public CollidersIdData CollidersIdData { get; }

	public WaterZoneInitializeModel Initialize { get; }

	public WaterZoneDestroyModel Destroy { get; }
}
