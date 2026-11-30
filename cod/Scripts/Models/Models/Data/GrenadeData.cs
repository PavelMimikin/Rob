using System.Numerics;
using System.Runtime.CompilerServices;
using Framework.Replication.Data;
using Framework.Replication.Data.Primitive;
using Models.References.Grenade;

namespace Models.Data
{
	public class GrenadeData : CompositeData
	{
		[CompilerGenerated]
		private readonly GrenadeDescription _003CDescription_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<Vector3> _003CSourcePosition_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<Vector3> _003CSourceVelocity_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<long> _003CSourceTs_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<bool> _003CIsSleeping_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<bool> _003CIsTriggered_003Ek__BackingField;

		[CompilerGenerated]
		private readonly PublicIdData _003COwnerPublicId_003Ek__BackingField;

		public GrenadeDescription Description
		{
			[CompilerGenerated]
			get
			{
				return _003CDescription_003Ek__BackingField;
			}
		}

		public IPrimitiveData<Vector3> SourcePosition
		{
			[CompilerGenerated]
			get
			{
				return _003CSourcePosition_003Ek__BackingField;
			}
		}

		public IPrimitiveData<Vector3> SourceVelocity
		{
			[CompilerGenerated]
			get
			{
				return _003CSourceVelocity_003Ek__BackingField;
			}
		}

		public IPrimitiveData<long> SourceTs
		{
			[CompilerGenerated]
			get
			{
				return _003CSourceTs_003Ek__BackingField;
			}
		}

		public IPrimitiveData<bool> IsSleeping
		{
			[CompilerGenerated]
			get
			{
				return _003CIsSleeping_003Ek__BackingField;
			}
		}

		public IPrimitiveData<bool> IsTriggered
		{
			[CompilerGenerated]
			get
			{
				return _003CIsTriggered_003Ek__BackingField;
			}
		}

		public PublicIdData OwnerPublicId
		{
			[CompilerGenerated]
			get
			{
				return _003COwnerPublicId_003Ek__BackingField;
			}
		}

		public GrenadeData(GrenadeDescription description)
		{
		}
	}
}
