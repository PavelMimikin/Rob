using System;
using System.Numerics;
using System.Runtime.CompilerServices;
using Models.MathUtils;
using Models.References.SecurityAlarm;
using Models.Utils.EnumItem;
using References.Attributes;

namespace Models.References.Camera
{
	[BinarySerializable]
	public class LocationCameraDescription : MyEnumItem
	{
		[CompilerGenerated]
		private readonly int _003CEntityId_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Func<PhysicsCameraDescription> _003CPhysicsDescriptionFunc_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Vector3 _003CPosition_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Quaternion _003COrientation_003Ek__BackingField;

		[CompilerGenerated]
		private readonly OBB[] _003CZoneObbs_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Func<LocationSecurityAlarmDescription> _003CSecurityAlarmFunc_003Ek__BackingField;

		public int EntityId
		{
			[CompilerGenerated]
			get
			{
				return _003CEntityId_003Ek__BackingField;
			}
		}

		public Func<PhysicsCameraDescription> PhysicsDescriptionFunc
		{
			[CompilerGenerated]
			get
			{
				return _003CPhysicsDescriptionFunc_003Ek__BackingField;
			}
		}

		public PhysicsCameraDescription PhysicsDescription
		{
			get
			{
				return null;
			}
		}

		public Vector3 Position
		{
			[CompilerGenerated]
			get
			{
				return _003CPosition_003Ek__BackingField;
			}
		}

		public Quaternion Orientation
		{
			[CompilerGenerated]
			get
			{
				return _003COrientation_003Ek__BackingField;
			}
		}

		public OBB[] ZoneObbs
		{
			[CompilerGenerated]
			get
			{
				return _003CZoneObbs_003Ek__BackingField;
			}
		}

		public Func<LocationSecurityAlarmDescription> SecurityAlarmFunc
		{
			[CompilerGenerated]
			get
			{
				return _003CSecurityAlarmFunc_003Ek__BackingField;
			}
		}

		public LocationSecurityAlarmDescription SecurityAlarm
		{
			get
			{
				return null;
			}
		}

		public LocationCameraDescription(string id, int index, int entityId, Func<PhysicsCameraDescription> physicsDescriptionFunc, Vector3 position, Quaternion orientation, OBB[] zoneObbs, Func<LocationSecurityAlarmDescription> securityAlarmFunc)
			: base(null, 0)
		{
		}

		public static LocationCameraDescription New(string id, int index, int entityId, PhysicsCameraDescription physicsDescription, Vector3 position, Quaternion orientation, OBB[] zoneObbs, LocationSecurityAlarmDescription securityAlarm)
		{
			return null;
		}
	}
}
