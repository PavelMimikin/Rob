namespace Game.Battle.DialogInteraction;

public class DialogInteractionSoundModel
{
	public string SoundGuid { get; private set; }

	public bool IsRequested => false;

	public void Request(string soundGuid)
	{
	}

	public void Clear()
	{
	}
}
