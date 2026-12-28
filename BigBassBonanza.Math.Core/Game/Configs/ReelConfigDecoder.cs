using Assets.Scripts.Configs.Abstract;
using System;
using System.Collections.Generic;

namespace Assets.Scripts.Configs
{
	public class DecodedReelConfig
	{
		public Dictionary<string, int> Symbols = new Dictionary<string, int>();
		public Dictionary<string, int[]> Groups = new Dictionary<string, int[]>();
	}

	public static class ReelConfigDecoder
	{
		private static readonly int[] DefaultGroupWeights = new int[] { 0, 0, 0, 0 };

		public static DecodedReelConfig[] Decode(BaseAbstractConfig config)
		{
			return Decode(config.ReelsConfig, config.DefaultReelGroups);
		}

		public static DecodedReelConfig[] Decode(string[] reelsConfig, string defaultReelGroups)
		{
			if (reelsConfig == null || reelsConfig.Length == 0)
			{
				throw new Exception("ReelsConfig must not be empty.");
			}

			Dictionary<string, int[]> defaultGroups = ParseGroups(defaultReelGroups);
			DecodedReelConfig[] result = new DecodedReelConfig[reelsConfig.Length];

			for (int i = 0; i < reelsConfig.Length; i++)
			{
				result[i] = DecodeReel(reelsConfig[i], defaultGroups, i);
			}

			return result;
		}

		private static DecodedReelConfig DecodeReel(string rawConfig, Dictionary<string, int[]> defaultGroups, int reelIndex)
		{
			if (string.IsNullOrWhiteSpace(rawConfig))
			{
				throw new Exception($"Reel config {reelIndex} is empty.");
			}

			string[] parts = rawConfig.Split('|');
			if (parts.Length > 2)
			{
				throw new Exception($"Reel config {reelIndex} has too many '|' separators.");
			}

			DecodedReelConfig result = new DecodedReelConfig
			{
				Symbols = ParseSymbols(parts[0])
			};

			result.Groups = CopyGroups(defaultGroups);
			foreach (var symbol in result.Symbols.Keys)
			{
				if (!result.Groups.ContainsKey(symbol))
				{
					result.Groups[symbol] = (int[])DefaultGroupWeights.Clone();
				}
			}

			if (parts.Length > 1)
			{
				foreach (var item in ParseGroups(parts[1]))
				{
					result.Groups[item.Key] = item.Value;
				}
			}

			return result;
		}

		private static Dictionary<string, int> ParseSymbols(string rawSymbols)
		{
			Dictionary<string, int> result = new Dictionary<string, int>();
			foreach (string rawEntry in rawSymbols.Split(','))
			{
				string entry = rawEntry.Trim();
				if (entry.Length == 0) continue;

				string[] parts = entry.Split(':');
				if (parts.Length != 2)
				{
					throw new Exception($"Invalid reel symbol entry '{entry}'. Expected Symbol:Weight.");
				}

				result[parts[0].Trim()] = int.Parse(parts[1].Trim());
			}

			return result;
		}

		private static Dictionary<string, int[]> ParseGroups(string rawGroups)
		{
			Dictionary<string, int[]> result = new Dictionary<string, int[]>();
			if (string.IsNullOrWhiteSpace(rawGroups)) return result;

			foreach (string rawEntry in rawGroups.Split(';'))
			{
				string entry = rawEntry.Trim();
				if (entry.Length == 0) continue;

				string[] parts = entry.Split(':');
				if (parts.Length != 2)
				{
					throw new Exception($"Invalid reel group entry '{entry}'. Expected Symbol:w1,w2,w3.");
				}

				result[parts[0].Trim()] = ParseIntArray(parts[1]);
			}

			return result;
		}

		private static int[] ParseIntArray(string rawValues)
		{
			string[] values = rawValues.Split(',');
			int[] result = new int[values.Length];
			for (int i = 0; i < values.Length; i++)
			{
				result[i] = int.Parse(values[i].Trim());
			}

			return result;
		}

		private static Dictionary<string, int[]> CopyGroups(Dictionary<string, int[]> source)
		{
			Dictionary<string, int[]> result = new Dictionary<string, int[]>();
			if (source == null) return result;

			foreach (var item in source)
			{
				result[item.Key] = (int[])item.Value.Clone();
			}

			return result;
		}
	}
}
