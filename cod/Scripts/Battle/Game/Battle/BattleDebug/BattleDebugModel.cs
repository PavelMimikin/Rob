using System.Diagnostics;
using Game.Battle.EntityModel.Player.Debug;
using Game.Battle.VoiceChat;
using Models.Models.PhysicsDebug.Models.PhysicsDebugEnabled;
using Models.Models.PhysicsDebug.Models.PhysicsDebugModel;

namespace Game.Battle.BattleDebug
{
	public class BattleDebugModel
	{
		private static BattleDebugModel _instance;

		public static BattleDebugModel Instance
		{
			get
			{
				return null;
			}
		}

		public PhysicsDebugEnabledModel PhysicsDebugEnabledModel { get; private set; }

		public IPhysicsDebugModel PhysicsDebugModel { get; private set; }

		public VoiceChatBattleDebugModel VoiceChatBattleDebugModel { get; private set; }

		public ShotBlockedDebugModel ShotBlockedDebugModel { get; private set; }

		public RecoilDebugModel RecoilDebugModel { get; private set; }

		private BattleDebugModel()
		{
		}

		[Conditional("DEVELOP")]
		public void Init()
		{
		}

		[Conditional("DEVELOP")]
		public void Clear()
		{
		}
	}
}
