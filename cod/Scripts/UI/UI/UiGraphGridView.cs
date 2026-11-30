using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using UnityEngine;

namespace UI
{
	public class UiGraphGridView : MonoBehaviour
	{
		public class AxisLabel : IEquatable<AxisLabel>
		{
			[CompilerGenerated]
			private readonly long _003CPosition_003Ek__BackingField;

			[CompilerGenerated]
			private readonly string _003CText_003Ek__BackingField;

			[System.Runtime.CompilerServices.Nullable(1)]
			[CompilerGenerated]
			protected virtual Type EqualityContract
			{
				[System.Runtime.CompilerServices.NullableContext(1)]
				[CompilerGenerated]
				get
				{
					return null;
				}
			}

			public long Position
			{
				[CompilerGenerated]
				get
				{
					return _003CPosition_003Ek__BackingField;
				}
			}

			public string Text
			{
				[CompilerGenerated]
				get
				{
					return _003CText_003Ek__BackingField;
				}
			}

			public AxisLabel(long Position, string Text)
			{
			}

			[System.Runtime.CompilerServices.NullableContext(1)]
			[CompilerGenerated]
			public override string ToString()
			{
				return null;
			}

			[System.Runtime.CompilerServices.NullableContext(1)]
			[CompilerGenerated]
			protected virtual bool PrintMembers(StringBuilder builder)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public static bool operator !=(AxisLabel left, AxisLabel right)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public static bool operator ==(AxisLabel left, AxisLabel right)
			{
				return false;
			}

			[CompilerGenerated]
			public override int GetHashCode()
			{
				return 0;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public override bool Equals(object obj)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public virtual bool Equals(AxisLabel other)
			{
				return false;
			}

			[CompilerGenerated]
			protected AxisLabel([System.Runtime.CompilerServices.Nullable(1)] AxisLabel original)
			{
			}

			[CompilerGenerated]
			public void Deconstruct(out long Position, out string Text)
			{
				Position = default(long);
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

		[TupleElementNames(new string[] { "Min", "Interval" })]
		private ValueTuple<long, long> _horizontalAxis;

		[TupleElementNames(new string[] { "Min", "Interval" })]
		private ValueTuple<long, long> _verticalAxis;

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

		private static void UpdateLabels(List<UiGraphSeparatorView> separators, List<UiGraphSeparatorView> labeledSeparators, [TupleElementNames(new string[] { "Min", "Interval" })] ValueTuple<long, long> axis, List<AxisLabel> labels)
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
}
