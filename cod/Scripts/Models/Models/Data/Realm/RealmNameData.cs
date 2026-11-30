using System.Runtime.CompilerServices;
using Framework.Replication.Data;
using Framework.Replication.Data.Primitive;

namespace Models.Data.Realm
{
	public class RealmNameData : CompositeData
	{
		[CompilerGenerated]
		private readonly IPrimitiveData<int> _003CFirstWordIndex_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<int> _003CSecondWordIndex_003Ek__BackingField;

		public IPrimitiveData<int> FirstWordIndex
		{
			[CompilerGenerated]
			get
			{
				return _003CFirstWordIndex_003Ek__BackingField;
			}
		}

		public IPrimitiveData<int> SecondWordIndex
		{
			[CompilerGenerated]
			get
			{
				return _003CSecondWordIndex_003Ek__BackingField;
			}
		}
	}
}
