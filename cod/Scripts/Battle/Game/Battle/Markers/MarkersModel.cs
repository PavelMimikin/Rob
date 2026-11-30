using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace Game.Battle.Markers
{
	public class MarkersModel : IMarkersModel
	{
		private int _counter;

		[CompilerGenerated]
		private readonly HashSet<IMarkerModel> _003CIncomingMarkers_003Ek__BackingField;

		[CompilerGenerated]
		private readonly HashSet<IMarkerModel> _003CRemoved_003Ek__BackingField;

		public readonly Dictionary<IMarkerModel, MarkerView> ActiveMarkers;

		public HashSet<IMarkerModel> IncomingMarkers
		{
			[CompilerGenerated]
			get
			{
				return _003CIncomingMarkers_003Ek__BackingField;
			}
		}

		public HashSet<IMarkerModel> Removed
		{
			[CompilerGenerated]
			get
			{
				return _003CRemoved_003Ek__BackingField;
			}
		}

		public void AddMarker(IMarkerModel model)
		{
		}

		public void RemoveMarker(IMarkerModel model)
		{
		}

		public void Clear()
		{
		}
	}
}
