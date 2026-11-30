using System.Runtime.CompilerServices;
using Framework.Replication.Data;
using Framework.Replication.Data.List;
using Framework.Replication.Data.Primitive;
using Framework.Replication.Data.ReferenceMap;
using Models.References.Cargo;

namespace Models.Data
{
	public class CargoExchangerData : CompositeData
	{
		[CompilerGenerated]
		private readonly LocationCargoExchangerDescription _003CDescription_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<int> _003CCashAmount_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ReferenceMapData<CargoDescription, IPrimitiveData<int>> _003CCargos_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ListData<IPrimitiveData<CargoDescription>> _003CPutCargoQueue_003Ek__BackingField;

		public LocationCargoExchangerDescription Description
		{
			[CompilerGenerated]
			get
			{
				return _003CDescription_003Ek__BackingField;
			}
		}

		public IPrimitiveData<int> CashAmount
		{
			[CompilerGenerated]
			get
			{
				return _003CCashAmount_003Ek__BackingField;
			}
		}

		public ReferenceMapData<CargoDescription, IPrimitiveData<int>> Cargos
		{
			[CompilerGenerated]
			get
			{
				return _003CCargos_003Ek__BackingField;
			}
		}

		public ListData<IPrimitiveData<CargoDescription>> PutCargoQueue
		{
			[CompilerGenerated]
			get
			{
				return _003CPutCargoQueue_003Ek__BackingField;
			}
		}

		public CargoExchangerData(LocationCargoExchangerDescription description)
		{
		}
	}
}
