using Framework.Replication.Data.Primitive;
using Models.Data;
using Models.Models.DefenseBlockPublicDestroy;
using Models.Models.DefenseBlockPublicInitialize;
using Models.Models.DescriptionModel;
using Models.Models.PrimitiveModel;
using Models.References.DefenseBlock;

namespace Models.Models.DefenseBlock;

public class DefenseBlockPublicModel
{
	public bool IsPartiallyRaided => false;

	public DescriptionModel<LocationDefenseBlockDescription> DescriptionModel { get; }

	public IPrimitiveModel<long> RaidLockTs { get; }

	public IPrimitiveModel<bool> IsRaided { get; }

	public IPrimitiveModel<bool> IsSlotsEmpty { get; }

	public DefenseBlockPublicInitializeModel InitializeModel { get; }

	public DefenseBlockPublicDestroyModel DestroyModel { get; }

	public DefenseBlockPublicModel(TimestampData raidLockTs, BoolData isRaided, BoolData isSlotsEmpty)
	{
	}

	public void Repair()
	{
	}
}
