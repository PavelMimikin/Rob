using System.Runtime.CompilerServices;
using Framework.Replication.Data;
using Framework.Replication.Data.Primitive;

namespace Models.Data
{
	public class CrimesData : CompositeData
	{
		[CompilerGenerated]
		private readonly IPrimitiveData<int> _003CKillsCount_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<int> _003CExchangedCargoCount_003Ek__BackingField;

		public IPrimitiveData<int> KillsCount
		{
			[CompilerGenerated]
			get
			{
				return _003CKillsCount_003Ek__BackingField;
			}
		}

		public IPrimitiveData<int> ExchangedCargoCount
		{
			[CompilerGenerated]
			get
			{
				return _003CExchangedCargoCount_003Ek__BackingField;
			}
		}
	}
}
