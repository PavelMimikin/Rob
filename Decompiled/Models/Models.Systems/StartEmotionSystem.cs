using Framework.Ecs.System;
using Framework.Ecs.Tick;
using Models.Models.ArrestTarget;
using Models.Models.BattleSystemsAnalytics;
using Models.Models.BecomeRobber;
using Models.Models.CharacterInterrupt;
using Models.Models.CharacterValidation;
using Models.Models.Content;
using Models.Models.CustomizationModel;
using Models.Models.Emotion;
using Models.Models.Request;
using Models.Models.WorldInterruptModel;
using Models.References.Emotion;

namespace Models.Systems;

public class StartEmotionSystem : System<(int id, RequestModel<EmotionDescription> emotionRequest, EmotionModel emotionModel, CharacterInterruptModel characterInterruptModel, CharacterValidationModel validationModel, BecomeRobberModel becomeRobberModel, ArrestTargetModel arrestTargetModel, ICustomizationModel customizationModel)>
{
	private readonly IWorldInterruptModel _worldInterruptModel;

	private readonly IBattleSystemsAnalyticsModel _analyticsModel;

	private readonly ContentCacheModel _contentCacheModel;

	public StartEmotionSystem(IWorldInterruptModel worldInterruptModel, IBattleSystemsAnalyticsModel analyticsModel, ContentCacheModel contentCacheModel)
		: base(0)
	{
	}

	protected override void Tick(ITick tick)
	{
	}
}
