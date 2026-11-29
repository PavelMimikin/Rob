using Game.Shared.Models.Screens;
using Models.References.Tattoo;

namespace Game.Global.Reputation;

public class ReputationDialogModel : ScreenModel
{
	public LocationTattooUnlockDescription LocationDescription;

	public ReputationMode ReputationMode;

	public int AwardSetDescriptionIndex;

	public string StartItemId { get; private set; }

	public ReputationSceneModel ReputationSceneModel { get; }

	public void Open(string id)
	{
	}

	public void Open()
	{
	}

	public void Open(LocationTattooUnlockDescription locationDescription, bool isActiveBlackScreen)
	{
	}
}
