using System;
using Models.References.Character;
using UnityEngine;

namespace Game.Global.CharacterAnimation.ViewDescriptions
{
	[Serializable]
	public class AnimatorControllerReference
	{
		[SerializeField]
		private AnimatorLayerValue _layer;

		[SerializeField]
		private RuntimeAnimatorController _controller;

		public BattleCharacterAnimatorLayerDescription Layer
		{
			get
			{
				return null;
			}
		}

		public string LayerId
		{
			get
			{
				return null;
			}
		}

		public RuntimeAnimatorController Controller
		{
			get
			{
				return null;
			}
		}
	}
}
