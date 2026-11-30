using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace UI
{
	[ExecuteAlways]
	[RequireComponent(typeof(RectTransform))]
	public class SizeFitter : UIBehaviour, ILayoutSelfController, ILayoutController, ILayoutElement, ILayoutIgnorer
	{
		[SerializeField]
		private ContentSizeFitter.FitMode _horizontalFit;

		[SerializeField]
		private ContentSizeFitter.FitMode _verticalFit;

		[SerializeField]
		private RectTransform[] _sourceRectTransforms;

		[SerializeField]
		private float _minSize;

		[SerializeField]
		private bool _ignoreLayout;

		private bool _isDirty;

		private RectTransform _rt;

		private DrivenRectTransformTracker _tracker;

		private RectTransform RectTransform
		{
			get
			{
				return null;
			}
		}

		public float minWidth { get; private set; }

		public float preferredWidth { get; private set; }

		public float flexibleWidth
		{
			get
			{
				return 0f;
			}
		}

		public float minHeight { get; private set; }

		public float preferredHeight { get; private set; }

		public float flexibleHeight
		{
			get
			{
				return 0f;
			}
		}

		public int layoutPriority
		{
			get
			{
				return 0;
			}
		}

		public bool ignoreLayout
		{
			get
			{
				return false;
			}
		}

		public void SetLayoutHorizontal()
		{
		}

		public void SetLayoutVertical()
		{
		}

		protected override void OnEnable()
		{
		}

		private void LateUpdate()
		{
		}

		protected override void OnDisable()
		{
		}

		private void SetDirty()
		{
		}

		private void HandleSelfFittingAlongAxis(int axis)
		{
		}

		public void CalculateLayoutInputHorizontal()
		{
		}

		public void CalculateLayoutInputVertical()
		{
		}
	}
}
