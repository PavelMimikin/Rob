using System.Collections.Generic;
using Models.Models;
using Models.References.Character.Customizer;

namespace Models.References.Debt
{
	public class DebtComputedConfig
	{
		private readonly HashSet<CharacterBodyDescription> _rewardBodySkins;

		private readonly HashSet<CharacterFBodyDescription> _rewardFBodySkins;

		public DebtComputedConfig(global::Models.Models.References references)
		{
		}

		public bool IsRewardSkin(CharacterBodyDescription skin)
		{
			return false;
		}

		public bool IsRewardSkin(CharacterFBodyDescription skin)
		{
			return false;
		}
	}
}
