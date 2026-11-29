using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace UI;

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

	private RectTransform RectTransform => null;

	public float minWidth { get; private set; }

	public float preferredWidth { get; private set; }

	public float flexibleWidth => 0f;

	public float minHeight { get; private set; }

	public float preferredHeight { get; private set; }

	public float flexibleHeight => 0f;

	public int layoutPriority => 0;

	public bool ignoreLayout => false;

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
