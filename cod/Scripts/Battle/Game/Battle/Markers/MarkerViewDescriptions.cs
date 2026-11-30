using System.Collections.Generic;
using AK.Wwise;
using Kefir.InspectorAttributes;
using Models.References;
using Models.Utils.Collections;
using UnityEngine;

namespace Game.Battle.Markers
{
	public class MarkerViewDescriptions : ScriptableObject, ISerializationCallbackReceiver
	{
		private const int _toServerTime = 1000;

		[SerializeField]
		private List<MarkerViewDescription> _markers;

		[SerializeField]
		private List<MarkerLimitationsDescription> _markerLimitations;

		[TooltipIcon("Гарантированное время видимости маркера.\nРаспространяется не на все маркеры.", null)]
		[SerializeField]
		private float _minShowTime;

		[TooltipIcon("Максимальное время видимости маркера, после которого маркер скрывается.\nРаспространяется не на все маркеры.", null)]
		[SerializeField]
		private float _lifeTime;

		private Dictionary<Marker, MarkerViewDescription> _markersDictionary;

		private Dictionary<Marker, MarkerLimitationsDescription> _markerLimitationsDictionary;

		private Dictionary<PingMarkTypeDescription, Marker> _pingMarkerByType;

		[field: Space]
		[field: Header("General Settings")]
		[field: TooltipIcon("Время анимации появления и исчезновения маркера.", null)]
		[field: SerializeField]
		public float FadeTime { get; private set; }

		[field: SerializeField]
		public float KeyboardScale { get; private set; }

		[field: SerializeField]
		public float TouchScale { get; private set; }

		[field: TooltipIcon("Дистанция рейкаста для маркера, который пропадает при взгляде на него.\nЧем меньше, тем ближе к объекту нужно подойти.", null)]
		[field: SerializeField]
		public float FirstLookMarkerRaycastLength { get; private set; }

		[field: Space]
		[field: Header("Vertical Line Settings")]
		[field: SerializeField]
		public float LineLength { get; private set; }

		[field: SerializeField]
		public float LineDisableDistance { get; private set; }

		[field: Space]
		[field: Header("Ping Settings")]
		[field: SerializeField]
		public long PingMarkerDuration { get; private set; }

		[field: SerializeField]
		public Event PingMarkerSoundEvent { get; private set; }

		public ReadOnlyDictionaryNonAlloc<Marker, MarkerViewDescription> Markers { get; private set; }

		public ReadOnlyDictionaryNonAlloc<Marker, MarkerLimitationsDescription> MarkersLimitations { get; private set; }

		public ReadOnlyDictionaryNonAlloc<PingMarkTypeDescription, Marker> PingMarkerByType { get; private set; }

		public long MinShowTime { get; private set; }

		public long LifeTime { get; private set; }

		void ISerializationCallbackReceiver.OnBeforeSerialize()
		{
		}

		void ISerializationCallbackReceiver.OnAfterDeserialize()
		{
		}
	}
}
