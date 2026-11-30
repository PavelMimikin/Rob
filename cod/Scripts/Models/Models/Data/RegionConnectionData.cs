using System.Runtime.CompilerServices;
using Framework.Replication.Data;
using Framework.Replication.Data.Primitive;

namespace Models.Data
{
	public class RegionConnectionData : CompositeData
	{
		[CompilerGenerated]
		private readonly IPrimitiveData<string> _003CHost_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<int> _003CPort_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<string> _003CToken_003Ek__BackingField;

		public IPrimitiveData<string> Host
		{
			[CompilerGenerated]
			get
			{
				return _003CHost_003Ek__BackingField;
			}
		}

		public IPrimitiveData<int> Port
		{
			[CompilerGenerated]
			get
			{
				return _003CPort_003Ek__BackingField;
			}
		}

		public IPrimitiveData<string> Token
		{
			[CompilerGenerated]
			get
			{
				return _003CToken_003Ek__BackingField;
			}
		}
	}
}
