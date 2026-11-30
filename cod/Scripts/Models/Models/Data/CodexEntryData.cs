using System.Runtime.CompilerServices;
using Framework.Replication.Data;
using Framework.Replication.Data.Primitive;

namespace Models.Data
{
	public class CodexEntryData : CompositeData
	{
		[CompilerGenerated]
		private readonly IPrimitiveData<bool> _003CIsStarted_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<bool> _003CIsFinished_003Ek__BackingField;

		public IPrimitiveData<bool> IsStarted
		{
			[CompilerGenerated]
			get
			{
				return _003CIsStarted_003Ek__BackingField;
			}
		}

		public IPrimitiveData<bool> IsFinished
		{
			[CompilerGenerated]
			get
			{
				return _003CIsFinished_003Ek__BackingField;
			}
		}
	}
}
