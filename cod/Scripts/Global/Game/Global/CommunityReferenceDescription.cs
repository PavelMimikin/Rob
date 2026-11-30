using UnityEngine;
using UnityEngine.Localization;

namespace Game.Global
{
	public class CommunityReferenceDescription : ScriptableObject
	{
		private const string _missingRefValue = "https://kefirgames.com/";

		[SerializeField]
		private string _telegramReference;

		[SerializeField]
		private string _discordReference;

		[field: SerializeField]
		public LocalizedString JoinDiscord { get; private set; }

		public string Telegram
		{
			get
			{
				return null;
			}
		}

		public string Discord
		{
			get
			{
				return null;
			}
		}
	}
}
