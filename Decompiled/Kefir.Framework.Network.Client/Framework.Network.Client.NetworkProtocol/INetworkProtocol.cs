using System;
using System.Buffers;
using System.Diagnostics.CodeAnalysis;

namespace Framework.Network.Client.NetworkProtocol;

public interface INetworkProtocol
{
	IMemoryOwner<byte> EncodeAuthorize(int id, string destination, string peer, string token);

	IMemoryOwner<byte> EncodeRequest(int id, ReadOnlySpan<byte> payload);

	bool TryDecodePacket(IMemoryOwner<byte> packet, [MaybeNullWhen(false)] out ProtocolPacket outPacket);
}
