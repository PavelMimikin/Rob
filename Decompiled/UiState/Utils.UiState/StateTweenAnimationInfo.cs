using System;
using UnityEngine;
using Utils.TweenAnimation;

namespace Utils.UiState;

[Serializable]
public class StateTweenAnimationInfo : StateInfo<Utils.TweenAnimation.TweenAnimation>
{
	public enum TweenAction
	{
		None,
		Play,
		PlayReversed,
		Stop,
		SetProgress
	}

	[SerializeField]
	private TweenAction _action;

	[SerializeField]
	[Range(0f, 1f)]
	private float _progress;

	public TweenAction Action
	{
		get
		{
			return TweenAction.None;
		}
		set
		{
		}
	}

	public float Progress
	{
		get
		{
			return 0f;
		}
		set
		{
		}
	}

	public override void Apply(Utils.TweenAnimation.TweenAnimation target)
	{
	}

	public override void Take(Utils.TweenAnimation.TweenAnimation target)
	{
	}
}
