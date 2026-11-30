using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Reflection;
using System.Runtime.CompilerServices;

namespace Tripolygon.UModeler.Models
{
	internal class ScopeAffection : IDisposable
	{
		private readonly List<ScopeAffectionInfo> propertyScopeInfoList;

		private readonly PropertyInstance instance;

		private readonly Action<ScopeAffectionInfo> action;

		private bool isDisposed;

		[CompilerGenerated]
		private readonly string _003CPropertyName_003Ek__BackingField;

		public string PropertyName
		{
			[CompilerGenerated]
			get
			{
				return _003CPropertyName_003Ek__BackingField;
			}
		}

		public ScopeAffection(PropertyInstance instance, PropertyInfo propertyInfo, Action<ScopeAffectionInfo> action)
		{
		}

		public void Dispose()
		{
		}

		public void Add(ScopeAffectionInfo propertyScopeInfo)
		{
		}

		private void Target_PropertyChanged(object sender, PropertyChangedEventArgs e)
		{
		}
	}
}
