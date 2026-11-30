using System.Collections.Generic;
using AK.Wwise;
using SharedType;

namespace Game.Shared.Models
{
	public class BattleUISoundModel
	{
		private readonly Dictionary<BattleUISoundType, Event> _sounds;

		private readonly Dictionary<BattleUISoundType, Event> _activeSounds;

		public Dictionary<BattleUISoundType, Event>.ValueCollection Sounds
		{
			get
			{
				return null;
			}
		}

		public void SetSound(BattleUISoundType uiSoundType, Event soundEvent)
		{
		}

		public void PlaySound(BattleUISoundType uiSoundType)
		{
		}

		public void Clear()
		{
		}
	}
}
