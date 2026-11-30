using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;

namespace Tripolygon.UModeler.Loggings
{
	public struct UMLogInfo
	{
		public UMLogLevel LogLevel
		{
			[IsReadOnly]
			get;
			set; }

		public StackTrace StackTrace
		{
			[IsReadOnly]
			get;
			set; }

		public string FileName
		{
			[IsReadOnly]
			get;
			set; }

		public int LineNumber
		{
			[IsReadOnly]
			get;
			set; }

		public string[] Tags
		{
			[IsReadOnly]
			get;
			set; }

		public object Message
		{
			[IsReadOnly]
			get;
			set; }

		public Exception Exception
		{
			[IsReadOnly]
			get;
			set; }

		public DateTime DateTime
		{
			[IsReadOnly]
			get;
			set; }
	}
}
