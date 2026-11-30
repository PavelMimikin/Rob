using System.Runtime.CompilerServices;
using Framework.Replication.Data;
using Framework.Replication.Data.Primitive;
using Models.References.Cargo;

namespace Models.Data.Settlement.CargoOpenWorkbench
{
	public class CargoOpenWorkbenchSlotPublicData : CompositeData
	{
		[CompilerGenerated]
		private readonly IPrimitiveData<CargoDescription> _003CCargo_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<int> _003CCumulativePoints_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<long> _003CEndTs_003Ek__BackingField;

		public IPrimitiveData<CargoDescription> Cargo
		{
			[CompilerGenerated]
			get
			{
				return _003CCargo_003Ek__BackingField;
			}
		}

		public IPrimitiveData<int> CumulativePoints
		{
			[CompilerGenerated]
			get
			{
				return _003CCumulativePoints_003Ek__BackingField;
			}
		}

		public IPrimitiveData<long> EndTs
		{
			[CompilerGenerated]
			get
			{
				return _003CEndTs_003Ek__BackingField;
			}
		}

		public CargoOpenWorkbenchSlotPublicData()
		{
		}

		public CargoOpenWorkbenchSlotPublicData(CargoOpenWorkbenchSlotDatabaseData slotDatabaseData)
		{
		}
	}
}
