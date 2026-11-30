using System.Runtime.CompilerServices;
using Framework.Replication.Data;
using Framework.Replication.Data.Primitive;
using Models.References.Cargo;

namespace Models.Data
{
	public class CargoData : CompositeData
	{
		[CompilerGenerated]
		private readonly IPrimitiveData<CargoDescription> _003CDescription_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<int> _003CCumulativePoints_003Ek__BackingField;

		public IPrimitiveData<CargoDescription> Description
		{
			[CompilerGenerated]
			get
			{
				return _003CDescription_003Ek__BackingField;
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
	}
}
