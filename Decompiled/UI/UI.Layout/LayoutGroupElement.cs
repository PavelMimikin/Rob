using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace UI.Layout;

public class LayoutGroupElement : MonoBehaviour, ILayoutGroup, ILayoutController, ILayoutElement
{
	private enum LayoutGroupElementAxis
	{
		Horizontal,
		Vertical
	}

	public enum LayoutGroupElementAlignment
	{
		Undefined,
		UpperLeft,
		MiddleCenter,
		LowerRight,
		Stretch
	}

	[SerializeField]
	private bool _useInPlayMode;

	[SerializeField]
	private LayoutGroupElementAxis _axis;

	[SerializeField]
	private LayoutGroupElementAlignment _childAlignment;

	[SerializeField]
	private bool _reverseArrangement;

	[SerializeField]
	private float _spacing;

	[SerializeField]
	private RectOffset _padding;

	[HideInInspector]
	[SerializeField]
	private bool _withMaxWidth;

	[HideInInspector]
	[SerializeField]
	private float _maxWidth;

	[HideInInspector]
	[SerializeField]
	private bool _withMaxHeight;

	[HideInInspector]
	[SerializeField]
	private float _maxHeight;

	private bool _disableOnNextUpdate;

	[NonSerialized]
	private RectTransform _rect;

	private float? _cachedMinWidth;

	private float? _cachedPreferredWidth;

	private float? _cachedFlexibleWidth;

	private float? _cachedMinHeight;

	private float? _cachedPreferredHeight;

	private float? _cachedFlexibleHeight;

	public LayoutGroupElementAlignment ChildAlignment
	{
		get
		{
			return LayoutGroupElementAlignment.Undefined;
		}
		set
		{
		}
	}

	public bool ReverseArrangement
	{
		get
		{
			return false;
		}
		set
		{
		}
	}

	public RectOffset Padding
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	public float Spacing
	{
		get
		{
			return 0f;
		}
		set
		{
		}
	}

	public float MaxWidth => 0f;

	private HashSet<RectTransform> RectTransforms { get; }

	private RectTransform RectTransform => null;

	public float minWidth => 0f;

	public float preferredWidth => 0f;

	public float flexibleWidth => 0f;

	public float minHeight => 0f;

	public float preferredHeight => 0f;

	public float flexibleHeight => 0f;

	public int layoutPriority => 0;

	private void Update()
	{
	}

	private void LateUpdate()
	{
	}

	public void SetLayoutHorizontal()
	{
	}

	public void SetLayoutVertical()
	{
	}

	private void UpdateSelfSize()
	{
	}

	private void SetChildrenPositionsAndSizesAlong(LayoutGroupElementAxis axis)
	{
	}

	private void SetChildrenPositionsAndSizesAcross(LayoutGroupElementAxis axis)
	{
	}

	private void SetChildPositionAndSizeAlongAxis(RectTransform child, LayoutGroupElementAxis axis, float position, float size)
	{
	}

	public void CalculateLayoutInputHorizontal()
	{
	}

	public void CalculateLayoutInputVertical()
	{
	}

	private void ClearCache()
	{
	}

	private void UpdateChildrenCollection()
	{
	}

	private float GetSelfLayoutSize(LayoutGroupElementAxis axis, Func<RectTransform, int, float> getLayoutSize)
	{
		return 0f;
	}

	private float GetChildrenLayoutSizeAlong(LayoutGroupElementAxis axis, Func<RectTransform, int, float> getLayoutSize)
	{
		return 0f;
	}

	private float GetChildrenLayoutSizeAcross(LayoutGroupElementAxis axis, Func<RectTransform, int, float> getLayoutSize)
	{
		return 0f;
	}

	private float GetPaddingByAxis(LayoutGroupElementAxis axis)
	{
		return 0f;
	}

	private void OnValidate()
	{
	}
}
