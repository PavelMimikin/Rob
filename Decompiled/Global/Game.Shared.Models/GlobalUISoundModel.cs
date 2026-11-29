using System.Collections.Generic;
using AK.Wwise;
using SharedType;

namespace Game.Shared.Models;

public class GlobalUISoundModel
{
	public enum TutorialState
	{
		None,
		TutorialNew,
		TutorialCompleted
	}

	private readonly Dictionary<GlobalUISoundType, Event> _sounds;

	public TutorialState TutorialType { get; private set; }

	public Dictionary<GlobalUISoundType, Event> ActiveSounds { get; }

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
