using System;
using System.Buffers;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;
using Framework.Core.BinaryBuffer;

namespace Framework.Network.Client.NetworkProtocol
{
	public class NetworkProtocol : INetworkProtocol
	{
		private const byte _outgoingAuthorize = 0;

		private const byte _outgoingRequest = 1;

		private const byte _incomingRequest = 0;

		private const byte _incomingAck = 1;

		private const byte _incomingFail = 2;

		[System.Runtime.CompilerServices.NullableContext(1)]
		public IMemoryOwner<byte> EncodeAuthorize(int id, string destination, string peer, string token)
		{
			return null;
		}

		public IMemoryOwner<byte> EncodeRequest(int id, ReadOnlySpan<byte> payload)
		{
			return null;
		}

		[System.Runtime.CompilerServices.NullableContext(1)]
		public bool TryDecodePacket(IMemoryOwner<byte> packet, [MaybeNullWhen(false)] out ProtocolPacket outPacket)
		{
			outPacket = null;
			return false;
		}

		private static bool TryRead(ref SpanReader reader, out int id, out ReadOnlySpan<byte> span)
		{
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			id = default(int);
			span = default(ReadOnlySpan<byte>);
			return false;
		}

		[System.Runtime.CompilerServices.NullableContext(1)]
		private static int GetAuthorizeSize(string destination, string peer, string token)
		{
			return 0;
		}

		[System.Runtime.CompilerServices.NullableContext(1)]
		private static int GetStringSize(string value)
		{
			return 0;
		}
	}
}
