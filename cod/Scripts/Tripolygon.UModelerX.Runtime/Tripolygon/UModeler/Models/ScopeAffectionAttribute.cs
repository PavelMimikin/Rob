using System;
using System.Runtime.CompilerServices;

namespace Tripolygon.UModeler.Models
{
	[AttributeUsage(AttributeTargets.Method | AttributeTargets.Property, AllowMultiple = true)]
	public class ScopeAffectionAttribute : DependencyAttributeBase
	{
		[CompilerGenerated]
		private readonly string _003CScope_003Ek__BackingField;

		public string Scope
		{
			[CompilerGenerated]
			get
			{
				return _003CScope_003Ek__BackingField;
			}
		}

		public bool IsLazy { get; set; }

		public int AdditionalCount { get; set; }

		public ScopeAffectionAttribute(string scopes)
		{
		}
	}
}
