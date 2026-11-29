using System.Collections.Generic;

namespace UnityEngine.AddressableAssets.Utility;

internal static class SerializationUtilities
{
	internal enum ObjectType
	{
		AsciiString,
		UnicodeString,
		UInt16,
		UInt32,
		Int32,
		Hash128,
		Type,
		JsonObject
	}

	internal static int ReadInt32FromByteArray(byte[] data, int offset)
	{
		return 0;
	}

	internal static int WriteInt32ToByteArray(byte[] data, int val, int offset)
	{
		return 0;
	}

	internal static object ReadObjectFromByteArray(byte[] keyData, int dataIndex)
	{
		return null;
	}

	internal static int WriteObjectToByteList(object obj, List<byte> buffer)
	{
		return 0;
	}
}
