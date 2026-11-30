using System;
using System.Runtime.CompilerServices;

namespace Sentry.Internal
{
	[IsReadOnly]
	internal struct DataCategory : IEnumeration<DataCategory>, IEquatable<DataCategory>, IComparable<DataCategory>, IEnumeration, IComparable
	{
		public static DataCategory Attachment;

		public static DataCategory Default;

		public static DataCategory Error;

		public static DataCategory Feedback;

		public static DataCategory Internal;

		public static DataCategory Security;

		public static DataCategory Session;

		public static DataCategory Span;

		public static DataCategory Transaction;

		public static DataCategory Profile;

		[Nullable(1)]
		private readonly string _value;

		[Nullable(1)]
		string IEnumeration.Value
		{
			[NullableContext(1)]
			get
			{
				return null;
			}
		}

		[NullableContext(1)]
		public DataCategory(string value)
		{
			_value = null;
		}

		public int CompareTo(DataCategory other)
		{
			return 0;
		}

		[NullableContext(2)]
		public int CompareTo(object obj)
		{
			return 0;
		}

		public bool Equals(DataCategory other)
		{
			return false;
		}

		[NullableContext(2)]
		public override bool Equals(object obj)
		{
			return false;
		}

		public override int GetHashCode()
		{
			return 0;
		}

		[NullableContext(1)]
		public override string ToString()
		{
			return null;
		}
	}
}
