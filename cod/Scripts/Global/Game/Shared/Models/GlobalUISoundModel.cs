using System.Collections.Generic;
using System.Runtime.CompilerServices;
using AK.Wwise;
using SharedType;

namespace Game.Shared.Models
{
	public class GlobalUISoundModel
	{
		public enum TutorialState
		{
			None = 0,
			TutorialNew = 1,
			TutorialCompleted = 2
		}

		private readonly Dictionary<GlobalUISoundType, Event> _sounds;

		[CompilerGenerated]
		private readonly Dictionary<GlobalUISoundType, Event> _003CActiveSounds_003Ek__BackingField;

		public TutorialState TutorialType { get; private set; }

		public Dictionary<GlobalUISoundType, Event> ActiveSounds
		{
			[CompilerGenerated]
			get
			{
				return _003CActiveSounds_003Ek__BackingField;
			}
		}

		public Event GetSoundEvent(GlobalUISoundType uiSoundType)
		{
			return null;
		}

		public void SetSound(GlobalUISoundType uiSoundType, Event soundEvent)
		{
		}

		public void PlaySound(GlobalUISoundType uiSoundType)
		{
		}

		public void PlayTutorial(TutorialState state)
		{
		}

		public void Clear()
		{
		}
	}
}
