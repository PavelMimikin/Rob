using System;
using System.Numerics;
using System.Runtime.CompilerServices;
using Framework.Replication.Enum;
using Models.References.SecurityAlarm;
using Models.Utils.EnumItem;
using References.Attributes;

namespace Models.References.BreakableCollider
{
	[BinarySerializable]
	public class BreakableColliderSetDescription : MyEnumItem
	{
		[CompilerGenerated]
		private readonly int _003CEntityId_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Vector3 _003CPosition_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ReadOnlyEnum<LocationBreakableColliderDescription> _003CBreakableColliders_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Func<LocationSecurityAlarmDescription> _003CSecurityAlarmDescriptionFunc_003Ek__BackingField;

		public int EntityId
		{
			[CompilerGenerated]
			get
			{
				return _003CEntityId_003Ek__BackingField;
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

		public ReadOnlyEnum<LocationBreakableColliderDescription> BreakableColliders
		{
			[CompilerGenerated]
			get
			{
				return _003CBreakableColliders_003Ek__BackingField;
			}
		}

		public Func<LocationSecurityAlarmDescription> SecurityAlarmDescriptionFunc
		{
			[CompilerGenerated]
			get
			{
				return _003CSecurityAlarmDescriptionFunc_003Ek__BackingField;
			}
		}

		public LocationSecurityAlarmDescription SecurityAlarmDescription
		{
			get
			{
				return null;
			}
		}

		public BreakableColliderSetDescription(string id, int index, int entityId, Vector3 position, ReadOnlyEnum<LocationBreakableColliderDescription> breakableColliders, Func<LocationSecurityAlarmDescription> securityAlarmDescriptionFunc)
			: base(null, 0)
		{
		}

		public static BreakableColliderSetDescription New(string id, int index, int entityId, Vector3 position, ReadOnlyEnum<LocationBreakableColliderDescription> breakableColliders, LocationSecurityAlarmDescription securityAlarmDescription)
		{
			return null;
		}
	}
}
