using System.Runtime.CompilerServices;
using Framework.Replication.Data;
using Framework.Replication.Data.Primitive;
using Models.References.Container;

namespace Models.Data
{
	public class LootNodeData : CompositeData
	{
		[CompilerGenerated]
		private readonly IPrimitiveData<int> _003CSteps_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<UnlockStateDescription> _003CUnlockState_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<bool> _003CIsEmpty_003Ek__BackingField;

		public IPrimitiveData<int> Steps
		{
			[CompilerGenerated]
			get
			{
				return _003CSteps_003Ek__BackingField;
			}
		}

		public IPrimitiveData<UnlockStateDescription> UnlockState
		{
			[CompilerGenerated]
			get
			{
				return _003CUnlockState_003Ek__BackingField;
			}
		}

		public IPrimitiveData<bool> IsEmpty
		{
			[CompilerGenerated]
			get
			{
				return _003CIsEmpty_003Ek__BackingField;
			}
		}
	}
}
