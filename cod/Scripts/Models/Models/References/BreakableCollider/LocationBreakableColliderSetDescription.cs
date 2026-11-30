using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Models.MathUtils;
using Models.References.HideObject;
using References.Attributes;

namespace Models.References.BreakableCollider
{
	[BinarySerializable]
	public class LocationBreakableColliderSetDescription
	{
		[CompilerGenerated]
		private readonly Func<BreakableColliderSetDescription> _003CDescriptionFunc_003Ek__BackingField;

		[CompilerGenerated]
		private readonly AABB _003CResetZoneAabb_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Lazy<IReadOnlyList<LocationHideObjectDescription>> _003CHideObjectsLazy_003Ek__BackingField;

		public Func<BreakableColliderSetDescription> DescriptionFunc
		{
			[CompilerGenerated]
			get
			{
				return _003CDescriptionFunc_003Ek__BackingField;
			}
		}

		public BreakableColliderSetDescription Description
		{
			get
			{
				return null;
			}
		}

		public AABB ResetZoneAabb
		{
			[CompilerGenerated]
			get
			{
				return _003CResetZoneAabb_003Ek__BackingField;
			}
		}

		public Lazy<IReadOnlyList<LocationHideObjectDescription>> HideObjectsLazy
		{
			[CompilerGenerated]
			get
			{
				return _003CHideObjectsLazy_003Ek__BackingField;
			}
		}

		public IReadOnlyList<LocationHideObjectDescription> HideObjects
		{
			get
			{
				return null;
			}
		}

		public LocationBreakableColliderSetDescription(Func<BreakableColliderSetDescription> descriptionFunc, AABB resetZoneAabb, Lazy<IReadOnlyList<LocationHideObjectDescription>> hideObjectsLazy)
		{
		}

		public static LocationBreakableColliderSetDescription New(BreakableColliderSetDescription description, AABB resetZoneAabb, IReadOnlyList<LocationHideObjectDescription> hideObjects)
		{
			return null;
		}
	}
}
