using System;
using System.Runtime.InteropServices;

namespace UnityEngine.Timeline
{
	[Serializable]
	[StructLayout(LayoutKind.Explicit)]
	internal struct ObjectId : IEquatable<ObjectId>, IComparable<ObjectId>
	{
		[FieldOffset(0)]
		[SerializeField]
		private EntityId m_Data;

		[FieldOffset(0)]
		private int m_IntData;

		public static readonly ObjectId InvalidId;

		internal ObjectId(EntityId data)
		{
			//IL_0003: Unknown result type (might be due to invalid IL or missing references)
			//IL_0009: Unknown result type (might be due to invalid IL or missing references)
			//IL_000a: Unknown result type (might be due to invalid IL or missing references)
			m_Data = default(EntityId);
			m_IntData = 0;
		}

		public static implicit operator ObjectId(EntityId entityId)
		{
			return default(ObjectId);
		}

		public static implicit operator EntityId(ObjectId objectId)
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			return default(EntityId);
		}

		public static implicit operator int(ObjectId objectId)
		{
			return 0;
		}

		public static implicit operator ObjectId(int instanceId)
		{
			return default(ObjectId);
		}

		public override bool Equals(object obj)
		{
			return false;
		}

		public bool Equals(ObjectId other)
		{
			return false;
		}

		public int CompareTo(ObjectId other)
		{
			return 0;
		}

		public static bool operator ==(ObjectId left, ObjectId right)
		{
			return false;
		}

		public static bool operator !=(ObjectId left, ObjectId right)
		{
			return false;
		}

		public static bool operator <(ObjectId left, ObjectId right)
		{
			return false;
		}

		public static bool operator >(ObjectId left, ObjectId right)
		{
			return false;
		}

		public static bool operator <=(ObjectId left, ObjectId right)
		{
			return false;
		}

		public static bool operator >=(ObjectId left, ObjectId right)
		{
			return false;
		}

		public override int GetHashCode()
		{
			return 0;
		}
	}
}
