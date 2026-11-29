using System;
using System.Collections.Generic;
using Models.HitBox.Animation;
using Models.HitBox.Data;
using Models.Models.BattleCharacter;
using Models.Models.Content;
using Models.Models.Skeleton;
using Models.Models.SkeletonAnimation;
using Models.Models.TransformModel;
using Models.Models.WorldEntities;
using Models.Physics.PhysicsBodies;
using Models.References.Character;

namespace Models.HitBox.Utils;

public static class HitBoxLogic
{
	private const int _charactersDataCharacterSize = 7;

	private static float[] _bonesParentData;

	private static float[] _hitBoxesBonesData;

	private static readonly float[] _unitYData;

	private static readonly List<(AnimationClip AnimationClip, float Weight)> _animationClips;

	private static readonly List<(AnimationClipFrame AnimationClipFrame, float Weight)> _animationClipFrames;

	public static void CalculateBattleCharacterSkeleton(BattleCharacterModel character, SkeletonConfig skeletonDescription, WorldEntitiesModel worldEntitiesModel, ContentCacheModel contentCacheModel, long now, float dt)
	{
	}

	private static void ApplyMask(SkeletonConfig skeletonDescription, byte mask, ReadOnlySpan<float> maskBonesData, Span<float> bonesData)
	{
	}

	private static void CalculatePoseByAnimationClips(List<(AnimationClip AnimationClip, float Weight)> animationClips, float normalizedTime, SkeletonConfig skeletonDescription, Span<float> bonesData)
	{
	}

	public static void UpdateHitBoxCharactersDataCapacity(HitBoxCharactersData hitBoxCharactersData, int charactersCount, SkeletonConfig skeletonDescription)
	{
	}

	private static void UpdateCapacity<T>(ref T[] container, int capacity)
	{
	}

	private static int GetBonesDataCapacity(int charactersCount, SkeletonConfig skeletonDescription)
	{
		return 0;
	}

	private static int GetCharactersDataCapacity(int charactersCount)
	{
		return 0;
	}

	private static int GetCharactersBodyDataCapacity(int charactersCount)
	{
		return 0;
	}

	public static void AddHitBoxCharacterItem(HitBoxCharactersData hitBoxCharactersData, int characterIndex, PhysicsBodyId bodyId, int previousHitBoxId, SkeletonModel skeletonModel, ITransformModel transformModel, SkeletonAnimationModel skeletonAnimationModel)
	{
	}

	private static void AddBonesDataItem(Span<float> bonesData, int characterIndex, SkeletonModel skeletonModel)
	{
	}

	private static void AddCharactersDataItem(float[] charactersData, int characterIndex, ITransformModel transformModel, SkeletonAnimationModel skeletonAnimationModel)
	{
	}

	private static void AddCharactersBodyDataItem(PhysicsBodyId[] charactersBodyData, int characterIndex, PhysicsBodyId bodyId)
	{
	}

	private static void AddCharactersPreviousHitBoxIdDataItem(int[] charactersHitBoxIdData, int characterIndex, int previousHitBoxId)
	{
	}

	public static void CalculateCharacterHitBoxes(HitBoxCharactersData hitBoxCharactersData, int charactersCount, SkeletonConfig skeletonDescription, SkeletonHitBoxConfig hitBoxDescription, HitBoxesData hitBoxesData)
	{
	}
}
