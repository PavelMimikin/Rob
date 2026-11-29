using Models.Data.HoldingCell;
using Models.Models.HoldingCellDestroy;
using Models.Models.HoldingCellInitialize;
using Models.Models.HoldingCellSpawnPoint;
using Models.Models.PrimitiveModel;
using Models.References.HoldingCell;

namespace Models.Models.HoldingCell;

public class HoldingCellModel
{
	public int Id { get; }

	public HoldingCellDescription Description { get; }

	public HoldingCellInitializeModel Initialize { get; }

	public HoldingCellDestroyModel Destroy { get; }

	public HoldingCellSpawnPointModel SpawnPointInside { get; }

	public HoldingCellSpawnPointModel SpawnPointOutside { get; }

	public IPrimitiveModel<long> LastReleaseTs { get; }

	public HoldingCellModel(int id, HoldingCellData data)
	{
	}
}
