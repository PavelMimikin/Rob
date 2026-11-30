using System.Runtime.CompilerServices;
using Framework.Replication.Data;
using Framework.Replication.Data.Primitive;

namespace Models.Data
{
	public class CharacterControllerData : CompositeData
	{
		[CompilerGenerated]
		private readonly IPrimitiveData<float> _003CLastInputVelocityX_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<float> _003CLastInputVelocityY_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<float> _003CLastInputVelocityZ_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<float> _003CAirVelocityY_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<float> _003CAirControlVelocityX_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<float> _003CAirControlVelocityZ_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<float> _003CCapsuleColliderRadius_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<float> _003CCapsuleColliderLength_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<float> _003CCapsuleColliderDistanceToGround_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<byte> _003CStuckInFallingStateCounter_003Ek__BackingField;

		public IPrimitiveData<float> LastInputVelocityX
		{
			[CompilerGenerated]
			get
			{
				return _003CLastInputVelocityX_003Ek__BackingField;
			}
		}

		public IPrimitiveData<float> LastInputVelocityY
		{
			[CompilerGenerated]
			get
			{
				return _003CLastInputVelocityY_003Ek__BackingField;
			}
		}

		public IPrimitiveData<float> LastInputVelocityZ
		{
			[CompilerGenerated]
			get
			{
				return _003CLastInputVelocityZ_003Ek__BackingField;
			}
		}

		public IPrimitiveData<float> AirVelocityY
		{
			[CompilerGenerated]
			get
			{
				return _003CAirVelocityY_003Ek__BackingField;
			}
		}

		public IPrimitiveData<float> AirControlVelocityX
		{
			[CompilerGenerated]
			get
			{
				return _003CAirControlVelocityX_003Ek__BackingField;
			}
		}

		public IPrimitiveData<float> AirControlVelocityZ
		{
			[CompilerGenerated]
			get
			{
				return _003CAirControlVelocityZ_003Ek__BackingField;
			}
		}

		public IPrimitiveData<float> CapsuleColliderRadius
		{
			[CompilerGenerated]
			get
			{
				return _003CCapsuleColliderRadius_003Ek__BackingField;
			}
		}

		public IPrimitiveData<float> CapsuleColliderLength
		{
			[CompilerGenerated]
			get
			{
				return _003CCapsuleColliderLength_003Ek__BackingField;
			}
		}

		public IPrimitiveData<float> CapsuleColliderDistanceToGround
		{
			[CompilerGenerated]
			get
			{
				return _003CCapsuleColliderDistanceToGround_003Ek__BackingField;
			}
		}

		public IPrimitiveData<byte> StuckInFallingStateCounter
		{
			[CompilerGenerated]
			get
			{
				return _003CStuckInFallingStateCounter_003Ek__BackingField;
			}
		}
	}
}
