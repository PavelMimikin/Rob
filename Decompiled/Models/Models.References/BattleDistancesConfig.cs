using References.Attributes;

namespace Models.References;

[BinarySerializable]
public class BattleDistancesConfig
{
	public float MaxAvailableInteractDistance { get; }

	public float MaxAvailableInteractSqrDistance { get; }

	public float DefaultInteractDistance { get; }

	public float DefaultInteractSqrDistance { get; }

	public float SubscribeEntityStartDistance { get; }

	public float SubscribeEntityStartSqrDistance { get; }

	public float SubscribeEntityOffsetDistance { get; }

	public long ThreatenNpcDistance { get; }

	public long ThreatenNpcSqrDistance { get; }

	public float CharacterBecomesHiddenByShroudOrBushStartingFromDistance { get; }

	public float CharacterBecomesHiddenByShroudOrBushStartingFromDistanceSqr { get; }

	public float PlanningBoardDistance { get; }

	public float PlanningBoardSqrDistance { get; }

	public float TrunkStartInteractDistance { get; }

	public float BuyerStartInteractDistance { get; }

	public float BuyerSubscribeOffsetDistance { get; }

	public float ChangeRolePartyDistance { get; }

	public float ChangeRolePartySqrDistance { get; }

	public float CopRewardBoxInteractDistance => 0f;

	public float PersonalRepositoryStartInteractDistance { get; }

	public float PersonalRepositorySubscribeOffsetDistance { get; }

	public float PoliceBadgeRepositoryStartInteractDistance { get; }

	public float PoliceBadgeRepositorySubscribeOffsetDistance { get; }

	public BattleDistancesConfig(float maxAvailableInteractDistance, float defaultInteractDistance, float subscribeEntityStartDistance, float subscribeEntityOffsetDistance, long threatenNpcDistance, float characterBecomesHiddenByShroudOrBushStartingFromDistance, float planningBoardDistance, float trunkStartInteractDistance, float buyerStartInteractDistance, float buyerSubscribeOffsetDistance, float changeRolePartyDistance, float personalRepositoryStartInteractDistance, float personalRepositorySubscribeOffsetDistance, float policeBadgeRepositoryStartInteractDistance, float policeBadgeRepositorySubscribeOffsetDistance)
	{
	}
}
