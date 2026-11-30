using AK.Wwise;
using Core;
using Models.References.Radio;
using UnityEngine;
using UnityEngine.Localization;

namespace Game.Battle.Radio
{
	public class RadioStationViewDescriptions : ViewDescriptions<RadioStationDescription, RadioStationViewDescription>
	{
		[SerializeField]
		public Event RadioEnabled;

		[SerializeField]
		public LocalizedString DisableText;

		public RadioStationDescription GetNext(RadioStationDescription key)
		{
			return null;
		}
	}
}
