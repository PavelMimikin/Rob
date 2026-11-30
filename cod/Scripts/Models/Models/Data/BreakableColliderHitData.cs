using System.Runtime.CompilerServices;
using Framework.Replication.Data;
using Framework.Replication.Data.Primitive;
using Models.References.BreakableCollider;

namespace Models.Data
{
	public class BreakableColliderHitData : CompositeData
	{
		[CompilerGenerated]
		private readonly IPrimitiveData<int> _003CLocalPositionX_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<int> _003CLocalPositionY_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<int> _003CLocalPositionZ_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<int> _003CLocalDirectionX_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<int> _003CLocalDirectionY_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<int> _003CLocalDirectionZ_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<BreakableColliderHitTypeDescription> _003CType_003Ek__BackingField;

		public IPrimitiveData<int> LocalPositionX
		{
			[CompilerGenerated]
			get
			{
				return _003CLocalPositionX_003Ek__BackingField;
			}
		}

		public IPrimitiveData<int> LocalPositionY
		{
			[CompilerGenerated]
			get
			{
				return _003CLocalPositionY_003Ek__BackingField;
			}
		}

		public IPrimitiveData<int> LocalPositionZ
		{
			[CompilerGenerated]
			get
			{
				return _003CLocalPositionZ_003Ek__BackingField;
			}
		}

		public IPrimitiveData<int> LocalDirectionX
		{
			[CompilerGenerated]
			get
			{
				return _003CLocalDirectionX_003Ek__BackingField;
			}
		}

		public IPrimitiveData<int> LocalDirectionY
		{
			[CompilerGenerated]
			get
			{
				return _003CLocalDirectionY_003Ek__BackingField;
			}
		}

		public IPrimitiveData<int> LocalDirectionZ
		{
			[CompilerGenerated]
			get
			{
				return _003CLocalDirectionZ_003Ek__BackingField;
			}
		}

		public IPrimitiveData<BreakableColliderHitTypeDescription> Type
		{
			[CompilerGenerated]
			get
			{
				return _003CType_003Ek__BackingField;
			}
		}
	}
}
