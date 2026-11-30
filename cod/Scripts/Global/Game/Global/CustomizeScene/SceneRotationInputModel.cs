using UnityEngine;

namespace Game.Global.CustomizeScene
{
	public class SceneRotationInputModel
	{
		public bool IsActive;

		public Vector2 ClickPosition { get; private set; }

		public bool IsClicked { get; private set; }

		public Vector2 DragDelta { get; private set; }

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
}
