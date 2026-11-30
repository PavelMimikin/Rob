using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace Game.Battle.Map
{
	public class MapMarkersModel
	{
		private readonly List<IMapMarkerModel> _newMarkers;

		private readonly List<IMapMarkerModel> _removeMarkers;

		[CompilerGenerated]
		private readonly HashSet<IMapMarkerModel> _003CMarkers_003Ek__BackingField;

		public readonly Dictionary<IMapMarkerModel, MapMarkerViewData> StaticMarkerViews;

		public readonly Dictionary<IMapMarkerModel, MapMarkerViewData> DynamicMarkerViews;

		public List<IMapMarkerModel> NewMarkers
		{
			get
			{
				return null;
			}
		}

		public List<IMapMarkerModel> RemoveMarkers
		{
			get
			{
				return null;
			}
		}

		public HashSet<IMapMarkerModel> Markers
		{
			[CompilerGenerated]
			get
			{
				return _003CMarkers_003Ek__BackingField;
			}
		}

		public void AddMarker(IMapMarkerModel model)
		{
		}

		public void RemoveMarker(IMapMarkerModel model)
		{
		}
	}
}
