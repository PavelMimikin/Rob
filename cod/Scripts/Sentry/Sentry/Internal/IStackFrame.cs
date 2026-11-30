using System;
using System.Diagnostics;
using System.Reflection;
using System.Runtime.CompilerServices;

namespace Sentry.Internal
{
	[NullableContext(2)]
	internal interface IStackFrame
	{
		StackFrame Frame { get; }

		IntPtr GetNativeImageBase();

		IntPtr GetNativeIP();

		bool HasNativeImage();

		int GetFileColumnNumber();

		int GetFileLineNumber();

		string GetFileName();

		int GetILOffset();

		MethodBase GetMethod();

		[NullableContext(1)]
		new string ToString();
	}
}
