using System;
using System.Buffers;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;

namespace Framework.Network.Client.NetworkProtocol
{
	[System.Runtime.CompilerServices.NullableContext(1)]
	public interface INetworkProtocol
	{
		IMemoryOwner<byte> EncodeAuthorize(int id, string destination, string peer, string token);

		[System.Runtime.CompilerServices.NullableContext(0)]
		IMemoryOwner<byte> EncodeRequest(int id, ReadOnlySpan<byte> payload);

		bool TryDecodePacket(IMemoryOwner<byte> packet, [MaybeNullWhen(false)] out ProtocolPacket outPacket);
	}
}
