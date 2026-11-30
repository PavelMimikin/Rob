using System.Collections.Generic;
using Kefir.InspectorAttributes;
using UnityEngine;

namespace Game.Battle.Markers.Sound
{
	[InfoBox("Настройки звуковой индикации", KMessageType.Info, "https://confluence.i.kefir.games/pages/viewpage.action?pageId=173721275")]
	public class SoundMarkerViewDescriptions : ScriptableObject, ISerializationCallbackReceiver
	{
		[SerializeField]
		private List<SoundMarkerDescription> _markerDescriptions;

		[SerializeField]
		private List<SoundMarkerRadiusDescription> _radiusDescriptions;

		public Dictionary<Marker, SoundMarkerDescription> Values;

		public Dictionary<SoundMarkerRadiusDescription.Radius, SoundMarkerRadiusDescription> Radiuses;

		[field: Space]
		[field: TooltipIcon("Альфа, к которой стремится маркер при максимальной дистанции до него. После выхода за предел дистанции, маркер пропадет.", null)]
		[field: SerializeField]
		public float MaxDistanceMinAlpha { get; private set; }

		[field: TooltipIcon("Время появления маркера. Секунды.", null)]
		[field: SerializeField]
		public float FadeInTime { get; private set; }

		public void OnBeforeSerialize()
		{
		}

		public void OnAfterDeserialize()
		{
		}
	}
}
