using System.Collections.Generic;
using Game.Global.Analytics.Tpm.Native;

namespace Game.Global.Analytics.Tpm.Tpm2
{
	public sealed class Tpm2Client
	{
		public const uint PropertyManufacturer = 261u;

		public const uint PropertyNvBufferMax = 300u;

		private const ushort TagNoSessions = 32769;

		private const ushort TagSessions = 32770;

		private const uint CommandNvRead = 334u;

		private const uint CommandNvReadPublic = 361u;

		private const uint CommandGetCapability = 378u;

		private const uint CapabilityHandles = 1u;

		private const uint CapabilityTpmProperties = 6u;

		private const uint PasswordSessionHandle = 1073741833u;

		private const uint PasswordSessionSize = 9u;

		private const int HeaderSize = 10;

		private const int MaxCapabilityRequests = 8;

		private const uint MaxCapabilityCount = 64u;

		private const int MaxNvReadChunks = 64;

		private readonly ITbsContext _context;

		public Tpm2Client(ITbsContext context)
		{
		}

		public NativeResult<Dictionary<uint, uint>> GetTpmProperties(uint firstProperty, uint lastProperty)
		{
			return default(NativeResult<Dictionary<uint, uint>>);
		}

		public NativeResult<List<uint>> GetNvIndices(uint firstIndex, uint lastIndex)
		{
			return default(NativeResult<List<uint>>);
		}

		public NativeResult<ushort> ReadNvDataSize(uint index)
		{
			return default(NativeResult<ushort>);
		}

		public NativeResult<byte[]> ReadNv(uint index, int size, int chunkSize)
		{
			return default(NativeResult<byte[]>);
		}

		private NativeResult<byte[]> ReadNvChunk(uint index, ushort size, ushort offset)
		{
			return default(NativeResult<byte[]>);
		}

		private NativeResult<byte[]> GetCapability(uint capability, uint property, uint count)
		{
			return default(NativeResult<byte[]>);
		}

		private NativeResult<byte[]> Submit(byte[] command)
		{
			return default(NativeResult<byte[]>);
		}
	}
}
