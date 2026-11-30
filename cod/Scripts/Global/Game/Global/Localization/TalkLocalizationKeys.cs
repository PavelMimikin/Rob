using UnityEngine;
using UnityEngine.Localization;

namespace Game.Global.Localization
{
	public class TalkLocalizationKeys : ScriptableObject
	{
		[field: Header("Phrases")]
		[field: SerializeField]
		public LocalizedString StartTalkPhrase { get; private set; }

		[field: SerializeField]
		public LocalizedString EndTalkPhrase { get; private set; }

		[field: SerializeField]
		public LocalizedString BackPhrase { get; private set; }
	}
}
