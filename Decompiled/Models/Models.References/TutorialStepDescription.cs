using Framework.Replication.Enum;
using Framework.Replication.EnumItem;

namespace Models.References;

public class TutorialStepDescription : EnumItem
{
	private static readonly Enum<TutorialStepDescription> _enum;

	public static ReadOnlyEnum<TutorialStepDescription> Enum => null;

	public bool IsPrisonStep { get; }

	public bool IsHubStep { get; }

	public bool IsCityStep { get; }

	public static TutorialStepDescription PrisonFirstTattooTalk { get; }

	public static TutorialStepDescription PrisonFirstTattoo { get; }

	public static TutorialStepDescription PrisonEscapeTalk { get; }

	public static TutorialStepDescription PrisonEscape { get; }

	public static TutorialStepDescription HubStartTalk { get; }

	public static TutorialStepDescription HubRentCar { get; }

	public static TutorialStepDescription HubGetInACar { get; }

	public static TutorialStepDescription HubLeave { get; }

	public static TutorialStepDescription CityEnter { get; }

	public static TutorialStepDescription CityBecomeRobber { get; }

	public static TutorialStepDescription CityFirstRobbery { get; }

	public static TutorialStepDescription CityLeave { get; }

	public static TutorialStepDescription HubFinishTalk { get; }

	public static TutorialStepDescription Finished { get; }

	public static TutorialStepDescription Default => null;

	private TutorialStepDescription(string id, bool isPrisonStep = false, bool isHubStep = false, bool isCityStep = false)
		: base(null, 0)
	{
	}
}
