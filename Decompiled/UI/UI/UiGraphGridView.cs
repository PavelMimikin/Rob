using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using UnityEngine;

namespace UI;

public class UiGraphGridView : MonoBehaviour
{
	public record AxisLabel(long Position, string Text)
	{
		[CompilerGenerated]
		protected virtual Type EqualityContract
		{
			[CompilerGenerated]
			get
			{
				return null;
			}
		}

		public long Position { get; }

		public string Text { get; }

		[CompilerGenerated]
		public override string ToString()
		{
			return null;
		}

		[CompilerGenerated]
		protected virtual bool PrintMembers(StringBuilder builder)
		{
			return false;
		}

		[CompilerGenerated]
		public virtual bool Equals(AxisLabel? other)
		{
			return false;
		}

		[CompilerGenerated]
		protected AxisLabel(AxisLabel original)
		{
		}

		[CompilerGenerated]
		public void Deconstruct(out long Position, out string Text)
		{
			Position = default;
			Text = null;
		}
	}

	[SerializeField]
	private RectTransform _viewport;

	[Space]
	[SerializeField]
	private RectTransform _horizontalSeparatorsRoot;

	[SerializeField]
	private List<UiGraphSeparatorView> _horizontalSeparators;

	[Space]
	[SerializeField]
	private RectTransform _verticalSeparatorsRoot;

	[SerializeField]
	private List<UiGraphSeparatorView> _verticalSeparators;

	private readonly List<UiGraphSeparatorView> _horizontalLabels;

	private readonly List<UiGraphSeparatorView> _verticalLabels;

	private (long Min, long Interval) _horizontalAxis;

	private (long Min, long Interval) _verticalAxis;

	public void SetHorizontalAxis(long min, long max, long interval, long highlightedInterval = 0L)
	{
	}

	public void SetVerticalAxis(long min, long max, long interval, long highlightedInterval = 0L)
	{
	}

	public void SetHorizontalLabels(List<AxisLabel> labels)
	{
	}

	public void SetVerticalLabels(List<AxisLabel> labels)
	{
	}

	public void UpdateLabelsVisibility()
	{
	}

	private static void UpdateSeparators(List<UiGraphSeparatorView> separators, RectTransform root, long range, long interval, long highlightedInterval)
	{
	}

	private static void UpdateLabels(List<UiGraphSeparatorView> separators, List<UiGraphSeparatorView> labeledSeparators, (long Min, long Interval) axis, List<AxisLabel> labels)
	{
	}

	private static void UpdateLabelsVisibility(List<UiGraphSeparatorView> labeledSeparators, RectTransform viewport, bool isHorizontal)
	{
	}

	private static UiGraphSeparatorView GetSeparator(List<UiGraphSeparatorView> separators, UiGraphSeparatorView template, RectTransform root, int index)
	{
		return null;
	}
}
