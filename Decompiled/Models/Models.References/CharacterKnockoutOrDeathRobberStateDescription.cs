using Framework.Core.Identified;

namespace Models.References;

public class CharacterKnockoutOrDeathRobberStateDescription : Identified
{
	public static CharacterKnockoutOrDeathRobberStateDescription Idle { get; }

	public static CharacterKnockoutOrDeathRobberStateDescription IsSurrendered { get; }

	public static CharacterKnockoutOrDeathRobberStateDescription IsHandcuffing { get; }

	public static CharacterKnockoutOrDeathRobberStateDescription IsHandcuffed { get; }

	private CharacterKnockoutOrDeathRobberStateDescription(string id)
		: base(null)
	{
	}
}
