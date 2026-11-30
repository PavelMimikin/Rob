using System;
using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using System.Threading;
using Tripolygon.UModelerX.Runtime.MessagePack.Internal;

namespace Tripolygon.UModelerX.Runtime.MessagePack
{
	public class MessagePackSecurity
	{
		public struct ObjectGraphDepthStep : IDisposable
		{
			private readonly bool active;

			internal ObjectGraphDepthStep(bool active)
			{
				this.active = false;
			}

			public void Dispose()
			{
			}
		}

		private class CollisionResistantHasher<T> : IEqualityComparer<T>, IEqualityComparer
		{
			internal static readonly CollisionResistantHasher<T> Instance;

			public bool Equals(T x, T y)
			{
				return false;
			}

			bool IEqualityComparer.Equals(object x, object y)
			{
				return false;
			}

			public int GetHashCode(object obj)
			{
				return 0;
			}

			public virtual int GetHashCode(T value)
			{
				return 0;
			}
		}

		private class ObjectFallbackEqualityComparer : IEqualityComparer<object>, IEqualityComparer
		{
			private static readonly object[] EmptyObjectArray;

			private static readonly MethodInfo GetHashCollisionResistantEqualityComparerOpenGenericMethod;

			private readonly MessagePackSecurity security;

			private readonly ThreadsafeTypeKeyHashTable<IEqualityComparer> equalityComparerCache;

			internal ObjectFallbackEqualityComparer(MessagePackSecurity security)
			{
			}

			bool IEqualityComparer<object>.Equals(object x, object y)
			{
				return false;
			}

			bool IEqualityComparer.Equals(object x, object y)
			{
				return false;
			}

			public int GetHashCode(object value)
			{
				return 0;
			}
		}

		private class UInt64EqualityComparer : CollisionResistantHasher<ulong>
		{
			internal new static readonly UInt64EqualityComparer Instance;

			public override int GetHashCode(ulong value)
			{
				return 0;
			}
		}

		private class Int64EqualityComparer : CollisionResistantHasher<long>
		{
			internal new static readonly Int64EqualityComparer Instance;

			public override int GetHashCode(long value)
			{
				return 0;
			}
		}

		private class SingleEqualityComparer : CollisionResistantHasher<float>
		{
			internal new static readonly SingleEqualityComparer Instance;

			public override int GetHashCode(float value)
			{
				return 0;
			}
		}

		private class DoubleEqualityComparer : CollisionResistantHasher<double>
		{
			internal new static readonly DoubleEqualityComparer Instance;

			public override int GetHashCode(double value)
			{
				return 0;
			}
		}

		private class GuidEqualityComparer : CollisionResistantHasher<Guid>
		{
			internal new static readonly GuidEqualityComparer Instance;

			public override int GetHashCode(Guid value)
			{
				return 0;
			}
		}

		private class StringEqualityComparer : CollisionResistantHasher<string>
		{
			internal new static readonly StringEqualityComparer Instance;

			public override int GetHashCode(string value)
			{
				return 0;
			}
		}

		private class DateTimeEqualityComparer : CollisionResistantHasher<DateTime>
		{
			internal new static readonly DateTimeEqualityComparer Instance;

			public override int GetHashCode(DateTime value)
			{
				return 0;
			}
		}

		private class DateTimeOffsetEqualityComparer : CollisionResistantHasher<DateTimeOffset>
		{
			internal new static readonly DateTimeOffsetEqualityComparer Instance;

			public override int GetHashCode(DateTimeOffset value)
			{
				return 0;
			}
		}

		private static readonly ThreadLocal<int> ObjectGraphDepth;

		public static readonly MessagePackSecurity TrustedData;

		public static readonly MessagePackSecurity UntrustedData;

		public static MessagePackSecurity Active;

		private readonly ObjectFallbackEqualityComparer objectFallbackEqualityComparer;

		public bool HashCollisionResistant { get; private set; }

		public int MaximumObjectGraphDepth { get; private set; }

		private MessagePackSecurity()
		{
		}

		protected MessagePackSecurity(MessagePackSecurity copyFrom)
		{
		}

		public MessagePackSecurity WithMaximumObjectGraphDepth(int maximumObjectGraphDepth)
		{
			return null;
		}

		public MessagePackSecurity WithHashCollisionResistant(bool hashCollisionResistant)
		{
			return null;
		}

		public IEqualityComparer<T> GetEqualityComparer<T>()
		{
			return null;
		}

		public IEqualityComparer GetEqualityComparer()
		{
			return null;
		}

		protected virtual IEqualityComparer<T> GetHashCollisionResistantEqualityComparer<T>()
		{
			return null;
		}

		public static ObjectGraphDepthStep DepthStep()
		{
			return default(ObjectGraphDepthStep);
		}

		protected virtual IEqualityComparer GetHashCollisionResistantEqualityComparer()
		{
			return null;
		}

		protected virtual MessagePackSecurity Clone()
		{
			return null;
		}
	}
}
