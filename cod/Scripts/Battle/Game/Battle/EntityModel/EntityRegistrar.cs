using Core;
using Game.Targets;
using Models.References;
using UnityEngine.Localization;

namespace Game.Battle.EntityModel
{
	public static class EntityRegistrar
	{
		public static void SetNameIfEmpty(ITargetObject targetObject, LocalizedString name)
		{
		}

		public static void Register(string id, BattleModel battleModel, ITargetProvider targetProvider, ITargetObject targetObject, ITargetSubsystem targetSubsystem, bool isDynamic, PingMarkTypeDescription pingMarkType, IRegisterDisposable registerDisposable)
		{
		}

		public static void RegisterInTargetSubsystem(string id, ITargetProvider targetProvider, ITargetObject targetObject, ITargetSubsystem targetSubsystem, IRegisterDisposable registerDisposable)
		{
		}

		public static void RegisterPingMarkerColliders(BattleModel battleModel, PingMarkTypeDescription pingMarkType, ITargetObject targetObject, IRegisterDisposable registerDisposable)
		{
		}

		public static void RegisterTargetHintObject(BattleModel battleModel, ITargetObject targetObject, bool isDynamic, IRegisterDisposable registerDisposable)
		{
		}
	}
}
