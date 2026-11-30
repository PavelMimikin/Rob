using System;
using Kefir.InspectorAttributes;
using UnityEngine;
using UnityEngine.UIElements;

namespace Game.Battle.Markers
{
	[Serializable]
	public class MarkerLimitationsDescription : ISerializationCallbackReceiver
	{
		[SerializeField]
		[HideInInspector]
		private string _name;

		[field: SerializeField]
		[field: FilterEnumField]
		public Marker Marker { get; private set; }

		[field: TooltipIcon("Максимальная количество маркеров данного типа.\nПри превышении будут рисоваться N ближайших.", null)]
		[field: SerializeField]
		public int MaxCount { get; private set; }

		public void OnBeforeSerialize()
		{
		}

		public void OnAfterDeserialize()
		{
		}
	}
}
