using System.Runtime.CompilerServices;
using Models.References.Utils;
using Models.Utils.EnumItem;
using References.Attributes;

namespace Models.References.Car
{
	[BinarySerializable]
	public class CarSteeringDescription : MyEnumItem
	{
		[CompilerGenerated]
		private readonly float _003CMaxSteeringAngle_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Curve _003CMaxSteeringAngleBySignedLinearVelocityAlongZRatioCurve_003Ek__BackingField;

		[CompilerGenerated]
		private readonly float _003CSteeringAngleChangeSpeed_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Curve _003CSteeringAngleChangeSpeedBySignedLinearVelocityAlongZRatioCurve_003Ek__BackingField;

		public float MaxSteeringAngle
		{
			[CompilerGenerated]
			get
			{
				return _003CMaxSteeringAngle_003Ek__BackingField;
			}
		}

		public Curve MaxSteeringAngleBySignedLinearVelocityAlongZRatioCurve
		{
			[CompilerGenerated]
			get
			{
				return _003CMaxSteeringAngleBySignedLinearVelocityAlongZRatioCurve_003Ek__BackingField;
			}
		}

		public float SteeringAngleChangeSpeed
		{
			[CompilerGenerated]
			get
			{
				return _003CSteeringAngleChangeSpeed_003Ek__BackingField;
			}
		}

		public Curve SteeringAngleChangeSpeedBySignedLinearVelocityAlongZRatioCurve
		{
			[CompilerGenerated]
			get
			{
				return _003CSteeringAngleChangeSpeedBySignedLinearVelocityAlongZRatioCurve_003Ek__BackingField;
			}
		}

		public CarSteeringDescription(string id, int index, float maxSteeringAngle, Curve maxSteeringAngleBySignedLinearVelocityAlongZRatioCurve, float steeringAngleChangeSpeed, Curve steeringAngleChangeSpeedBySignedLinearVelocityAlongZRatioCurve)
			: base(null, 0)
		{
		}
	}
}
