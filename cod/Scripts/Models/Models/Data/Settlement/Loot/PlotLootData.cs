using System.Runtime.CompilerServices;
using Framework.Replication.Data;
using Framework.Replication.Data.Primitive;

namespace Models.Data.Settlement.Loot
{
	public class PlotLootData : CompositeData
	{
		[CompilerGenerated]
		private readonly IPrimitiveData<long> _003CRemoveTs_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<float> _003CX_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<float> _003CY_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<float> _003CZ_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<bool> _003CHasCargo_003Ek__BackingField;

		public IPrimitiveData<long> RemoveTs
		{
			[CompilerGenerated]
			get
			{
				return _003CRemoveTs_003Ek__BackingField;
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

		public IPrimitiveData<bool> HasCargo
		{
			[CompilerGenerated]
			get
			{
				return _003CHasCargo_003Ek__BackingField;
			}
		}

		public PlotLootData()
		{
		}

		public PlotLootData(IPrimitiveData<long> removeTs)
		{
		}
	}
}
