using System.Collections.Generic;
using Game.Battle.Map;
using Models.Utils.Collections;
using UnityEngine;

namespace Game.Battle.Markers.Markers3D
{
	public class Marker3DViewDescriptions : ScriptableObject, ISerializationCallbackReceiver
	{
		[SerializeField]
		private List<Marker3DViewDescription> _markers;

		private readonly Dictionary<MapMarkerType, Marker3DViewDescription> _markersDictionary;

		public ReadOnlyDictionaryNonAlloc<MapMarkerType, Marker3DViewDescription> Markers { get; private set; }

		public void OnBeforeSerialize()
		{
		}

		public void OnAfterDeserialize()
		{
		}
	}
}
