using Framework.Ecs.System;
using Framework.Ecs.Tick;
using Models.Models.BattleCharacterStateModel;
using Models.Models.FallDamageTrack;
using Models.Models.PhysicsDebug.Data.BattleCharacter;
using Models.Models.PhysicsDebug.Models.PhysicsDebugEnabled;
using Models.Models.PhysicsDebug.Models.PhysicsDebugModel;
using Models.Models.Request;
using Models.Models.TransformModel;
using Models.References.Character.FallDamage;

namespace Models.Systems;

public class FallDamageTrackSystem : System<(int id, RequestModel<FallDamageTrackRequestDescription> fallDamageTrackRequest, RequestModel<float> fallDamageRequest, FallDamageTrackModel fallDamageTrack, ITransformModel transform, IBattleCharacterStateModel state)>
{
	private readonly PhysicsDebugEnabledModel _physicsDebugEnabledModel;

	private readonly IPhysicsDebugModel _physicsDebugModel;

	public FallDamageTrackSystem(PhysicsDebugEnabledModel physicsDebugEnabledModel, IPhysicsDebugModel physicsDebugModel)
		: base(0)
	{
	}

	protected override void Tick(ITick tick)
	{
	}

	private static void StartTrack(FallDamageTrackModel fallDamageTrack, ITransformModel transform)
	{
	}

	private static void StopTrack(FallDamageTrackModel fallDamageTrack, RequestModel<float> fallDamageRequest, ITransformModel transform, PhysicsDebugBattleCharacterTickData physicsDebug)
	{
	}

	private static void InterruptTrack(FallDamageTrackModel fallDamageTrack)
	{
	}

	private static void WriteFallDamageTrackStateToDebug(PhysicsDebugBattleCharacterTickData physicsDebug, FallDamageTrackModel fallDamageTrack)
	{
	}

	private static void WriteFallDamageTrackStopDistance(PhysicsDebugBattleCharacterTickData physicsDebug, float fallDamageTrackStopDistance)
	{
	}
}
