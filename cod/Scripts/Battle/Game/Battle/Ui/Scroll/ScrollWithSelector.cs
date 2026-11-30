using Game.Global.UI.Map;
using UnityEngine;

namespace Game.Battle.Ui.Scroll
{
	public class ScrollWithSelector : MonoBehaviour
	{
		private const float _tolerance = 0.001f;

		[SerializeField]
		private float _scrollMoveSpeed;

		[SerializeField]
		private float _selectorMoveSpeed;

		[SerializeField]
		private RectTransform _selector;

		[SerializeField]
		private ScrollRectClamp _scroll;

		private int _index;

		private float _selectorFinalPosition;

		private float _scrollFinalPosition;

		public float SelectorHeight
		{
			get
			{
				return 0f;
			}
		}

		private float SelectorTopDistance
		{
			get
			{
				return 0f;
			}
		}

		private float SelectorBottomDistance
		{
			get
			{
				return 0f;
			}
		}

		private float ContentTopDistance
		{
			get
			{
				return 0f;
			}
		}

		private float ContentBottomDistance
		{
			get
			{
				return 0f;
			}
		}

		public bool IsDrag
		{
			get
			{
				return false;
			}
		}

		public bool IsSelectorMoving { get; private set; }

		public bool IsScrollMovingToSelector { get; private set; }

		public bool IsSelectorAboveScroll(float tolerance)
		{
			return false;
		}

		public bool IsSelectorBelowScroll(float tolerance)
		{
			return false;
		}

		public void MoveTo(int index)
		{
		}

		public void MoveSelectorOnly(int index)
		{
		}

		public void ForceMoveTo(int index)
		{
		}

		private void LateUpdate()
		{
		}

		private void MoveSelector()
		{
		}

		private void MoveScroll()
		{
		}

		private void ForceMoveSelector()
		{
		}

		private void ForceMoveScroll()
		{
		}

		private void CalculateSelectorFinalPosition()
		{
		}

		private void CalculateScrollFinalPosition()
		{
		}

		private bool GetNeedScrollMoving()
		{
			return false;
		}

		private bool GetNeedSelectorMoving()
		{
			return false;
		}
	}
}
