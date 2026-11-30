using System.Runtime.CompilerServices;

namespace Game.Global.Ui
{
	[IsReadOnly]
	public struct TooltipPositionSettings
	{
		[CompilerGenerated]
		private readonly HorizontalAnchor _003CHorizontalAnchor_003Ek__BackingField;

		[CompilerGenerated]
		private readonly VerticalAlignment _003CVerticalTooltipAlignment_003Ek__BackingField;

		[CompilerGenerated]
		private readonly VerticalAlignment _003CVerticalTargetAlignment_003Ek__BackingField;

		[CompilerGenerated]
		private readonly VerticalAnchor _003CVerticalAnchor_003Ek__BackingField;

		[CompilerGenerated]
		private readonly HorizontalAlignment _003CHorizontalTooltipAlignment_003Ek__BackingField;

		[CompilerGenerated]
		private readonly HorizontalAlignment _003CHorizontalTargetAlignment_003Ek__BackingField;

		[CompilerGenerated]
		private readonly float _003CPadding_003Ek__BackingField;

		[CompilerGenerated]
		private readonly TooltipMarginModel _003CMargin_003Ek__BackingField;

		[CompilerGenerated]
		private readonly bool _003CFlipAnchorWhenNoSpace_003Ek__BackingField;

		public HorizontalAnchor HorizontalAnchor
		{
			[CompilerGenerated]
			get
			{
				return _003CHorizontalAnchor_003Ek__BackingField;
			}
		}

		public VerticalAlignment VerticalTooltipAlignment
		{
			[CompilerGenerated]
			get
			{
				return _003CVerticalTooltipAlignment_003Ek__BackingField;
			}
		}

		public VerticalAlignment VerticalTargetAlignment
		{
			[CompilerGenerated]
			get
			{
				return _003CVerticalTargetAlignment_003Ek__BackingField;
			}
		}

		public VerticalAnchor VerticalAnchor
		{
			[CompilerGenerated]
			get
			{
				return _003CVerticalAnchor_003Ek__BackingField;
			}
		}

		public HorizontalAlignment HorizontalTooltipAlignment
		{
			[CompilerGenerated]
			get
			{
				return _003CHorizontalTooltipAlignment_003Ek__BackingField;
			}
		}

		public HorizontalAlignment HorizontalTargetAlignment
		{
			[CompilerGenerated]
			get
			{
				return _003CHorizontalTargetAlignment_003Ek__BackingField;
			}
		}

		public float Padding
		{
			[CompilerGenerated]
			get
			{
				return _003CPadding_003Ek__BackingField;
			}
		}

		public TooltipMarginModel Margin
		{
			[CompilerGenerated]
			get
			{
				return _003CMargin_003Ek__BackingField;
			}
		}

		public bool FlipAnchorWhenNoSpace
		{
			[CompilerGenerated]
			get
			{
				return _003CFlipAnchorWhenNoSpace_003Ek__BackingField;
			}
		}

		public bool IsHorizontalAnchor
		{
			get
			{
				return false;
			}
		}

		public bool IsVerticalAnchor
		{
			get
			{
				return false;
			}
		}

		public static TooltipPositionSettings Item
		{
			get
			{
				return default(TooltipPositionSettings);
			}
		}

		public static TooltipPositionSettings MiniInfo
		{
			get
			{
				return default(TooltipPositionSettings);
			}
		}

		public TooltipPositionSettings(HorizontalAnchor horizontalAnchor, VerticalAlignment tooltipAlignment, VerticalAlignment targetAlignment, float padding = 8f, TooltipMarginModel margin = null, bool flipAnchorWhenNoSpace = true)
		{
			_003CHorizontalAnchor_003Ek__BackingField = HorizontalAnchor.None;
			_003CVerticalTooltipAlignment_003Ek__BackingField = VerticalAlignment.Top;
			_003CVerticalTargetAlignment_003Ek__BackingField = VerticalAlignment.Top;
			_003CVerticalAnchor_003Ek__BackingField = VerticalAnchor.None;
			_003CHorizontalTooltipAlignment_003Ek__BackingField = HorizontalAlignment.Right;
			_003CHorizontalTargetAlignment_003Ek__BackingField = HorizontalAlignment.Right;
			_003CPadding_003Ek__BackingField = 0f;
			_003CMargin_003Ek__BackingField = null;
			_003CFlipAnchorWhenNoSpace_003Ek__BackingField = false;
		}

		public TooltipPositionSettings(VerticalAnchor verticalAnchor, HorizontalAlignment tooltipAlignment, HorizontalAlignment targetAlignment, float padding = 8f, TooltipMarginModel margin = null, bool flipAnchorWhenNoSpace = true)
		{
			_003CHorizontalAnchor_003Ek__BackingField = HorizontalAnchor.None;
			_003CVerticalTooltipAlignment_003Ek__BackingField = VerticalAlignment.Top;
			_003CVerticalTargetAlignment_003Ek__BackingField = VerticalAlignment.Top;
			_003CVerticalAnchor_003Ek__BackingField = VerticalAnchor.None;
			_003CHorizontalTooltipAlignment_003Ek__BackingField = HorizontalAlignment.Right;
			_003CHorizontalTargetAlignment_003Ek__BackingField = HorizontalAlignment.Right;
			_003CPadding_003Ek__BackingField = 0f;
			_003CMargin_003Ek__BackingField = null;
			_003CFlipAnchorWhenNoSpace_003Ek__BackingField = false;
		}
	}
}
