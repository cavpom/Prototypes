using System;

namespace Assets.Scripts.Utils
{
	public static class Logger
	{
		public static void Log(params object[] values)
		{
			Write(false, values);
		}

		public static void Error(params object[] values)
		{
			Write(true, values);
		}

		private static void Write(bool isError, params object[] values)
		{
			string message = string.Join(" ", values);
#if UNITY_5_3_OR_NEWER
			if (isError)
			{
				UnityEngine.Debug.LogError(message);
			}
			else
			{
				UnityEngine.Debug.Log(message);
			}
#else
			if (isError)
			{
				Console.Error.WriteLine(message);
			}
			else
			{
				Console.WriteLine(message);
			}
#endif
		}
	}
}
