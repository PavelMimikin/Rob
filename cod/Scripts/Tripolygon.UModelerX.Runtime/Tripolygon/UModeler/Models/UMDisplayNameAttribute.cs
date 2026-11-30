using System;
using System.ComponentModel;

namespace Tripolygon.UModeler.Models
{
	[AttributeUsage(AttributeTargets.Class | AttributeTargets.Enum | AttributeTargets.Method | AttributeTargets.Property | AttributeTargets.Field | AttributeTargets.Event)]
	public class UMDisplayNameAttribute : DisplayNameAttribute
	{
		private string multilineDisplayName;

		public string MultilineDisplayName
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		public UMDisplayNameAttribute()
		{
		}

		public UMDisplayNameAttribute(string displayName)
		{
		}
	}
}
