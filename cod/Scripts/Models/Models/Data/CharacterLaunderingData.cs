using System.Runtime.CompilerServices;
using Framework.Replication.Data;
using Framework.Replication.Data.Primitive;

namespace Models.Data
{
	public class CharacterLaunderingData : CompositeData
	{
		[CompilerGenerated]
		private readonly IPrimitiveData<int> _003CDirtyAmount_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<int> _003CCleanAmount_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<long> _003CLastTickTs_003Ek__BackingField;

		public IPrimitiveData<int> DirtyAmount
		{
			[CompilerGenerated]
			get
			{
				return _003CDirtyAmount_003Ek__BackingField;
			}
		}

		public IPrimitiveData<int> CleanAmount
		{
			[CompilerGenerated]
			get
			{
				return _003CCleanAmount_003Ek__BackingField;
			}
		}

		public IPrimitiveData<long> LastTickTs
		{
			[CompilerGenerated]
			get
			{
				return _003CLastTickTs_003Ek__BackingField;
			}
		}
	}
}
