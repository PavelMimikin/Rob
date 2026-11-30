using System.Runtime.CompilerServices;
using Framework.Replication.Data;
using Framework.Replication.Data.Primitive;

namespace Models.Data.SettingsOverride.Cars
{
	public class CarBurnoutSettingsOverrideData : CompositeData
	{
		[CompilerGenerated]
		private readonly IPrimitiveData<bool> _003COverrideEnabled_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<float> _003CBurnoutStartMaxLinearVelocity_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<float> _003CBurnoutStartMaxAngularVelocity_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<float> _003CBurnoutMaxLinearVelocity_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<float> _003CBurnoutMaxAngularVelocity_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<float> _003CTorqueAcceleration_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<float> _003CRotationAxisPairFrictionStiffness_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<float> _003COuterFrictionStiffness_003Ek__BackingField;

		public IPrimitiveData<bool> OverrideEnabled
		{
			[CompilerGenerated]
			get
			{
				return _003COverrideEnabled_003Ek__BackingField;
			}
		}

		public IPrimitiveData<float> BurnoutStartMaxLinearVelocity
		{
			[CompilerGenerated]
			get
			{
				return _003CBurnoutStartMaxLinearVelocity_003Ek__BackingField;
			}
		}

		public IPrimitiveData<float> BurnoutStartMaxAngularVelocity
		{
			[CompilerGenerated]
			get
			{
				return _003CBurnoutStartMaxAngularVelocity_003Ek__BackingField;
			}
		}

		public IPrimitiveData<float> BurnoutMaxLinearVelocity
		{
			[CompilerGenerated]
			get
			{
				return _003CBurnoutMaxLinearVelocity_003Ek__BackingField;
			}
		}

		public IPrimitiveData<float> BurnoutMaxAngularVelocity
		{
			[CompilerGenerated]
			get
			{
				return _003CBurnoutMaxAngularVelocity_003Ek__BackingField;
			}
		}

		public IPrimitiveData<float> TorqueAcceleration
		{
			[CompilerGenerated]
			get
			{
				return _003CTorqueAcceleration_003Ek__BackingField;
			}
		}

		public IPrimitiveData<float> RotationAxisPairFrictionStiffness
		{
			[CompilerGenerated]
			get
			{
				return _003CRotationAxisPairFrictionStiffness_003Ek__BackingField;
			}
		}

		public IPrimitiveData<float> OuterFrictionStiffness
		{
			[CompilerGenerated]
			get
			{
				return _003COuterFrictionStiffness_003Ek__BackingField;
			}
		}
	}
}
