using System.Runtime.CompilerServices;
using Framework.Replication.Data;
using Framework.Replication.Data.Primitive;

namespace Models.Data
{
	public class SafeDoorData : CompositeData
	{
		[CompilerGenerated]
		private readonly IPrimitiveData<bool> _003CIsUnlocked_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<long> _003CUnlockEndTs_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<bool> _003CIsWaitingForTransition_003Ek__BackingField;

		public IPrimitiveData<bool> IsUnlocked
		{
			[CompilerGenerated]
			get
			{
				return _003CIsUnlocked_003Ek__BackingField;
			}
		}

		public IPrimitiveData<long> UnlockEndTs
		{
			[CompilerGenerated]
			get
			{
				return _003CUnlockEndTs_003Ek__BackingField;
			}
		}

		public IPrimitiveData<bool> IsWaitingForTransition
		{
			[CompilerGenerated]
			get
			{
				return _003CIsWaitingForTransition_003Ek__BackingField;
			}
		}
	}
}
