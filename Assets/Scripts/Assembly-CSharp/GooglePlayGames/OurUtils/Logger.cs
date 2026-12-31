using System;
using UnityEngine;

namespace GooglePlayGames.OurUtils
{
	public class Logger
	{
		private static bool debugLogEnabled = false;

		private static bool warningLogEnabled = true;

		public static bool DebugLogEnabled
		{
			get
			{
				return debugLogEnabled;
			}
			set
			{
				debugLogEnabled = value;
			}
		}

		public static bool WarningLogEnabled
		{
			get
			{
				return warningLogEnabled;
			}
			set
			{
				warningLogEnabled = value;
			}
		}

		public static void d(string msg)
		{
			if (debugLogEnabled)
			{
				Action action = () =>
				{
					Debug.Log(ToLogMessage(string.Empty, "DEBUG", msg));
				};
				PlayGamesHelperObject.RunOnGameThread(action);
			}
		}

		public static void w(string msg)
		{
			if (warningLogEnabled)
			{
				Action action = () =>
				{
					Debug.LogWarning(ToLogMessage("!!!", "WARNING", msg));
				};
				PlayGamesHelperObject.RunOnGameThread(action);
			}
		}

		public static void e(string msg)
		{
			if (warningLogEnabled)
			{
				Action action = () =>
				{
					Debug.LogWarning(ToLogMessage("***", "ERROR", msg));
				};
				PlayGamesHelperObject.RunOnGameThread(action);
			}
		}

		public static string describe(byte[] b)
		{
			if (b != null)
			{
				return "byte[" + b.Length + "]";
			}
			return "(null)";
		}

		private static string ToLogMessage(string prefix, string logType, string msg)
		{
			string text;
			string text2;
			try
			{
				text = DateTime.Now.ToString("MM/dd/yy H:mm:ss zzz");
			}
			catch (Exception)
			{
				Action action = () =>
				{
					Debug.LogWarning("*** [Play Games Plugin 0.10.12] ERROR: Failed to format DateTime.Now");
				};
				PlayGamesHelperObject.RunOnGameThread(action);
				text2 = string.Empty;
				goto IL_004f;
			}
			text2 = text;
			goto IL_004f;
			IL_004f:
			return $"{prefix} [Play Games Plugin 0.10.12] {text2} {logType}: {msg}";
		}
	}
}
