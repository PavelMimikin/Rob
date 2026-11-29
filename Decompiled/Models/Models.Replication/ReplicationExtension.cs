using System;
using System.Numerics;
using Framework.Core.BinaryStream;

namespace Models.Replication;

public static class ReplicationExtension
{
	public static void WriteBattleEntityId(this IBinaryWriteStream stream, int entityId)
	{
	}

	public static bool TryReadBattleEntityId(this IBinaryReadStream stream, out int entityId)
	{
		entityId = default;
		return false;
	}

	public static void WriteBattleEntityBytes(this IBinaryWriteStream stream, ReadOnlySpan<byte> bytes)
	{
	}

	public static bool TryReadBattleEntityBytes(this IBinaryReadStream stream, out ReadOnlySpan<byte> bytes)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		bytes = default;
		return false;
	}

	public static void WriteVector2(this IBinaryWriteStream stream, Vector2 value)
	{
	}

	public static bool TryReadVector2(this IBinaryReadStream stream, out Vector2 value)
	{
		value = default;
		return false;
	}

	public static void WriteVector3(this IBinaryWriteStream stream, Vector3 value)
	{
	}

	public static void ReadVector3(this IBinaryReadStream stream, out Vector3 value)
	{
		value = default;
	}

	public static bool TryReadVector3(this IBinaryReadStream stream, out Vector3 value)
	{
		value = default;
		return false;
	}

	public static void WriteQuaternion(this IBinaryWriteStream stream, Quaternion value)
	{
	}

	public static void ReadQuaternion(this IBinaryReadStream stream, out Quaternion value)
	{
		value = default;
	}

	public static bool TryReadQuaternion(this IBinaryReadStream stream, out Quaternion value)
	{
		value = default;
		return false;
	}
}
