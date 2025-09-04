using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

namespace NoName;

public static class Netsc
{
	public struct Cookie
	{
		[CompilerGenerated]
		private string lj5it94PBl;

		[CompilerGenerated]
		private string Ub3inq47h3;

		[CompilerGenerated]
		private string Q2XizLc2Sp;

		[CompilerGenerated]
		private string nl08JL1iZp;

		[CompilerGenerated]
		private long Qxy8NvKAwx;

		[CompilerGenerated]
		private bool cjH8Z9VRiC;

		[CompilerGenerated]
		private bool fbj8uOeKC1;

		private static object MvD98efmrnebVxWwpCb;

		public string Host
		{
			[CompilerGenerated]
			readonly get
			{
				return lj5it94PBl;
			}
			[CompilerGenerated]
			set
			{
				lj5it94PBl = value;
			}
		}

		public string Path
		{
			[CompilerGenerated]
			readonly get
			{
				return Ub3inq47h3;
			}
			[CompilerGenerated]
			set
			{
				Ub3inq47h3 = value;
			}
		}

		public string Name
		{
			[CompilerGenerated]
			readonly get
			{
				return Q2XizLc2Sp;
			}
			[CompilerGenerated]
			set
			{
				Q2XizLc2Sp = value;
			}
		}

		public string DecryptedValue
		{
			[CompilerGenerated]
			readonly get
			{
				return nl08JL1iZp;
			}
			[CompilerGenerated]
			set
			{
				nl08JL1iZp = value;
			}
		}

		public long ExpiresUtc
		{
			[CompilerGenerated]
			readonly get
			{
				return Qxy8NvKAwx;
			}
			[CompilerGenerated]
			set
			{
				Qxy8NvKAwx = value;
			}
		}

		public bool IsSecure
		{
			[CompilerGenerated]
			readonly get
			{
				return cjH8Z9VRiC;
			}
			[CompilerGenerated]
			set
			{
				cjH8Z9VRiC = value;
			}
		}

		public bool IsHttpOnly
		{
			[CompilerGenerated]
			readonly get
			{
				return fbj8uOeKC1;
			}
			[CompilerGenerated]
			set
			{
				fbj8uOeKC1 = value;
			}
		}

		internal static bool Uw7kHnfgOn433t740Ns()
		{
			return MvD98efmrnebVxWwpCb == null;
		}

		internal static object RhBSeLfTeg0ZUIMInxB()
		{
			return MvD98efmrnebVxWwpCb;
		}
	}

	public static List<Cookie> ParseCookiesFromOutput(string output)
	{
		List<Cookie> list = new List<Cookie>();
		string[] array = output.Split(new string[1] { "-------------------" }, StringSplitOptions.RemoveEmptyEntries);
		foreach (string text in array)
		{
			try
			{
				string[] array2 = text.Split(new char[1] { '\n' }, StringSplitOptions.RemoveEmptyEntries);
				if (array2.Length < 7)
				{
					continue;
				}
				string text2 = null;
				string text3 = null;
				string text4 = null;
				string text5 = null;
				long result = 0L;
				bool isSecure = false;
				bool isHttpOnly = false;
				string[] array3 = array2;
				for (int j = 0; j < array3.Length; j++)
				{
					string text6 = array3[j].Trim();
					if (text6.StartsWith("Host: "))
					{
						text2 = text6.Substring(6);
					}
					else if (text6.StartsWith("Path: "))
					{
						text3 = text6.Substring(6);
					}
					else if (text6.StartsWith("Name: "))
					{
						text4 = text6.Substring(6);
					}
					else if (text6.StartsWith("Decrypted Value: "))
					{
						text5 = text6.Substring(16);
					}
					else if (text6.StartsWith("Plaintext Value: "))
					{
						text5 = text6.Substring(16);
					}
					else if (text6.StartsWith("Expires UTC: "))
					{
						long.TryParse(text6.Substring(13), out result);
					}
					else if (text6.StartsWith("Is Secure: "))
					{
						isSecure = text6.Substring(11) == "True";
					}
					else if (text6.StartsWith("Is HttpOnly: "))
					{
						isHttpOnly = text6.Substring(13) == "True";
					}
				}
				if (text2 != null && text4 != null && text5 != null)
				{
					Cookie item = new Cookie
					{
						Host = text2,
						Path = (text3 ?? "/"),
						Name = text4,
						DecryptedValue = text5,
						ExpiresUtc = result,
						IsSecure = isSecure,
						IsHttpOnly = isHttpOnly
					};
					list.Add(item);
				}
			}
			catch (Exception)
			{
			}
		}
		return list;
	}

	public static string ConvertCookiesToNetscape(List<Cookie> cookies)
	{
		StringBuilder stringBuilder = new StringBuilder();
		foreach (Cookie cookie in cookies)
		{
			string text = (cookie.Host.StartsWith(".") ? "TRUE" : "FALSE");
			long num = (long)(new DateTime(1601, 1, 1, 0, 0, 0, DateTimeKind.Utc).AddTicks(cookie.ExpiresUtc * 10) - new DateTime(1970, 1, 1, 0, 0, 0, DateTimeKind.Utc)).TotalSeconds;
			string text2 = cookie.DecryptedValue.Replace("\t", "\\t").Replace("\n", "\\n").Replace("\r", "\\r");
			stringBuilder.AppendLine(string.Format("{0}\t{1}\t{2}\t{3}\t{4}\t{5}\t{6}", cookie.Host, text, cookie.Path, cookie.IsSecure ? "TRUE" : "FALSE", num, cookie.Name, text2));
		}
		return stringBuilder.ToString();
	}
}
