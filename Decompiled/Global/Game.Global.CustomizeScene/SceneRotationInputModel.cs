using System.Runtime.CompilerServices;
using UnityEngine;

namespace Game.Global.CustomizeScene;

public class SceneRotationInputModel
{
	public bool IsActive;

	public Vector2 ClickPosition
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

	public bool IsClicked { get; private set; }

	public Vector2 DragDelta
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

	public bool IsDragged { get; private set; }

	public float YawInertiaVelocity { get; private set; }

	public void Reset()
	{
	}

	public void SetClick(Vector2 position)
	{
	}

	public void SetDelta(Vector2 delta, bool isDrag, float deltaTime)
	{
	}

	public void ClearClick()
	{
	}

	public void ClearYawDrag()
	{
	}

	public void ClearRollDrag()
	{
	}

	public void EndDrag()
	{
	}

	public void DecreaseYawDrag(float stopTimeSeconds, float deltaTime)
	{
	}
}
