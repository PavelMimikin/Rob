using System.Runtime.CompilerServices;
using UnityEngine;

namespace Game.Battle.UiUpdater;

public class HintParamsModel
{
	public Vector3 GlobalPosition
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

	public Vector3 ScreenNormalizedPosition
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

	public bool IsHovered { get; private set; }

	public float Alpha { get; private set; }

	public int LastUpdateFrame { get; set; }

	public HintParamsModel()
	{
	}

	public HintParamsModel(Vector3 pos, Vector3 screenNormalizedPosition)
	{
	}

	public void SetPositions(Vector3 globalPosition, Vector3 screenNormalizedPosition)
	{
	}

	public void SetIsHovered(bool value)
	{
	}

	public void SetAlpha(float value)
	{
	}
}
