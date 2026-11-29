using Models.Data;
using Models.Models.LootNodeReset;
using Models.Models.LootNodeSteps;
using Models.Models.PrimitiveModel;
using Models.References.Container;
using Models.References.LootNode;

namespace Models.Models.LootNode;

public class LootNodeModel
{
	public LocationLootNodeDescription Description { get; }

	public LootNodeStepsModel StepsModel { get; }

	public IPrimitiveModel<UnlockStateDescription> UnlockState { get; }

	public LootNodeResetModel ResetModel { get; }

	public IPrimitiveModel<bool> IsEmptyModel { get; }

	public LootNodeModel(LootNodeData data, LocationLootNodeDescription description)
	{
	}
}
