using System;
using System.ComponentModel;

namespace DevToDev.Core.External.Tools.Inject.Syntax
{
	[EditorBrowsable(EditorBrowsableState.Never)]
	internal interface IFluentSyntax
	{
		[EditorBrowsable(EditorBrowsableState.Never)]
		new Type GetType();

		[EditorBrowsable(EditorBrowsableState.Never)]
		new int GetHashCode();

		[EditorBrowsable(EditorBrowsableState.Never)]
		new string ToString();

		[EditorBrowsable(EditorBrowsableState.Never)]
		new bool Equals(object other);
	}
}
