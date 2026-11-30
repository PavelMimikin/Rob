using System;
using System.Runtime.CompilerServices;
using System.Text;
using Content.Disposable;
using UnityEngine;

namespace Game.Realm.Map.HomeMarker
{
	public abstract class RealmMapMarker : IEquatable<RealmMapMarker>
	{
		public class Location : RealmMapMarker, IEquatable<Location>
		{
			[System.Runtime.CompilerServices.Nullable(1)]
			[CompilerGenerated]
			protected override Type EqualityContract
			{
				[System.Runtime.CompilerServices.NullableContext(1)]
				[CompilerGenerated]
				get
				{
					return null;
				}
			}

			public IDisposableContent<RealmLocationMarkerView> LocationContent { get; set; }

			public Location(IDisposableContent<RealmLocationMarkerView> LocationContent, Vector3 TargetWorldPosition)
				: base(null, default(Vector3), false)
			{
			}//IL_0004: Unknown result type (might be due to invalid IL or missing references)
			//IL_000a: Unknown result type (might be due to invalid IL or missing references)


			[System.Runtime.CompilerServices.NullableContext(1)]
			[CompilerGenerated]
			public override string ToString()
			{
				return null;
			}

			[System.Runtime.CompilerServices.NullableContext(1)]
			[CompilerGenerated]
			protected override bool PrintMembers(StringBuilder builder)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public static bool operator !=(Location left, Location right)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public static bool operator ==(Location left, Location right)
			{
				return false;
			}

			[CompilerGenerated]
			public override int GetHashCode()
			{
				return 0;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public override bool Equals(object obj)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public sealed override bool Equals(RealmMapMarker other)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public virtual bool Equals(Location other)
			{
				return false;
			}

			[CompilerGenerated]
			protected Location([System.Runtime.CompilerServices.Nullable(1)] Location original)
				: base(null, default(Vector3), false)
			{
			}//IL_0004: Unknown result type (might be due to invalid IL or missing references)
			//IL_000a: Unknown result type (might be due to invalid IL or missing references)


			[CompilerGenerated]
			public void Deconstruct(out IDisposableContent<RealmLocationMarkerView> LocationContent, out Vector3 TargetWorldPosition)
			{
				//IL_0004: Unknown result type (might be due to invalid IL or missing references)
				LocationContent = null;
				TargetWorldPosition = default(Vector3);
			}
		}

		public class Home : RealmMapMarker, IEquatable<Home>
		{
			[System.Runtime.CompilerServices.Nullable(1)]
			[CompilerGenerated]
			protected override Type EqualityContract
			{
				[System.Runtime.CompilerServices.NullableContext(1)]
				[CompilerGenerated]
				get
				{
					return null;
				}
			}

			public IDisposableContent<RealmHomeMarkerView> HomeContent { get; set; }

			public Home(IDisposableContent<RealmHomeMarkerView> HomeContent, Vector3 TargetWorldPosition)
				: base(null, default(Vector3), false)
			{
			}//IL_0004: Unknown result type (might be due to invalid IL or missing references)
			//IL_000a: Unknown result type (might be due to invalid IL or missing references)


			[System.Runtime.CompilerServices.NullableContext(1)]
			[CompilerGenerated]
			public override string ToString()
			{
				return null;
			}

			[System.Runtime.CompilerServices.NullableContext(1)]
			[CompilerGenerated]
			protected override bool PrintMembers(StringBuilder builder)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public static bool operator !=(Home left, Home right)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public static bool operator ==(Home left, Home right)
			{
				return false;
			}

			[CompilerGenerated]
			public override int GetHashCode()
			{
				return 0;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public override bool Equals(object obj)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public sealed override bool Equals(RealmMapMarker other)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public virtual bool Equals(Home other)
			{
				return false;
			}

			[CompilerGenerated]
			protected Home([System.Runtime.CompilerServices.Nullable(1)] Home original)
				: base(null, default(Vector3), false)
			{
			}//IL_0004: Unknown result type (might be due to invalid IL or missing references)
			//IL_000a: Unknown result type (might be due to invalid IL or missing references)


			[CompilerGenerated]
			public void Deconstruct(out IDisposableContent<RealmHomeMarkerView> HomeContent, out Vector3 TargetWorldPosition)
			{
				//IL_0004: Unknown result type (might be due to invalid IL or missing references)
				HomeContent = null;
				TargetWorldPosition = default(Vector3);
			}
		}

		[System.Runtime.CompilerServices.Nullable(1)]
		[CompilerGenerated]
		protected virtual Type EqualityContract
		{
			[System.Runtime.CompilerServices.NullableContext(1)]
			[CompilerGenerated]
			get
			{
				return null;
			}
		}

		public IDisposableContent<RealmMarkerView> Content { get; set; }

		public bool IsLocked { get; set; }

		public Vector3 TargetWorldPosition { get; set; }

		protected RealmMapMarker(IDisposableContent<RealmMarkerView> Content, Vector3 TargetWorldPosition, bool IsLocked)
		{
		}

		[System.Runtime.CompilerServices.NullableContext(1)]
		[CompilerGenerated]
		public override string ToString()
		{
			return null;
		}

		[System.Runtime.CompilerServices.NullableContext(1)]
		[CompilerGenerated]
		protected virtual bool PrintMembers(StringBuilder builder)
		{
			return false;
		}

		[System.Runtime.CompilerServices.NullableContext(2)]
		[CompilerGenerated]
		public static bool operator !=(RealmMapMarker left, RealmMapMarker right)
		{
			return false;
		}

		[System.Runtime.CompilerServices.NullableContext(2)]
		[CompilerGenerated]
		public static bool operator ==(RealmMapMarker left, RealmMapMarker right)
		{
			return false;
		}

		[CompilerGenerated]
		public override int GetHashCode()
		{
			return 0;
		}

		[System.Runtime.CompilerServices.NullableContext(2)]
		[CompilerGenerated]
		public override bool Equals(object obj)
		{
			return false;
		}

		[System.Runtime.CompilerServices.NullableContext(2)]
		[CompilerGenerated]
		public virtual bool Equals(RealmMapMarker other)
		{
			return false;
		}

		[CompilerGenerated]
		protected RealmMapMarker([System.Runtime.CompilerServices.Nullable(1)] RealmMapMarker original)
		{
		}

		[CompilerGenerated]
		public void Deconstruct(out IDisposableContent<RealmMarkerView> Content, out Vector3 TargetWorldPosition, out bool IsLocked)
		{
			//IL_0004: Unknown result type (might be due to invalid IL or missing references)
			Content = null;
			TargetWorldPosition = default(Vector3);
			IsLocked = default(bool);
		}
	}
}
