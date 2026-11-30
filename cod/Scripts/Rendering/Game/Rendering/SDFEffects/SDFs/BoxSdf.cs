using System;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace Game.Rendering.SDFEffects.SDFs
{
	[Serializable]
	public struct BoxSdf
	{
		[SerializeField]
		[HideInInspector]
		private Vector3 _localScaleOffset;

		[field: SerializeField]
		[field: Tooltip("Transform that the box's center, orientation, and size are relative to. Uses local position, rotation, and scale relative to the emitter when unset.")]
		public Transform RelativeTransform
		{
			[IsReadOnly]
			get;
			private set; }

		[field: SerializeField]
		public Vector3 LocalCenter
		{
			[IsReadOnly]
			get;
			private set; }

		[field: SerializeField]
		public Vector3 LocalRotation
		{
			[IsReadOnly]
			get;
			private set; }

		public Vector3 LocalScale
		{
			get
			{
				//IL_0002: Unknown result type (might be due to invalid IL or missing references)
				//IL_0008: Unknown result type (might be due to invalid IL or missing references)
				return default(Vector3);
			}
		}

		[field: SerializeField]
		public Vector3 Size
		{
			[IsReadOnly]
			get;
			private set; }

		[field: SerializeField]
		[field: Tooltip("Use this box's effect type instead of the emitter's effect type.")]
		public bool OverrideEffectType
		{
			[IsReadOnly]
			get;
			private set; }

		[field: SerializeField]
		public SDFEffectType Type
		{
			[IsReadOnly]
			get;
			private set; }

		public BoxSdf(Vector3 localCenter, Vector3 size, Transform relativeTransform = null, bool overrideEffectType = false, SDFEffectType type = SDFEffectType.All)
		{
			//IL_000a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0010: Unknown result type (might be due to invalid IL or missing references)
			//IL_0011: Unknown result type (might be due to invalid IL or missing references)
			//IL_0019: Unknown result type (might be due to invalid IL or missing references)
			//IL_001f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0020: Unknown result type (might be due to invalid IL or missing references)
			//IL_0028: Unknown result type (might be due to invalid IL or missing references)
			//IL_002e: Unknown result type (might be due to invalid IL or missing references)
			//IL_002f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0037: Unknown result type (might be due to invalid IL or missing references)
			//IL_003d: Unknown result type (might be due to invalid IL or missing references)
			//IL_003e: Unknown result type (might be due to invalid IL or missing references)
			RelativeTransform = null;
			LocalCenter = default(Vector3);
			LocalRotation = default(Vector3);
			_localScaleOffset = default(Vector3);
			Size = default(Vector3);
			OverrideEffectType = false;
			Type = SDFEffectType.All;
		}
	}
}
