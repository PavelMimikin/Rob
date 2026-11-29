using System.Runtime.CompilerServices;

namespace UnityEngine.Rendering;

public struct ShaderDebugPrintInput
{
	public Vector2 pos
	{
		[CompilerGenerated]
		readonly get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return field;
		}
		[CompilerGenerated]
		set
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			field = value;
		}
	}

	public bool leftDown { get; set; }

	public bool rightDown { get; set; }

	public bool middleDown { get; set; }

	public string String()
	{
		return null;
	}
}
