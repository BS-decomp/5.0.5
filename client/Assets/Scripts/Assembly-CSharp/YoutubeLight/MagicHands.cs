using System;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;

namespace YoutubeLight
{
	internal static class MagicHands
	{
		private static string ApplyOperation(string cipher, string op)
		{
			switch (op[0])
			{
			case 'r':
				return new string(cipher.ToCharArray().Reverse().ToArray());
			case 'w':
			{
				int opIndex2 = GetOpIndex(op);
				return SwapFirstChar(cipher, opIndex2);
			}
			case 's':
			{
				int opIndex = GetOpIndex(op);
				return cipher.Substring(opIndex);
			}
			default:
				throw new NotImplementedException("Couldn't find cipher operation.");
			}
		}

		public static string DecipherWithOperations(string cipher, string operations)
		{
			return operations.Split(new string[1] { " " }, StringSplitOptions.RemoveEmptyEntries).Aggregate(cipher, ApplyOperation);
		}

		private static string GetFunctionFromLine(string currentLine)
		{
			Regex regex = new Regex("\\w+\\.(?<functionID>\\w+)\\(");
			Match match = regex.Match(currentLine);
			return match.Groups["functionID"].Value;
		}

		private static int GetOpIndex(string op)
		{
			string s = new Regex(".(\\d+)").Match(op).Result("$1");
			return int.Parse(s);
		}

		private static string SwapFirstChar(string cipher, int index)
		{
			StringBuilder stringBuilder = new StringBuilder(cipher);
			stringBuilder[0] = cipher[index];
			stringBuilder[index] = cipher[0];
			return stringBuilder.ToString();
		}
	}
}
