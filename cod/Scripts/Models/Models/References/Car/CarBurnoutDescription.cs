using System.Runtime.CompilerServices;
using Models.Utils.EnumItem;
using References.Attributes;

namespace Models.References.Car
{
	[BinarySerializable]
	public class CarBurnoutDescription : MyEnumItem
	{
		[CompilerGenerated]
		private readonly float _003CBurnoutStartMaxLinearVelocity_003Ek__BackingField;

		[CompilerGenerated]
		private readonly float _003CBurnoutStartMaxAngularVelocity_003Ek__BackingField;

		[CompilerGenerated]
		private readonly float _003CBurnoutMaxLinearVelocity_003Ek__BackingField;

		[CompilerGenerated]
		private readonly float _003CBurnoutMaxAngularVelocity_003Ek__BackingField;

		[CompilerGenerated]
		private readonly float _003CBurnoutStartMaxLinearVelocitySqr_003Ek__BackingField;

		[CompilerGenerated]
		private readonly float _003CBurnoutStartMaxAngularVelocitySqr_003Ek__BackingField;

		[CompilerGenerated]
		private readonly float _003CBurnoutMaxLinearVelocitySqr_003Ek__BackingField;

		[CompilerGenerated]
		private readonly float _003CBurnoutMaxAngularVelocitySqr_003Ek__BackingField;

		[CompilerGenerated]
		private readonly float _003CTorqueAcceleration_003Ek__BackingField;

		[CompilerGenerated]
		private readonly float _003CRotationAxisPairFrictionStiffness_003Ek__BackingField;

		[CompilerGenerated]
		private readonly float _003COuterFrictionStiffness_003Ek__BackingField;

		public float BurnoutStartMaxLinearVelocity
		{
			[CompilerGenerated]
			get
			{
				return _003CBurnoutStartMaxLinearVelocity_003Ek__BackingField;
			}
		}

		public float BurnoutStartMaxAngularVelocity
		{
			[CompilerGenerated]
			get
			{
				return _003CBurnoutStartMaxAngularVelocity_003Ek__BackingField;
			}
		}

		public float BurnoutMaxLinearVelocity
		{
			[CompilerGenerated]
			get
			{
				return _003CBurnoutMaxLinearVelocity_003Ek__BackingField;
			}
		}

		public float BurnoutMaxAngularVelocity
		{
			[CompilerGenerated]
			get
			{
				return _003CBurnoutMaxAngularVelocity_003Ek__BackingField;
			}
		}

		public float BurnoutStartMaxLinearVelocitySqr
		{
			[CompilerGenerated]
			get
			{
				return _003CBurnoutStartMaxLinearVelocitySqr_003Ek__BackingField;
			}
		}

		public float BurnoutStartMaxAngularVelocitySqr
		{
			[CompilerGenerated]
			get
			{
				return _003CBurnoutStartMaxAngularVelocitySqr_003Ek__BackingField;
			}
		}

		public float BurnoutMaxLinearVelocitySqr
		{
			[CompilerGenerated]
			get
			{
				return _003CBurnoutMaxLinearVelocitySqr_003Ek__BackingField;
			}
		}

		public float BurnoutMaxAngularVelocitySqr
		{
			[CompilerGenerated]
			get
			{
				return _003CBurnoutMaxAngularVelocitySqr_003Ek__BackingField;
			}
		}

		public float TorqueAcceleration
		{
			[CompilerGenerated]
			get
			{
				return _003CTorqueAcceleration_003Ek__BackingField;
			}
		}

		public float RotationAxisPairFrictionStiffness
		{
			[CompilerGenerated]
			get
			{
				return _003CRotationAxisPairFrictionStiffness_003Ek__BackingField;
			}
		}

		public float OuterFrictionStiffness
		{
			[CompilerGenerated]
			get
			{
				return _003COuterFrictionStiffness_003Ek__BackingField;
			}
		}

		public CarBurnoutDescription(string id, int index, float burnoutStartMaxLinearVelocity, float burnoutStartMaxAngularVelocity, float burnoutMaxLinearVelocity, float burnoutMaxAngularVelocity, float torqueAcceleration, float rotationAxisPairFrictionStiffness, float outerFrictionStiffness)
			: base(null, 0)
		{
		}
	}
}
