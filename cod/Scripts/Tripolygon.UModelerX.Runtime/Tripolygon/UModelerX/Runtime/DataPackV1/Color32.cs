using Tripolygon.UModelerX.Runtime.MessagePack;
using UnityEngine;

namespace Tripolygon.UModelerX.Runtime.DataPackV1
{
	[MessagePackObject(false)]
	public struct Color32
	{
		[Key(0)]
		public byte r;

		[Key(1)]
		public byte g;

		[Key(2)]
		public byte b;

		[Key(3)]
		public byte a;

		public Color32(byte r, byte g, byte b, byte a)
		{
			this.r = 0;
			this.g = 0;
			this.b = 0;
			this.a = 0;
		}

		public static implicit operator Color32(Color c)
		{
			return default(Color32);
		}

		public static implicit operator Color(Color32 c)
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			return default(Color);
		}

		public static implicit operator Color32(Color32 c)
		{
			return default(Color32);
		}

		public static implicit operator Color32(Color32 c)
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			return default(Color32);
		}
	}
}
