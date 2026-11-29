using Models.Models.DamageZoneDestroy;
using Models.Models.DamageZoneInitialize;
using Models.Models.DescriptionModel;
using Models.References.DamageZone;
using Models.Utils.Data.Colliders;

namespace Models.Models.DamageZone;

public class DamageZoneModel
{
	private readonly DescriptionModel<DamageZoneDescription> _descriptionModel;

	public bool IsInitialized => false;

	public DamageZoneDescription Description => null;

	public CollidersIdData CollidersIdData { get; }

	public DamageZoneInitializeModel Initialize { get; }

	public DamageZoneDestroyModel Destroy { get; }
}
