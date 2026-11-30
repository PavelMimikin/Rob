using System.Runtime.CompilerServices;

namespace Game.Global.Analytics.Tpm.Certificates
{
	[IsReadOnly]
	public struct DerElement
	{
		public const byte SequenceTag = 48;

		public const byte BooleanTag = 1;

		public const byte BitStringTag = 3;

		public const byte OctetStringTag = 4;

		public const byte ObjectIdentifierTag = 6;

		private const int MaxLengthBytes = 3;

		[CompilerGenerated]
		private readonly byte _003CTag_003Ek__BackingField;

		[CompilerGenerated]
		private readonly int _003COffset_003Ek__BackingField;

		[CompilerGenerated]
		private readonly int _003CContentOffset_003Ek__BackingField;

		[CompilerGenerated]
		private readonly int _003CContentLength_003Ek__BackingField;

		public byte Tag
		{
			[CompilerGenerated]
			get
			{
				return _003CTag_003Ek__BackingField;
			}
		}

		public int Offset
		{
			[CompilerGenerated]
			get
			{
				return _003COffset_003Ek__BackingField;
			}
		}

		public int ContentOffset
		{
			[CompilerGenerated]
			get
			{
				return _003CContentOffset_003Ek__BackingField;
			}
		}

		public int ContentLength
		{
			[CompilerGenerated]
			get
			{
				return _003CContentLength_003Ek__BackingField;
			}
		}

		public int End
		{
			get
			{
				return 0;
			}
		}

		public int TotalLength
		{
			get
			{
				return 0;
			}
		}

		private DerElement(byte tag, int offset, int contentOffset, int contentLength)
		{
			_003CTag_003Ek__BackingField = 0;
			_003COffset_003Ek__BackingField = 0;
			_003CContentOffset_003Ek__BackingField = 0;
			_003CContentLength_003Ek__BackingField = 0;
		}

		public static bool TryRead(byte[] data, int offset, int limit, out DerElement element)
		{
			element = default(DerElement);
			return false;
		}

		public bool ContentEquals(byte[] data, DerElement other)
		{
			return false;
		}
	}
}
