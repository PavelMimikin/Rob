using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace Tripolygon.UModelerX.Runtime
{
	public class UMXModifierDescriptor
	{
		private static readonly Dictionary<Type, UMXModifierDescriptor> descriptorByType;

		private static readonly Dictionary<string, UMXModifierDescriptor> descriptorByName;

		private static UMXModifierDescriptor[] descriptors;

		private readonly UMXModifierAttribute attribute;

		[CompilerGenerated]
		private readonly Type _003CModifierType_003Ek__BackingField;

		[CompilerGenerated]
		private readonly string _003CName_003Ek__BackingField;

		[CompilerGenerated]
		private readonly string _003CGroup_003Ek__BackingField;

		[CompilerGenerated]
		private readonly int _003CPriority_003Ek__BackingField;

		[CompilerGenerated]
		private readonly string _003CDisplayName_003Ek__BackingField;

		[CompilerGenerated]
		private readonly string _003CDescription_003Ek__BackingField;

		[CompilerGenerated]
		private readonly string _003CDocumentUrl_003Ek__BackingField;

		[CompilerGenerated]
		private readonly bool _003CIsBrowsable_003Ek__BackingField;

		public Type ModifierType
		{
			[CompilerGenerated]
			get
			{
				return _003CModifierType_003Ek__BackingField;
			}
		}

		public string Name
		{
			[CompilerGenerated]
			get
			{
				return _003CName_003Ek__BackingField;
			}
		}

		public virtual string Group
		{
			[CompilerGenerated]
			get
			{
				return _003CGroup_003Ek__BackingField;
			}
		}

		public virtual int Priority
		{
			[CompilerGenerated]
			get
			{
				return _003CPriority_003Ek__BackingField;
			}
		}

		public virtual string DisplayName
		{
			[CompilerGenerated]
			get
			{
				return _003CDisplayName_003Ek__BackingField;
			}
		}

		public virtual string Description
		{
			[CompilerGenerated]
			get
			{
				return _003CDescription_003Ek__BackingField;
			}
		}

		public virtual string DocumentUrl
		{
			[CompilerGenerated]
			get
			{
				return _003CDocumentUrl_003Ek__BackingField;
			}
		}

		public virtual bool IsBrowsable
		{
			[CompilerGenerated]
			get
			{
				return _003CIsBrowsable_003Ek__BackingField;
			}
		}

		static UMXModifierDescriptor()
		{
		}

		public UMXModifierDescriptor(UMXModifierAttribute attribute, Type modifierType)
		{
		}

		public static UMXModifierDescriptor GetDescriptor(UMXModifier modifier)
		{
			return null;
		}

		public static UMXModifierDescriptor GetDescriptor(Type modifierType)
		{
			return null;
		}

		public static UMXModifierDescriptor GetDescriptor(string modifierTypeName)
		{
			return null;
		}

		public static UMXModifierDescriptor[] GetDescriptors()
		{
			return null;
		}

		public UMXModifier CreateInstance(UModelerXEditableMesh modelerMesh)
		{
			return null;
		}

		public UMXModifier DeserializeInstance(UModelerXEditableMesh modelerMesh)
		{
			return null;
		}

		public static UMXModifier CreateInstance(Type modifierType, UModelerXEditableMesh modelerMesh)
		{
			return null;
		}

		internal static UMXModifier CreateInstance(string modifierTypeName, UModelerXEditableMesh modelerMesh)
		{
			return null;
		}

		private static string ToModifierName(string modifierTypeName)
		{
			return null;
		}

		private static UMXModifierDescriptor CreateDescriptor(UMXModifierAttribute attribute, Type modifierType)
		{
			return null;
		}
	}
}
