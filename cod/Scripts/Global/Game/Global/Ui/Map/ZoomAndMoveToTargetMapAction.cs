using System;
using System.Runtime.CompilerServices;
using Game.Global.UI.Map;

namespace Game.Global.Ui.Map
{
	public class ZoomAndMoveToTargetMapAction : IMapAction
	{
		[CompilerGenerated]
		private readonly MapPosition _003CPosition_003Ek__BackingField;

		[CompilerGenerated]
		private readonly float _003CNormalizedZoom_003Ek__BackingField;

		[CompilerGenerated]
		private readonly bool _003CInstantly_003Ek__BackingField;

		[CompilerGenerated]
		private readonly float _003CDuration_003Ek__BackingField;

		public const float DefaultDuration = 0.5f;

		private readonly Action _onComplete;

		public MapPosition Position
		{
			[CompilerGenerated]
			get
			{
				return _003CPosition_003Ek__BackingField;
			}
		}

		public float NormalizedZoom
		{
			[CompilerGenerated]
			get
			{
				return _003CNormalizedZoom_003Ek__BackingField;
			}
		}

		public bool Instantly
		{
			[CompilerGenerated]
			get
			{
				return _003CInstantly_003Ek__BackingField;
			}
		}

		public float Duration
		{
			[CompilerGenerated]
			get
			{
				return _003CDuration_003Ek__BackingField;
			}
		}

		public ZoomAndMoveToTargetMapAction(MapPosition position, float normalizedZoom, bool instantly, float duration, Action onComplete)
		{
		}

		public void OnComplete()
		{
		}
	}
}
