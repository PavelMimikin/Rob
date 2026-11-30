using System;
using System.Runtime.CompilerServices;
using References.Attributes;

namespace Models.Models.Realm
{
	[IsReadOnly]
	[BinarySerializable]
	public struct RealmVersion : IComparable<RealmVersion>, IEquatable<RealmVersion>
	{
		public const int EmptyRaw = -1;

		public const int MinRaw = -1;

		public const int MaxRaw = int.MaxValue;

		public static readonly RealmVersion Empty;

		public static readonly RealmVersion Min;

		public static readonly RealmVersion Max;

		[CompilerGenerated]
		private readonly int _003CValue_003Ek__BackingField;

		public int Value
		{
			[CompilerGenerated]
			get
			{
				return _003CValue_003Ek__BackingField;
			}
		}

		public RealmVersion(int value)
		{
			_003CValue_003Ek__BackingField = 0;
		}

		public int CompareTo(RealmVersion other)
		{
			return 0;
		}

		public bool Equals(RealmVersion other)
		{
			return false;
		}

		[System.Runtime.CompilerServices.NullableContext(2)]
		public override bool Equals(object obj)
		{
			return false;
		}

		public override int GetHashCode()
		{
			return 0;
		}

		public static bool operator ==(RealmVersion left, RealmVersion right)
		{
			return false;
		}

		public static bool operator !=(RealmVersion left, RealmVersion right)
		{
			return false;
		}

		public static bool operator <(RealmVersion left, RealmVersion right)
		{
			return false;
		}

		public static bool operator >(RealmVersion left, RealmVersion right)
		{
			return false;
		}

		public static bool operator <=(RealmVersion left, RealmVersion right)
		{
			return false;
		}

		public static bool operator >=(RealmVersion left, RealmVersion right)
		{
			return false;
		}

		[System.Runtime.CompilerServices.NullableContext(1)]
		public override string ToString()
		{
			return null;
		}
	}
}
