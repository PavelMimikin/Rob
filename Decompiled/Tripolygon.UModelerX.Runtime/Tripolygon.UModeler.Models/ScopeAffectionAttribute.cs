using System;

namespace Tripolygon.UModeler.Models;

[AttributeUsage(AttributeTargets.Method | AttributeTargets.Property, AllowMultiple = true)]
public class ScopeAffectionAttribute : DependencyAttributeBase
{
	public string Scope { get; }

	public bool IsLazy { get; set; }

	public int AdditionalCount { get; set; }

	public ScopeAffectionAttribute(string scopes)
	{
	}
}
