using UnityEngine;
using UnityEngine.Localization;
using UnityEngine.Localization.Components;

namespace UI
{
	public class HoldPointerButtonView : PointerButtonView
	{
		[SerializeField]
		private LocalizeStringEvent _text;

		[SerializeField]
		private SlicedFilledImage _image;

		private bool _manualControl;

		[field: SerializeField]
		public float HoldTime { get; private set; }

		public bool IsHoldingClick
		{
			get
			{
				return false;
			}
		}

		public float HoldProgress
		{
			get
			{
				return 0f;
			}
		}

		private bool IsHoldingTouch
		{
			get
			{
				return false;
			}
		}

		public void SetText(LocalizedString text)
		{
		}

		private void Update()
		{
		}

		public void SetActiveHolder(bool value)
		{
		}

		public void SimulatePointerDown()
		{
		}

		public void SimulatePointerUp()
		{
		}

		public void SetProgress(float progress)
		{
		}

		public void ClearProgress()
		{
		}
	}
}
