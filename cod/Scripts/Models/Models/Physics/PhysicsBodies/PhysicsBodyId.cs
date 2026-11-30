using System;
using System.Runtime.CompilerServices;
using Models.Physics.Types;
using References.Attributes;

namespace Models.Physics.PhysicsBodies
{
	[IsReadOnly]
	[BinarySerializable]
	public struct PhysicsBodyId : IEquatable<PhysicsBodyId>
	{
		public readonly int Value;

		public readonly PhysicsBodyIdType Type;

		private const int _nullValue = -1;

		private const PhysicsBodyIdType _nullType = PhysicsBodyIdType.BakedStatic;

		public static readonly PhysicsBodyId Null;

		public bool IsValid
		{
			get
			{
				return false;
			}
		}

		public bool IsNull
		{
			get
			{
				return false;
			}
		}

		public PhysicsBodyId(int value, PhysicsBodyIdType type)
		{
			Value = 0;
			Type = PhysicsBodyIdType.BakedStatic;
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static bool operator ==(PhysicsBodyId left, PhysicsBodyId right)
		{
			return false;
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static bool operator !=(PhysicsBodyId left, PhysicsBodyId right)
		{
			return false;
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public bool Equals(PhysicsBodyId other)
		{
			return false;
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public override bool Equals(object obj)
		{
			return false;
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public override int GetHashCode()
		{
			return 0;
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public override string ToString()
		{
			return null;
		}
	}
}
