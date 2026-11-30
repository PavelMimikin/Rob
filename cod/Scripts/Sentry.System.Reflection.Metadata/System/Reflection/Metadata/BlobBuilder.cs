using System.Collections;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Diagnostics;
using System.IO;
using System.Runtime.CompilerServices;

namespace System.Reflection.Metadata
{
	[NullableContext(1)]
	[Nullable(0)]
	[DebuggerDisplay("{GetDebuggerDisplay(),nq}")]
	internal class BlobBuilder
	{
		[NullableContext(0)]
		internal struct Chunks : IEnumerable<BlobBuilder>, IEnumerable, IEnumerator<BlobBuilder>, IEnumerator, IDisposable
		{
			private readonly BlobBuilder _head;

			private BlobBuilder _next;

			private BlobBuilder _currentOpt;

			[Nullable(1)]
			object IEnumerator.Current
			{
				get
				{
					return null;
				}
			}

			[Nullable(1)]
			public BlobBuilder Current
			{
				[NullableContext(1)]
				get
				{
					return null;
				}
			}

			[NullableContext(1)]
			internal Chunks(BlobBuilder builder)
			{
				_head = null;
				_next = null;
				_currentOpt = null;
			}

			public bool MoveNext()
			{
				return false;
			}

			public void Reset()
			{
			}

			void IDisposable.Dispose()
			{
			}

			public Chunks GetEnumerator()
			{
				return default(Chunks);
			}

			IEnumerator<BlobBuilder> IEnumerable<BlobBuilder>.GetEnumerator()
			{
				return null;
			}

			IEnumerator IEnumerable.GetEnumerator()
			{
				return null;
			}
		}

		[NullableContext(0)]
		public struct Blobs : IEnumerable<Blob>, IEnumerable, IEnumerator<Blob>, IEnumerator, IDisposable
		{
			private Chunks _chunks;

			[Nullable(1)]
			object IEnumerator.Current
			{
				get
				{
					return null;
				}
			}

			public Blob Current
			{
				get
				{
					return default(Blob);
				}
			}

			[NullableContext(1)]
			internal Blobs(BlobBuilder builder)
			{
				_chunks = default(Chunks);
			}

			public bool MoveNext()
			{
				return false;
			}

			public void Reset()
			{
			}

			void IDisposable.Dispose()
			{
			}

			public Blobs GetEnumerator()
			{
				return default(Blobs);
			}

			IEnumerator<Blob> IEnumerable<Blob>.GetEnumerator()
			{
				return null;
			}

			IEnumerator IEnumerable.GetEnumerator()
			{
				return null;
			}
		}

		internal const int DefaultChunkSize = 256;

		internal const int MinChunkSize = 16;

		private BlobBuilder _nextOrPrevious;

		private int _previousLengthOrFrozenSuffixLengthDelta;

		private byte[] _buffer;

		private uint _length;

		private const uint IsFrozenMask = 2147483648u;

		private BlobBuilder FirstChunk
		{
			get
			{
				return null;
			}
		}

		private bool IsHead
		{
			get
			{
				return false;
			}
		}

		private int Length
		{
			get
			{
				return 0;
			}
		}

		private uint FrozenLength
		{
			get
			{
				return 0u;
			}
		}

		public int Count
		{
			get
			{
				return 0;
			}
		}

		private int PreviousLength
		{
			get
			{
				return 0;
			}
			set
			{
			}
		}

		protected int FreeBytes
		{
			get
			{
				return 0;
			}
		}

		protected internal int ChunkCapacity
		{
			get
			{
				return 0;
			}
		}

		public BlobBuilder(int capacity = 256)
		{
		}

		protected virtual BlobBuilder AllocateChunk(int minimalSize)
		{
			return null;
		}

		protected virtual void FreeChunk()
		{
		}

		public void Clear()
		{
		}

		protected void Free()
		{
		}

		internal void ClearChunk()
		{
		}

		private void CheckInvariants()
		{
		}

		internal Chunks GetChunks()
		{
			return default(Chunks);
		}

		public Blobs GetBlobs()
		{
			return default(Blobs);
		}

		public bool ContentEquals(BlobBuilder other)
		{
			return false;
		}

		public byte[] ToArray()
		{
			return null;
		}

		public byte[] ToArray(int start, int byteCount)
		{
			return null;
		}

		[NullableContext(0)]
		public System.Collections.Immutable.ImmutableArray<byte> ToImmutableArray()
		{
			return default(System.Collections.Immutable.ImmutableArray<byte>);
		}

		[NullableContext(0)]
		public System.Collections.Immutable.ImmutableArray<byte> ToImmutableArray(int start, int byteCount)
		{
			return default(System.Collections.Immutable.ImmutableArray<byte>);
		}

		public void WriteContentTo(Stream destination)
		{
		}

		public void WriteContentTo(ref BlobWriter destination)
		{
		}

		public void WriteContentTo(BlobBuilder destination)
		{
		}

		public void LinkPrefix(BlobBuilder prefix)
		{
		}

		public void LinkSuffix(BlobBuilder suffix)
		{
		}

		private void AddLength(int value)
		{
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		private void Expand(int newLength)
		{
		}

		public Blob ReserveBytes(int byteCount)
		{
			return default(Blob);
		}

		private int ReserveBytesImpl(int byteCount)
		{
			return 0;
		}

		private int ReserveBytesPrimitive(int byteCount)
		{
			return 0;
		}

		public void WriteBytes(byte value, int byteCount)
		{
		}

		[NullableContext(0)]
		public unsafe void WriteBytes(byte* buffer, int byteCount)
		{
		}

		private unsafe void WriteBytesUnchecked(byte* buffer, int byteCount)
		{
		}

		public int TryWriteBytes(Stream source, int byteCount)
		{
			return 0;
		}

		[NullableContext(0)]
		public void WriteBytes(System.Collections.Immutable.ImmutableArray<byte> buffer)
		{
		}

		[NullableContext(0)]
		public void WriteBytes(System.Collections.Immutable.ImmutableArray<byte> buffer, int start, int byteCount)
		{
		}

		public void WriteBytes(byte[] buffer)
		{
		}

		public void WriteBytes(byte[] buffer, int start, int byteCount)
		{
		}

		public void PadTo(int position)
		{
		}

		public void Align(int alignment)
		{
		}

		public void WriteBoolean(bool value)
		{
		}

		public void WriteByte(byte value)
		{
		}

		public void WriteSByte(sbyte value)
		{
		}

		public void WriteDouble(double value)
		{
		}

		public void WriteSingle(float value)
		{
		}

		public void WriteInt16(short value)
		{
		}

		public void WriteUInt16(ushort value)
		{
		}

		public void WriteInt16BE(short value)
		{
		}

		public void WriteUInt16BE(ushort value)
		{
		}

		public void WriteInt32BE(int value)
		{
		}

		public void WriteUInt32BE(uint value)
		{
		}

		public void WriteInt32(int value)
		{
		}

		public void WriteUInt32(uint value)
		{
		}

		public void WriteInt64(long value)
		{
		}

		public void WriteUInt64(ulong value)
		{
		}

		public void WriteDecimal(decimal value)
		{
		}

		public void WriteGuid(Guid value)
		{
		}

		public void WriteDateTime(DateTime value)
		{
		}

		public void WriteReference(int reference, bool isSmall)
		{
		}

		public void WriteUTF16(char[] value)
		{
		}

		public void WriteUTF16(string value)
		{
		}

		[NullableContext(2)]
		public void WriteSerializedString(string value)
		{
		}

		public void WriteUserString(string value)
		{
		}

		public void WriteUTF8(string value, bool allowUnpairedSurrogates = true)
		{
		}

		internal void WriteUTF8(string str, int start, int length, bool allowUnpairedSurrogates, bool prependSize)
		{
		}

		public void WriteCompressedSignedInteger(int value)
		{
		}

		public void WriteCompressedInteger(int value)
		{
		}

		[NullableContext(2)]
		public void WriteConstant(object value)
		{
		}

		internal string GetDebuggerDisplay()
		{
			return null;
		}

		private static string Display(byte[] bytes, int length)
		{
			return null;
		}
	}
}
