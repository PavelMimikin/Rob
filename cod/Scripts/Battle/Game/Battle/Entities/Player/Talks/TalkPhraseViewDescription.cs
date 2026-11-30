using AK.Wwise;
using Core;
using Game.Global.Settings;
using Kefir.InspectorAttributes;
using UnityEngine;

namespace Game.Battle.Entities.Player.Talks
{
	[InfoBox("Ключи для TalkSoundLanguageViewDescription смотрите в SoundLocalizationSettings.", KMessageType.Info, null)]
	public class TalkPhraseViewDescription : ViewDescriptions<SoundLocalizationDescription, TalkSoundLanguageViewDescription>
	{
		[field: SerializeField]
		public AnimationClip AnimationClip { get; private set; }

		[field: SerializeField]
		public Event SoundEvent { get; private set; }
	}
}
