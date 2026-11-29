using Framework.Ecs.Message;
using Framework.Replication.Data.Primitive;
using Models.References.Builder;

namespace Models.Messages;

public class CheatAddSettlementBaseMessage : Message
{
	private readonly IPrimitiveData<int> _spotIndex;

	private readonly IPrimitiveData<MainBuildingDescription> _mainBuilding;

	private readonly IPrimitiveData<CompoundWallDescription> _compoundWall;

	private readonly IPrimitiveData<OutbuildingDescription> _outbuilding0;

	private readonly IPrimitiveData<OutbuildingDescription> _outbuilding1;

	private readonly IPrimitiveData<bool> _useFullFillingPreset;

	public int SpotIndex => 0;

	public MainBuildingDescription MainBuilding => null;

	public CompoundWallDescription CompoundWall => null;

	public OutbuildingDescription Outbuilding0 => null;

	public OutbuildingDescription Outbuilding1 => null;

	public bool UseFullFillingPreset => false;

	public override string Type => null;

	public CheatAddSettlementBaseMessage(int spotIndex, MainBuildingDescription mainBuilding, CompoundWallDescription compoundWall, OutbuildingDescription outbuilding0, OutbuildingDescription outbuilding1, bool useFullFillingPreset)
	{
	}

	public CheatAddSettlementBaseMessage()
	{
	}
}
