using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Framework.Async.Awaiter;
using Models.HitBox.Animation;
using Models.Physics.Scene;
using Models.References.Character;
using Models.References.Location;
using Models.References.RandomStaticGeometry;

namespace Models.Models.Content
{
	public class ContentCacheModel : IDisposable
	{
		private readonly Dictionary<string, IAwaiter<bool>> _loadingContentPath;

		private readonly HashSet<string> _loadedContentPath;

		private readonly Dictionary<LocationDescription, PhysicsData> _locationStaticGeometry;

		private readonly Dictionary<LocationDescription, LocationRandomStaticGeometryDescription> _locationRandomStaticGeometry;

		private readonly Dictionary<int, AnimationBlendTree> _animations;

		public bool IsLoaded(string path)
		{
			return false;
		}

		public bool TryGetLoadingAwaiter(string path, out IAwaiter<bool> awaiter)
		{
			awaiter = null;
			return false;
		}

		public void AddLoadingContent(string path, IAwaiter<bool> awaiter)
		{
		}

		public void RemoveLoadingContent(string path)
		{
		}

		public void FinishLoadingContent(string path)
		{
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public PhysicsData GetLocationStaticGeometry(LocationDescription location)
		{
			return null;
		}

		public void AddLocationStaticGeometry(LocationDescription location, PhysicsData physicsData)
		{
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public LocationRandomStaticGeometryDescription GetLocationRandomStaticGeometry(LocationDescription location)
		{
			return null;
		}

		public void AddLocationRandomStaticGeometry(LocationDescription location, LocationRandomStaticGeometryDescription randomStaticGeometryDescription)
		{
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public AnimationBlendTree GetAnimation(BlendTreeDescription blendTree)
		{
			return null;
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public AnimationBlendTree GetAnimation(EmotionBlendTreeDescription blendTree)
		{
			return null;
		}

		public void AddAnimations(Dictionary<int, AnimationBlendTree> animations)
		{
		}

		public void Dispose()
		{
		}
	}
}
