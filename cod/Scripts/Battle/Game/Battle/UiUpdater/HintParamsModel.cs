using UnityEngine;

namespace Game.Battle.UiUpdater
{
	public class HintParamsModel
	{
		public Vector3 GlobalPosition { get; private set; }

		public Vector3 ScreenNormalizedPosition { get; private set; }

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
}
