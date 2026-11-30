using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Unity.Collections.LowLevel.Unsafe;
using UnityEngine.Scripting.APIUpdating;

namespace Unity.Collections
{
	[MovedFrom(true, "Unity.Networking.Transport", "Unity.Networking.Transport", null)]
	[GenerateTestsForBurstCompatibility]
	public struct DataStreamWriter
	{
		private struct StreamData
		{
			public unsafe byte* buffer;

			public int length;

			public int capacity;

			public ulong bitBuffer;

			public int bitIndex;

			public int failedWrites;
		}

		[NativeDisableUnsafePtrRestriction]
		private StreamData m_Data;

		public IntPtr m_SendHandleData;

		public static bool IsLittleEndian
		{
			get
			{
				return false;
			}
		}

		public bool IsCreated
		{
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			[IsReadOnly]
			get
			{
				return false;
			}
		}

		public bool HasFailedWrites
		{
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			[IsReadOnly]
			get
			{
				return false;
			}
		}

		public int Capacity
		{
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			[IsReadOnly]
			get
			{
				return 0;
			}
		}

		public int Length
		{
			get
			{
				return 0;
			}
		}

		public int LengthInBits
		{
			get
			{
				return 0;
			}
		}

		public DataStreamWriter(int length, AllocatorManager.AllocatorHandle allocator)
		{
			m_Data = default(StreamData);
			m_SendHandleData = (IntPtr)0;
		}

		public DataStreamWriter(NativeArray<byte> data)
		{
			m_Data = default(StreamData);
			m_SendHandleData = (IntPtr)0;
		}

		public unsafe DataStreamWriter(byte* data, int length)
		{
			m_Data = default(StreamData);
			m_SendHandleData = (IntPtr)0;
		}

		public NativeArray<byte> AsNativeArray()
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			return default(NativeArray<byte>);
		}

		private static void Initialize(out DataStreamWriter self, NativeArray<byte> data)
		{
			self = default(DataStreamWriter);
		}

		private static short ByteSwap(short val)
		{
			return 0;
		}

		private static int ByteSwap(int val)
		{
			return 0;
		}

		private void SyncBitData()
		{
		}

		public void Flush()
		{
		}

		private unsafe bool WriteBytesInternal(byte* data, int bytes)
		{
			return false;
		}

		public bool WriteByte(byte value)
		{
			return false;
		}

		public bool WriteBytes(NativeArray<byte> value)
		{
			return false;
		}

		public bool WriteBytes(Span<byte> value)
		{
			return false;
		}

		public bool WriteShort(short value)
		{
			return false;
		}

		public bool WriteUShort(ushort value)
		{
			return false;
		}

		public bool WriteInt(int value)
		{
			return false;
		}

		public bool WriteUInt(uint value)
		{
			return false;
		}

		public bool WriteLong(long value)
		{
			return false;
		}

		public bool WriteULong(ulong value)
		{
			return false;
		}

		public bool WriteShortNetworkByteOrder(short value)
		{
			return false;
		}

		public bool WriteUShortNetworkByteOrder(ushort value)
		{
			return false;
		}

		public bool WriteIntNetworkByteOrder(int value)
		{
			return false;
		}

		public bool WriteUIntNetworkByteOrder(uint value)
		{
			return false;
		}

		public bool WriteFloat(float value)
		{
			return false;
		}

		public bool WriteDouble(double value)
		{
			return false;
		}

		private void FlushBits()
		{
		}

		private void WriteRawBitsInternal(uint value, int numbits)
		{
		}

		public bool WriteRawBits(uint value, int numbits)
		{
			return false;
		}

		public bool WritePackedUInt(uint value, [In][IsReadOnly] ref StreamCompressionModel model)
		{
			return false;
		}

		public bool WritePackedULong(ulong value, [In][IsReadOnly] ref StreamCompressionModel model)
		{
			return false;
		}

		public bool WritePackedInt(int value, [In][IsReadOnly] ref StreamCompressionModel model)
		{
			return false;
		}

		public bool WritePackedLong(long value, [In][IsReadOnly] ref StreamCompressionModel model)
		{
			return false;
		}

		public bool WritePackedFloat(float value, [In][IsReadOnly] ref StreamCompressionModel model)
		{
			return false;
		}

		public bool WritePackedDouble(double value, [In][IsReadOnly] ref StreamCompressionModel model)
		{
			return false;
		}

		public bool WritePackedUIntDelta(uint value, uint baseline, [In][IsReadOnly] ref StreamCompressionModel model)
		{
			return false;
		}

		public bool WritePackedIntDelta(int value, int baseline, [In][IsReadOnly] ref StreamCompressionModel model)
		{
			return false;
		}

		public bool WritePackedLongDelta(long value, long baseline, [In][IsReadOnly] ref StreamCompressionModel model)
		{
			return false;
		}

		public bool WritePackedULongDelta(ulong value, ulong baseline, [In][IsReadOnly] ref StreamCompressionModel model)
		{
			return false;
		}

		public bool WritePackedFloatDelta(float value, float baseline, [In][IsReadOnly] ref StreamCompressionModel model)
		{
			return false;
		}

		public bool WritePackedDoubleDelta(double value, double baseline, [In][IsReadOnly] ref StreamCompressionModel model)
		{
			return false;
		}

		public bool WriteFixedString32(FixedString32Bytes str)
		{
			return false;
		}

		public bool WriteFixedString64(FixedString64Bytes str)
		{
			return false;
		}

		public bool WriteFixedString128(FixedString128Bytes str)
		{
			return false;
		}

		public bool WriteFixedString512(FixedString512Bytes str)
		{
			return false;
		}

		public bool WriteFixedString4096(FixedString4096Bytes str)
		{
			return false;
		}

		public bool WritePackedFixedString32Delta(FixedString32Bytes str, FixedString32Bytes baseline, [In][IsReadOnly] ref StreamCompressionModel model)
		{
			return false;
		}

		public bool WritePackedFixedString64Delta(FixedString64Bytes str, FixedString64Bytes baseline, [In][IsReadOnly] ref StreamCompressionModel model)
		{
			return false;
		}

		public bool WritePackedFixedString128Delta(FixedString128Bytes str, FixedString128Bytes baseline, [In][IsReadOnly] ref StreamCompressionModel model)
		{
			return false;
		}

		public bool WritePackedFixedString512Delta(FixedString512Bytes str, FixedString512Bytes baseline, [In][IsReadOnly] ref StreamCompressionModel model)
		{
			return false;
		}

		public bool WritePackedFixedString4096Delta(FixedString4096Bytes str, FixedString4096Bytes baseline, [In][IsReadOnly] ref StreamCompressionModel model)
		{
			return false;
		}

		private unsafe bool WritePackedFixedStringDelta(byte* data, uint length, byte* baseData, uint baseLength, [In][IsReadOnly] ref StreamCompressionModel model)
		{
			return false;
		}

		public void Clear()
		{
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		[IsReadOnly]
		[Conditional("ENABLE_UNITY_COLLECTIONS_CHECKS")]
		private void CheckRead()
		{
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		[Conditional("ENABLE_UNITY_COLLECTIONS_CHECKS")]
		private void CheckWrite()
		{
		}

		[Conditional("ENABLE_UNITY_COLLECTIONS_CHECKS")]
		[Conditional("UNITY_DOTS_DEBUG")]
		private static void CheckAllocator(AllocatorManager.AllocatorHandle allocator)
		{
		}

		[Conditional("ENABLE_UNITY_COLLECTIONS_CHECKS")]
		[Conditional("UNITY_DOTS_DEBUG")]
		private static void CheckBits(uint value, int numBits)
		{
		}
	}
}
