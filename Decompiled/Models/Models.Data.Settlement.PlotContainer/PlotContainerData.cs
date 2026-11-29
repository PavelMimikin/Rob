using Framework.Replication.Data;
using Framework.Replication.Data.Primitive;

namespace Models.Data.Settlement.PlotContainer;

public class PlotContainerData : CompositeData
{
	public IPrimitiveData<bool> IsOpened { get; }

	public IPrimitiveData<bool> IsEmpty { get; }

	public BreachEntityData BreachEntityData { get; }

	public PlotContainerData(BreachEntityData breachEntityData)
	{
	}
}
