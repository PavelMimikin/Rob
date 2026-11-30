using System.Runtime.CompilerServices;
using Framework.Replication.Data;
using Framework.Replication.Data.Primitive;

namespace Models.Data
{
	public class SafeClosePanelData : CompositeData
	{
		[CompilerGenerated]
		private readonly IPrimitiveData<bool> _003CIsInProcess_003Ek__BackingField;

		public IPrimitiveData<bool> IsInProcess
		{
			[CompilerGenerated]
			get
			{
				return _003CIsInProcess_003Ek__BackingField;
			}
		}
	}
}
