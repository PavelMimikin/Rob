using System;
using Kefir.InspectorAttributes;
using UnityEngine;
using UnityEngine.UIElements;

namespace Game.Battle.Markers.Sound
{
	[Serializable]
	public class SoundMarkerDescription : ISerializationCallbackReceiver
	{
		[HideInInspector]
		[SerializeField]
		private string _name;

		[field: SerializeField]
		[field: FilterEnumField]
		public Marker Marker { get; private set; }

		[field: SerializeField]
		public SoundMarkerRadiusDescription.Radius Radius { get; private set; }

		[field: TooltipIcon("Вращается ли иконка по направлению стрелки.", null)]
		[field: SerializeField]
		public bool HasRotatableIcon { get; private set; }

		[field: Space]
		[field: TooltipIcon("Время жизни маркера. Секунды.", null)]
		[field: SerializeField]
		public float LifeTime { get; private set; }

		[field: TooltipIcon("Время исчезновения маркера. Секунды.\nНачинается после окончания LifeTime.", null)]
		[field: SerializeField]
		public float FadeOutTime { get; private set; }

		[field: TooltipIcon("Дистанция, с которой маркер начинает уходить в альфу в зависимости от расстояния до него.\nРекомендуется настраивать в соответствии с MaxDistance из MarkerViewDescription.", null)]
		[field: SerializeField]
		public float AlwaysVisibleDistance { get; private set; }

		[field: TooltipIcon("Задержка перед показом маркера. Секунды.\nОтсчитывается от первого события звука. Маркер показывается, только если звук не прерывался всю задержку (события приходили не реже, чем раз в LifeTime). 0 — показывать сразу.", null)]
		[field: SerializeField]
		public float ShowDelay { get; private set; }

		[field: TooltipIcon("Окно повтора. Секунды.\nЕсли новый звук начался не позже этого времени после последнего события предыдущего звука, маркер показывается сразу, без ShowDelay. 0 — задержка всегда.", null)]
		[field: SerializeField]
		public float RepeatWindow { get; private set; }

		[field: TooltipIcon("Не показывать маркер, пока игрок сидит в транспорте.", null)]
		[field: SerializeField]
		public bool HideWhenPlayerInVehicle { get; private set; }

		public void OnBeforeSerialize()
		{
		}

		public void OnAfterDeserialize()
		{
		}
	}
}
