using System;

namespace Tripolygon.UModeler.Models
{
	[AttributeUsage(AttributeTargets.Method | AttributeTargets.Property)]
	public sealed class SupressWarningAttribute : Attribute
	{
	}
}
