using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Reflection;
using System.Runtime.CompilerServices;

namespace Tripolygon.UModeler.Models
{
	public static class UMUtility
	{
		[CompilerGenerated]
		private sealed class _003CGetDependencies_003Ed__10 : IEnumerable<UMPropertyDescriptor>, IEnumerable, IEnumerator<UMPropertyDescriptor>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private UMPropertyDescriptor _003C_003E2__current;

			private int _003C_003El__initialThreadId;

			private UMPropertyDescriptor descriptor;

			public UMPropertyDescriptor _003C_003E3__descriptor;

			private IEnumerable<UMPropertyDescriptor> nodes;

			public IEnumerable<UMPropertyDescriptor> _003C_003E3__nodes;

			private string[] _003C_003E7__wrap1;

			private int _003C_003E7__wrap2;

			UMPropertyDescriptor IEnumerator<UMPropertyDescriptor>.Current
			{
				[DebuggerHidden]
				get
				{
					return null;
				}
			}

			object IEnumerator.Current
			{
				[DebuggerHidden]
				get
				{
					return null;
				}
			}

			[DebuggerHidden]
			public _003CGetDependencies_003Ed__10(int _003C_003E1__state)
			{
			}

			[DebuggerHidden]
			void IDisposable.Dispose()
			{
			}

			private bool MoveNext()
			{
				return false;
			}

			bool IEnumerator.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				return this.MoveNext();
			}

			[DebuggerHidden]
			void IEnumerator.Reset()
			{
			}

			[DebuggerHidden]
			IEnumerator<UMPropertyDescriptor> IEnumerable<UMPropertyDescriptor>.GetEnumerator()
			{
				return null;
			}

			[DebuggerHidden]
			IEnumerator IEnumerable.GetEnumerator()
			{
				return null;
			}
		}

		private const string defaultCategory = "Misc";

		public static string GetName(PropertyInfo propertyInfo)
		{
			return null;
		}

		public static string GetDisplayName(PropertyInfo propertyInfo)
		{
			return null;
		}

		public static string GetDisplayName(string name)
		{
			return null;
		}

		public static string GetContextName(Type declaringType)
		{
			return null;
		}

		public static string GetComment(PropertyInfo propertyInfo)
		{
			return null;
		}

		public static string GetShortcutID(PropertyInfo propertyInfo)
		{
			return null;
		}

		public static string GetCategory(PropertyInfo propertyInfo)
		{
			return null;
		}

		public static Type GetDescriptorType(PropertyInfo propertyInfo)
		{
			return null;
		}

		public static object GetActualValue(PropertyInfo propertyInfo, object value)
		{
			return null;
		}

		[IteratorStateMachine(typeof(_003CGetDependencies_003Ed__10))]
		public static IEnumerable<UMPropertyDescriptor> GetDependencies(IEnumerable<UMPropertyDescriptor> nodes, UMPropertyDescriptor descriptor)
		{
			return null;
		}

		public static IUMPropertyAttribute GetPropertyAttribute(PropertyInfo propertyInfo)
		{
			return null;
		}

		public static UMPropertyGroupAttribute GetClassAttribute(Type declaringType)
		{
			return null;
		}

		public static bool IsStaticClass(Type staticType)
		{
			return false;
		}

		public static bool HasPropertyChangedEvent(Type staticType)
		{
			return false;
		}

		public static bool VerifyPropertyClass(object obj)
		{
			return false;
		}

		public static void ValidatePropertyClass(object obj)
		{
		}

		public static void ValidateStaticType(Type staticType)
		{
		}

		public static void ValidateEventName(Type staticType, string eventName)
		{
		}

		public static bool VerifyPropertyClass(Type staticType)
		{
			return false;
		}

		public static void ValidatePropertyClass(Type staticType)
		{
		}

		public static void ValidatePropertyName(Type staticType, string propertyName)
		{
		}

		public static void ValidatePropertyValue(Type staticType, string propertyName, object value)
		{
		}

		public static void AttachPropertyChangedEvent(object obj, PropertyChangedEventHandler handler)
		{
		}

		public static void DetachPropertyChangedEvent(object obj, PropertyChangedEventHandler handler)
		{
		}

		public static void AttachPropertyChangedEvent(Type staticType, PropertyChangedEventHandler handler)
		{
		}

		public static void DetachPropertyChangedEvent(Type staticType, PropertyChangedEventHandler handler)
		{
		}

		public static BindingFlags GetBindingFlags(Type type)
		{
			return BindingFlags.Default;
		}

		public static IEnumerable<UMPropertyDescriptor> TopologicalSort(IEnumerable<UMPropertyDescriptor> nodes, Func<UMPropertyDescriptor, IEnumerable<UMPropertyDescriptor>> dependencies)
		{
			return null;
		}

		private static void Visit<UMXPropertyDescriptor>(UMXPropertyDescriptor item, Func<UMXPropertyDescriptor, IEnumerable<UMXPropertyDescriptor>> getDependencies, List<UMXPropertyDescriptor> sorted, Dictionary<UMXPropertyDescriptor, bool> visited)
		{
		}
	}
}
