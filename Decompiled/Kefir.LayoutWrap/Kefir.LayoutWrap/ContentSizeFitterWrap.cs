using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Kefir.LayoutWrap;

public class ContentSizeFitterWrap : UIBehaviour, ILayoutSelfController, ILayoutController, IResetWrap
{
	public enum FitMode
	{
		Unconstrained,
		MinSize,
		PreferredSize,
		MaxSize,
		MinimalPreferredSize
	}

	[SerializeField]
	private bool _useInPlayMode;

	private bool _disableOnNextUpdate;

	[SerializeField]
	protected FitMode m_HorizontalFit;

	[SerializeField]
	protected FitMode m_VerticalFit;

	[NonSerialized]
	private RectTransform m_Rect;

	public FitMode horizontalFit
	{
		get
		{
			return FitMode.Unconstrained;
		}
		set
		{
		}
	}

	public FitMode verticalFit
	{
		get
		{
			return FitMode.Unconstrained;
		}
		set
		{
		}
	}

	private RectTransform rectTransform => null;

	private void Update()
	{
	}

	private void LateUpdate()
	{
	}

	public void Reset()
	{
	}

	protected override void OnEnable()
	{
	}

	protected override void OnDisable()
	{
	}

	protected override void OnRectTransformDimensionsChange()
	{
	}

	private void HandleSelfFittingAlongAxis(int axis)
	{
	}

	public virtual void SetLayoutHorizontal()
	{
	}

	public virtual void SetLayoutVertical()
	{
	}

	protected void SetDirty()
	{
	}
}
