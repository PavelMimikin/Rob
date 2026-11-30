using System.Runtime.CompilerServices;
using Framework.Replication.Data;
using Framework.Replication.Data.Primitive;
using Models.References.Access;

namespace Models.Data
{
	public class AccessEntityData : CompositeData
	{
		[CompilerGenerated]
		private readonly LocationAccessEntityDescription _003CDescription_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<long> _003CAccessGrantEndTs_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<bool> _003CIsAccessGranted_003Ek__BackingField;

		public LocationAccessEntityDescription Description
		{
			[CompilerGenerated]
			get
			{
				return _003CDescription_003Ek__BackingField;
			}
		}

		public IPrimitiveData<long> AccessGrantEndTs
		{
			[CompilerGenerated]
			get
			{
				return _003CAccessGrantEndTs_003Ek__BackingField;
			}
		}

		public IPrimitiveData<bool> IsAccessGranted
		{
			[CompilerGenerated]
			get
			{
				return _003CIsAccessGranted_003Ek__BackingField;
			}
		}

		public AccessEntityData(LocationAccessEntityDescription description)
		{
		}
	}
}
