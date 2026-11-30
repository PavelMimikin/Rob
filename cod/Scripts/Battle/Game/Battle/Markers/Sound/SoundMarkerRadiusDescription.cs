using System;
using Kefir.InspectorAttributes;
using UnityEngine;

namespace Game.Battle.Markers.Sound
{
	[Serializable]
	public class SoundMarkerRadiusDescription : ISerializationCallbackReceiver
	{
		public enum Radius
		{
			Inner = 0,
			Outer = 1
		}

		[HideInInspector]
		[SerializeField]
		private string _name;

		[field: SerializeField]
		public Radius RadiusType { get; private set; }

		[field: Space]
		[field: TooltipIcon("Максимальная количество маркеров на этом радиусе.", null)]
		[field: SerializeField]
		public int MaxCount { get; private set; }

		[field: TooltipIcon("Смещение от стандартного радиуса, который задается в MarkersRules (скрипт).\nМожет быть отрицательным.", null)]
		[field: SerializeField]
		public float RadiusOffset { get; private set; }

		public void OnBeforeSerialize()
		{
		}

		public void OnAfterDeserialize()
		{
		}
	}
}
