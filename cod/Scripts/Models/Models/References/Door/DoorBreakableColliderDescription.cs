using System;
using System.Numerics;
using System.Runtime.CompilerServices;
using Models.References.BreakableCollider;
using Models.Utils.EnumItem;
using References.Attributes;

namespace Models.References.Door
{
	[BinarySerializable]
	public class DoorBreakableColliderDescription : MyEnumItem
	{
		[CompilerGenerated]
		private readonly int _003CUserType_003Ek__BackingField;

		[CompilerGenerated]
		private readonly float _003CWidth_003Ek__BackingField;

		[CompilerGenerated]
		private readonly float _003CHeight_003Ek__BackingField;

		[CompilerGenerated]
		private readonly float _003CLength_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Vector3 _003CLocalPosition_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Quaternion _003CLocalRotation_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Func<BreakableColliderDescription> _003CBreakableColliderFunc_003Ek__BackingField;

		public int UserType
		{
			[CompilerGenerated]
			get
			{
				return _003CUserType_003Ek__BackingField;
			}
		}

		public float Width
		{
			[CompilerGenerated]
			get
			{
				return _003CWidth_003Ek__BackingField;
			}
		}

		public float Height
		{
			[CompilerGenerated]
			get
			{
				return _003CHeight_003Ek__BackingField;
			}
		}

		public float Length
		{
			[CompilerGenerated]
			get
			{
				return _003CLength_003Ek__BackingField;
			}
		}

		public Vector3 LocalPosition
		{
			[CompilerGenerated]
			get
			{
				return _003CLocalPosition_003Ek__BackingField;
			}
		}

		public Quaternion LocalRotation
		{
			[CompilerGenerated]
			get
			{
				return _003CLocalRotation_003Ek__BackingField;
			}
		}

		public Func<BreakableColliderDescription> BreakableColliderFunc
		{
			[CompilerGenerated]
			get
			{
				return _003CBreakableColliderFunc_003Ek__BackingField;
			}
		}

		public BreakableColliderDescription BreakableCollider
		{
			get
			{
				return null;
			}
		}

		public DoorBreakableColliderDescription(string id, int index, int userType, float width, float height, float length, Vector3 localPosition, Quaternion localRotation, Func<BreakableColliderDescription> breakableColliderFunc)
			: base(null, 0)
		{
		}
	}
}
