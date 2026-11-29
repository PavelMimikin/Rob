using Tripolygon.UModelerX.Runtime.MessagePack;
using UnityEngine;

namespace Tripolygon.UModelerX.Runtime.DataPackV0;

[MessagePackObject(false)]
public struct Color32(byte r, byte g, byte b, byte a)
{
	[Key(0)]
	public byte r = 0;

	[Key(1)]
	public byte g = 0;

	[Key(2)]
	public byte b = 0;

	[Key(3)]
	public byte a = 0;

	public static implicit operator Color32(Color c)
	{
		return default;
	}

	public static implicit operator Color(Color32 c)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		return default;
	}

	public static implicit operator Color32(Color32 c)
	{
		return default;
	}

	public static implicit operator Color32(Color32 c)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		return default;
	}
}
