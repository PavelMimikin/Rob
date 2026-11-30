using System;
using System.Runtime.CompilerServices;
using Game.Battle.Map;

namespace Game.Battle
{
	public struct MapMarkerViewData
	{
		public MapMarkerView View
		{
			[IsReadOnly]
			get;
			set; }

		public MapMarkerViewDescription ViewDescription
		{
			[IsReadOnly]
			get;
			set; }

		public IDisposable Content
		{
			[IsReadOnly]
			get;
			set; }

		public MapMarkerViewData(MapMarkerView view, MapMarkerViewDescription viewDescription, IDisposable content)
		{
			View = null;
			ViewDescription = null;
			Content = null;
		}
	}
}
