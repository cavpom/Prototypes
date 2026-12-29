using Assets.Scripts.Utils;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;

public static class ArrayExtension
{
	/// <summary>
	/// Is collection null or empty
	/// </summary>
	public static bool IsEmpty(this IEnumerable array)
	{
		return array == null || !array.GetEnumerator().MoveNext();
	}

	/// <summary>
	/// Is collection exists and elements count > 0
	/// </summary>
	public static bool IsExists(this IEnumerable array)
	{
		return array != null && array.GetEnumerator().MoveNext();
	}

	/// <summary>
	/// Returns the first element of an array
	/// </summary>
	public static T First<T>(this IList<T> array, T defaultValue = default(T))
	{
		return array != null && array.Count > 0 ? array[0] : defaultValue;
	}


	/// <summary>
	/// Returns the last element of an array
	/// </summary>
	public static T Last<T>(this IList<T> array, T defaultValue = default(T))
	{
		return array != null && array.Count > 0 ? array[array.Count - 1] : defaultValue;
	}

	public static void Shuffle<T>(this T[] array, IRandom random)
	{
		for (int i = array.Length - 1; i > 0; i--)
		{
			int n = random.NextInt(i + 1);
			(array[i], array[n]) = (array[n], array[i]);
		}
	}

	public static void Shuffle<T>(this IList<T> array, IRandom random)
	{
		for (int i = array.Count - 1; i > 0; i--)
		{
			int n = random.NextInt(i + 1);
			(array[i], array[n]) = (array[n], array[i]);
		}
	}

	public static string Stringify(this IEnumerable array, string separator = ", ")
	{
		if(array == null) return string.Empty;

		var sb = new StringBuilder();
		foreach(var element in array)
		{
			if(sb.Length > 0) sb.Append(separator);

			if(element != null)
			{
				sb.Append(element.ToString());
			}
			else
			{
				sb.Append("null");
			}
		}
		return sb.ToString();
	}

	public static string Stringify<T>(this IEnumerable<T> array, Converter<T, object> converter = null, string separator = ", ")
	{
		if(array == null) return string.Empty;

		var sb = new StringBuilder();

		foreach(var element in array)
		{
			if(sb.Length > 0) sb.Append(separator);

			if(element != null)
			{
				sb.Append(converter != null ? converter(element).ToString() : element.ToString());
			}
			else
			{
				sb.Append("null");
			}
		}

		return sb.ToString();
	}

	public static string Join<T>(this IEnumerable<T> array, string separator = ",")
	{
		if (array == null) return string.Empty;

		StringBuilder sb = new StringBuilder();
		bool isFirst = true;
		foreach (T item in array)
		{
			if (!isFirst) sb.Append(separator);
			sb.Append(item.ToString());
			isFirst = false;
		}
		return sb.ToString();
	}
}
