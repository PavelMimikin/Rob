using Framework.Replication.Data;
using Framework.Replication.Data.List;
using Framework.Replication.Data.Primitive;
using Framework.Replication.Data.ReferenceMap;
using Models.References.Cargo;

namespace Models.Data;

public class CargoExchangerData : CompositeData
{
	public LocationCargoExchangerDescription Description { get; }

	public IPrimitiveData<int> CashAmount { get; }

	public ReferenceMapData<CargoDescription, IPrimitiveData<int>> Cargos { get; }

	public ListData<IPrimitiveData<CargoDescription>> PutCargoQueue { get; }

	public CargoExchangerData(LocationCargoExchangerDescription description)
	{
	}
}
