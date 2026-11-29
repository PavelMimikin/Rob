using System.Runtime.CompilerServices;
using Game.Global.Ui;
using UnityEngine;

namespace Game.Global.TooltipMini;

public class TooltipMiniModel
{
	public Vector2 Position
	{
		[CompilerGenerated]
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return field;
		}
		[CompilerGenerated]
		private set
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			field = value;
		}
	}

	public Vector2 ItemSize
	{
		[CompilerGenerated]
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return field;
		}
		[CompilerGenerated]
		private set
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			field = value;
		}
	}

	public TooltipMiniContext Context { get; private set; }

	public TooltipPositionSettings PositionSettings { get; private set; }

	public bool IsOpen { get; private set; }

	public void Open(Vector2 targetTopLeftCorner, Vector2 targetSize, TooltipMiniContext context, TooltipPositionSettings positionSettings)
	{
	}

	public void Clear()
	{
	}
}
