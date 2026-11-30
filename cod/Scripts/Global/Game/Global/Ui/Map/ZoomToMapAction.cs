using System.Runtime.CompilerServices;
using Game.Global.UI.Map;

namespace Game.Global.Ui.Map
{
	public class ZoomToMapAction : IMapAction
	{
		[CompilerGenerated]
		private readonly MapPosition _003CPosition_003Ek__BackingField;

		[CompilerGenerated]
		private readonly float _003CNormalizedZoom_003Ek__BackingField;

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

		public ZoomToMapAction(MapPosition position, float normalizedZoom)
		{
		}
	}
}
