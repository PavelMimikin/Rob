using Framework.Replication.Data;
using Framework.Replication.Data.Primitive;
using Models.References.CargoProductionWorkbench;

namespace Models.Data.Settlement;

public class PlotOutbuildingSlotClientData : CompositeData
{
	public IPrimitiveData<CargoProductionWorkbenchRecipeDescription> CargoProductionWorkbenchActiveRecipe { get; }
}
