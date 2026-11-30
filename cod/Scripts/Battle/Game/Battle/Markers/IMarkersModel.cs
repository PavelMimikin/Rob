namespace Game.Battle.Markers
{
	public interface IMarkersModel
	{
		void AddMarker(IMarkerModel model);

		void RemoveMarker(IMarkerModel model);
	}
}
