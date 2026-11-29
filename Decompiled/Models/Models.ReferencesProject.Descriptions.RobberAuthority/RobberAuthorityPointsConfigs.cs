using System.Collections.Generic;
using Models.References.Battle;
using Models.References.RobberAuthority;

namespace Models.ReferencesProject.Descriptions.RobberAuthority;

public static class RobberAuthorityPointsConfigs
{
	public static RobberAuthorityPointsConfig Default { get; }

	private static RobberAuthorityPointsConfig New(IReadOnlyList<int> stealItemPoints, IReadOnlyList<int> unlockObjectPoints, IReadOnlyList<int> unlockContainerPoints, IReadOnlyList<int> breakColliderPoints, IReadOnlyList<int> lootNodePoints, IReadOnlyList<int> hackSecurityPanelPoints, IReadOnlyList<int> breakCameraPoints, IReadOnlyList<int> interruptArrestingPoints, IReadOnlyDictionary<PlayerRoleDescription, IReadOnlyList<int>> damagePoints, IReadOnlyDictionary<PlayerRoleDescription, IReadOnlyList<int>> killPoints, IReadOnlyList<int> shotPoints, IReadOnlyList<int> fragExplosionPoints, IReadOnlyDictionary<PlayerRoleDescription, IReadOnlyList<int>> knockoutPoints, IReadOnlyList<float> salePointModifiers, IReadOnlyList<float> cargoExchangePointModifiers, IReadOnlyList<float> resolveEventPointModifiers, IReadOnlyList<int> setDrillPoints, IReadOnlyList<int> breachTrunkPoints, IReadOnlyList<int> chargeCumulativeItemPoints, IReadOnlyList<int> getAccessPoints, RobberAuthorityLevelDescription initialLevel, IReadOnlyDictionary<int, RobberAuthorityLevelDescription> startLevelByPartySize)
	{
		return null;
	}
}
