using System.Runtime.CompilerServices;
using Framework.Replication.Data.Primitive;
using Models.Models.PrimitiveModel;

namespace Models.Models.Roulette
{
	public class CharacterRouletteRewardModel
	{
		[CompilerGenerated]
		private readonly IPrimitiveModel<int> _003CCharacterRouletteReward_003Ek__BackingField;

		public IPrimitiveModel<int> CharacterRouletteReward
		{
			[CompilerGenerated]
			get
			{
				return _003CCharacterRouletteReward_003Ek__BackingField;
			}
		}

		public bool HasReward
		{
			get
			{
				return false;
			}
		}

		public CharacterRouletteRewardModel(IPrimitiveData<int> data)
		{
		}
	}
}
