using System;
using Models.References.Character;

namespace Game.Global.CharacterAnimation;

[Serializable]
public class AnimatorLayerValue
{
	private static string[] _ids;

	public string Id;

	public BattleCharacterAnimatorLayerDescription Description => null;

	public static string[] Ids => null;
}
