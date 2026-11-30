using System.Collections.Generic;
using Cinemachine;
using UnityEngine;

namespace IK
{
	public class AnimationPlayQueue
	{
		private const int IkSteps = 5;

		private const int BufferSize = 4;

		private const int MaxAnimatedItemsCount = 16;

		private const int TotalBufferSize = 64;

		private const float _eps = 0.001f;

		private readonly ITransformSource _transformSource;

		private readonly TransformBuffer[] _transformationBuffers;

		private readonly CinemachineOffsetBuffer[] _cinemachineOffsetBuffers;

		private readonly CameraFovBuffer[] _fovBuffers;

		private readonly Dictionary<int, int> _transformBuffersIndexesByHash;

		private readonly Dictionary<int, int> _fovBuffersIndexesByHash;

		private readonly Dictionary<int, int> _offsetBuffersIndexesByHash;

		private readonly Dictionary<int, Transform> _inUse;

		private readonly Dictionary<int, CinemachineVirtualCamera> _camerasInUse;

		private readonly Dictionary<int, CinemachineCameraOffset> _cameraOffsetsInUse;

		private AnimationIKClip _currentClip;

		private AnimationIKClip _nextClip;

		private float _currentTime;

		private float _nextTime;

		private float _blend;

		private int _bufferFrom;

		private int _bufferTo;

		private int _bufferFallback;

		private int _bufferBlendResult;

		private int _inUseTransformCount;

		private int _inUseCameraFovCount;

		private int _inUseCinemachineOffsetCount;

		public bool IsEmpty
		{
			get
			{
				return false;
			}
		}

		public AnimationPlayQueue(ITransformSource transformSource)
		{
		}

		public void Enqueue(AnimationIKClip clip)
		{
		}

		public void Enqueue(AnimationIKClip clip, float timeOffset)
		{
		}

		public void Update(float dt)
		{
		}

		public void Clear()
		{
		}

		public void Evaluate(VisibleDistance distance = VisibleDistance.None)
		{
		}

		private void ProcessProperties(AnimationIKClip clip, float time, VisibleDistance distance, int from, int to)
		{
		}

		private static bool ValidateDistance(VisibleDistance distance, AnimationProperty property)
		{
			return false;
		}

		private void UpdateInUse(VisibleDistance distance, int bufferIndex)
		{
		}

		private void UpdateInUse(AnimationIKClip clip, VisibleDistance distance)
		{
		}

		internal void UpdateTransformResourceInUse(int transformHash)
		{
		}

		internal void UpdateIKResourcesInUse(int targetHash, int edgeHash, int midHash, int rootHash)
		{
		}

		internal void UpdateCameraResourceInUse(int transformHash)
		{
		}

		internal void UpdateCameraOffsetResourceInUse(int transformHash)
		{
		}

		internal void ProcessCameraFov(CameraFovAnimationProperty property, float nt)
		{
		}

		internal void ProcessCameraPosition(CameraPositionAnimationProperty property, float nt)
		{
		}

		internal void ProcessPosition(PositionAnimationProperty property, float nt)
		{
		}

		internal void ProcessRotation(RotationAnimationProperty property, float nt)
		{
		}

		internal void ProcessIK(IKAnimationProperty property)
		{
		}

		internal void ProcessKeepPosition(int transformHash)
		{
		}

		private void ModifyPosition(PositionAnimationProperty property, float nt, int boneHash)
		{
		}

		private void ModifyOrientation(RotationAnimationProperty property, float nt, int boneHash)
		{
		}

		private void ModifyCamera(CameraFovAnimationProperty property, float nt, int boneHash)
		{
		}

		private void ModifyCameraPosition(CameraPositionAnimationProperty property, float nt, int boneHash)
		{
		}

		private void KeepOriginalPositionAndRotation(int boneHash)
		{
		}

		private void ClearBuffers()
		{
		}

		private void ApplyTransformationsFrom(int bufferIndex)
		{
		}

		private void BlendTransformationsAndStashInto(int source1, int source2, int blendInto, int fallback)
		{
		}

		private void BlendTransform(int transformHash, Transform transform)
		{
		}

		private void BlendCamera(int transformHash)
		{
		}

		private void BlendCameraOffset(int transformHash)
		{
		}

		private bool GetInterval(float normalizedTime, IReadOnlyList<AnimationPropertyKey> keys, out int from, out int to, out float t)
		{
			from = default(int);
			to = default(int);
			t = default(float);
			return false;
		}

		private void UpdateBlend(float dt)
		{
		}

		private void UpdateNext(float dt)
		{
		}

		private void UpdateCurrent(float dt)
		{
		}

		private void ReplaceCurrentWithNext()
		{
		}

		private float SmoothTime(float time)
		{
			return 0f;
		}
	}
}
