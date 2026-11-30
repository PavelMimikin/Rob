using System.Runtime.CompilerServices;

namespace System.Reflection.Metadata
{
	internal struct SignatureHeader : IEquatable<SignatureHeader>
	{
		private readonly byte _rawValue;

		public const byte CallingConventionOrKindMask = 15;

		private const byte maxCallingConvention = 5;

		public byte RawValue
		{
			get
			{
				return 0;
			}
		}

		public SignatureCallingConvention CallingConvention
		{
			get
			{
				return SignatureCallingConvention.Default;
			}
		}

		public SignatureKind Kind
		{
			get
			{
				return SignatureKind.Method;
			}
		}

		public SignatureAttributes Attributes
		{
			get
			{
				return SignatureAttributes.None;
			}
		}

		public bool HasExplicitThis
		{
			get
			{
				return false;
			}
		}

		public bool IsInstance
		{
			get
			{
				return false;
			}
		}

		public bool IsGeneric
		{
			get
			{
				return false;
			}
		}

		public SignatureHeader(byte rawValue)
		{
			_rawValue = 0;
		}

		public SignatureHeader(SignatureKind kind, SignatureCallingConvention convention, SignatureAttributes attributes)
		{
			_rawValue = 0;
		}

		[NullableContext(2)]
		public override bool Equals(object obj)
		{
			return false;
		}

		public bool Equals(SignatureHeader other)
		{
			return false;
		}

		public override int GetHashCode()
		{
			return 0;
		}

		public static bool operator ==(SignatureHeader left, SignatureHeader right)
		{
			return false;
		}

		public static bool operator !=(SignatureHeader left, SignatureHeader right)
		{
			return false;
		}

		[NullableContext(1)]
		public override string ToString()
		{
			return null;
		}
	}
}
