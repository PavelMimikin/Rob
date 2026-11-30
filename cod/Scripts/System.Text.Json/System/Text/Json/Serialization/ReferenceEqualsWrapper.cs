using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;

namespace System.Text.Json.Serialization
{
	[IsReadOnly]
	internal struct ReferenceEqualsWrapper : IEquatable<ReferenceEqualsWrapper>
	{
		private readonly object _object;

		public ReferenceEqualsWrapper(object obj)
		{
			_object = null;
		}

		public override bool Equals([System.Diagnostics.CodeAnalysis.NotNullWhen(true)] object obj)
		{
			return false;
		}

		public bool Equals(ReferenceEqualsWrapper obj)
		{
			return false;
		}

		public override int GetHashCode()
		{
			return 0;
		}
	}
}
