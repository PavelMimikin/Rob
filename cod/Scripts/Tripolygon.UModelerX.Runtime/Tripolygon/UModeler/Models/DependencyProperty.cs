using System;
using System.ComponentModel;
using System.Reflection;
using System.Runtime.CompilerServices;

namespace Tripolygon.UModeler.Models
{
	internal class DependencyProperty : IDisposable
	{
		private readonly DependencyTargetCollection dependencyTargets;

		private readonly PropertyInstance propertyInstance;

		private readonly Action<MemberInfo> action;

		private PropertyInfo propertyInfo;

		private PropertyInstance sourceInstance;

		private MemberInfo sourceMemberInfo;

		private bool isDisposed;

		private bool isInvoking;

		[CompilerGenerated]
		private readonly string _003CSourceName_003Ek__BackingField;

		[CompilerGenerated]
		private readonly string _003CPropertyName_003Ek__BackingField;

		public string SourceName
		{
			[CompilerGenerated]
			get
			{
				return _003CSourceName_003Ek__BackingField;
			}
		}

		public string PropertyName
		{
			[CompilerGenerated]
			get
			{
				return _003CPropertyName_003Ek__BackingField;
			}
		}

		public MemberInfo SourceMemberInfo
		{
			get
			{
				return null;
			}
		}

		public SourceInstance SourceInstance
		{
			get
			{
				return null;
			}
		}

		internal string Key
		{
			get
			{
				return null;
			}
		}

		public DependencyProperty(PropertyInstance propertyInstance, string sourceName, string propertyName, Action<MemberInfo> action)
		{
		}

		public DependencyProperty(PropertyInstance sourceInstance, string propertyName, Action<MemberInfo> action)
		{
		}

		public void Add(int order, MemberInfo memberInfo)
		{
		}

		public void Dispose()
		{
		}

		public void Refresh()
		{
		}

		private void Source_PropertyChanged(object sender, PropertyChangedEventArgs e)
		{
		}

		private void Instance_PropertyChanged(object sender, PropertyChangedEventArgs e)
		{
		}

		private void InvokeActionOnlyPropertyInfo()
		{
		}

		private void RefreshSource()
		{
		}
	}
}
