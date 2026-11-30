using Kefir.InspectorAttributes;
using UnityEngine;

namespace Game.Global.FeatureToggles
{
	[InfoBox("Локальное включение и отключение фич игры.", KMessageType.Info, null)]
	public class FeatureTogglesScriptableObject : ScriptableObject
	{
		[field: SerializeField]
		public PlaytestVisitCityMode VisitCityMode { get; private set; }
	}
}
