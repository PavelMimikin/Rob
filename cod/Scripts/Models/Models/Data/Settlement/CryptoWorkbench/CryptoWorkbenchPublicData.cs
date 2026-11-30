using System.Runtime.CompilerServices;
using Framework.Replication.Data;
using Framework.Replication.Data.Primitive;
using Models.References.CryptoFarm;

namespace Models.Data.Settlement.CryptoWorkbench
{
	public class CryptoWorkbenchPublicData : CompositeData
	{
		[CompilerGenerated]
		private readonly IPrimitiveData<CryptoWorkbenchDescription> _003CDescription_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<bool> _003CIsActive_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<bool> _003CIsSlotsEmpty_003Ek__BackingField;

		public IPrimitiveData<CryptoWorkbenchDescription> Description
		{
			[CompilerGenerated]
			get
			{
				return _003CDescription_003Ek__BackingField;
			}
		}

		public IPrimitiveData<bool> IsActive
		{
			[CompilerGenerated]
			get
			{
				return _003CIsActive_003Ek__BackingField;
			}
		}

		public IPrimitiveData<bool> IsSlotsEmpty
		{
			[CompilerGenerated]
			get
			{
				return _003CIsSlotsEmpty_003Ek__BackingField;
			}
		}

		public CryptoWorkbenchPublicData()
		{
		}

		public CryptoWorkbenchPublicData(CryptoWorkbenchDatabaseData cryptoWorkbenchDatabaseData)
		{
		}
	}
}
