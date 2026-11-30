using AK.Wwise;
using UnityEngine;

namespace Game.Battle.EntityModel.BattleCharacter.SoundHandling
{
	[RequireComponent(typeof(Animator))]
	public class CharacterFootstepsEventView : MonoBehaviour
	{
		private const int LayerOffset = 100;

		private const int MoveModeOffset = 10;

		private const int ExtraordinaryIndex = 1000;

		private static readonly Vector2 _crouchMode;

		private static readonly Vector2 _walkMode;

		private static readonly Vector2 _jogMode;

		private static readonly Vector2[] _modes;

		private static readonly Vector2 _f;

		private static readonly Vector2 _fr;

		private static readonly Vector2 _r;

		private static readonly Vector2 _br;

		private static readonly Vector2 _b;

		private static readonly Vector2 _bl;

		private static readonly Vector2 _l;

		private static readonly Vector2 _fl;

		private static readonly Vector2[] _directions;

		private static readonly Vector2[] _knockedDirections;

		private int _mostWeightedMovementIndex;

		private int _movementSetIndex;

		private Animator _animator;

		[field: SerializeField]
		public GameObject SoundGameObject { get; private set; }

		[field: SerializeField]
		public Event FootstepEvent { get; private set; }

		private void Awake()
		{
		}

		public void SetMovementSet(int movementSetIndex)
		{
		}

		private void Update()
		{
		}

		private int CalculateCurrentIndex()
		{
			return 0;
		}

		private int ResolveClosest(Vector2 blendValue, Vector2[] points)
		{
			return 0;
		}

		private void Footstep(int index)
		{
		}
	}
}
