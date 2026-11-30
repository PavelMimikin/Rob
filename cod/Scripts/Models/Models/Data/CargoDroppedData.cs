using System.Runtime.CompilerServices;
using Framework.Replication.Data;
using Framework.Replication.Data.Primitive;
using Models.References.Cargo;

namespace Models.Data
{
	public class CargoDroppedData : CompositeData
	{
		[CompilerGenerated]
		private readonly CargoDescription _003CDescription_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<int> _003CCumulativePoints_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<int> _003CSpawnTickIndex_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<float> _003CX_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<float> _003CY_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<float> _003CZ_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<int> _003CRySector_003Ek__BackingField;

		public CargoDescription Description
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

		public IPrimitiveData<int> SpawnTickIndex
		{
			[CompilerGenerated]
			get
			{
				return _003CSpawnTickIndex_003Ek__BackingField;
			}
		}

		public IPrimitiveData<float> X
		{
			[CompilerGenerated]
			get
			{
				return _003CX_003Ek__BackingField;
			}
		}

		public IPrimitiveData<float> Y
		{
			[CompilerGenerated]
			get
			{
				return _003CY_003Ek__BackingField;
			}
		}

		public IPrimitiveData<float> Z
		{
			[CompilerGenerated]
			get
			{
				return _003CZ_003Ek__BackingField;
			}
		}

		public IPrimitiveData<int> RySector
		{
			[CompilerGenerated]
			get
			{
				return _003CRySector_003Ek__BackingField;
			}
		}

		public CargoDroppedData(CargoDescription description)
		{
		}
	}
}
