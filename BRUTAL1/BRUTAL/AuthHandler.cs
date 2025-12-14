using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Net.Http;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace BRUTAL
{
	// Token: 0x02000036 RID: 54
	public static class AuthHandler
	{
		// Token: 0x17000014 RID: 20
		// (get) Token: 0x060000D8 RID: 216 RVA: 0x00006351 File Offset: 0x00004551
		// (set) Token: 0x060000D9 RID: 217 RVA: 0x00006358 File Offset: 0x00004558
		public static DateTime? ExpirationDate { get; set; }

		// Token: 0x060000DA RID: 218 RVA: 0x00006360 File Offset: 0x00004560
		public static async Task<AuthResponse> ValidateKeyAsync(string userKey)
		{
			AuthResponse result;
			try
			{
				if (File.Exists(AuthHandler.logFilePath))
				{
					File.Delete(AuthHandler.logFilePath);
				}
				AuthHandler.WriteLog("--- Bắt đầu xác thực ---");
				string hardwareId = AuthHandler.GetHardwareId();
				string machineName = Environment.MachineName;
				AuthHandler.WriteLog("HWID: " + hardwareId + ", DeviceName: " + machineName);
				Dictionary<string, string> nameValueCollection = new Dictionary<string, string>
				{
					{ "key", userKey },
					{ "device_id", hardwareId },
					{ "device_name", machineName },
					{ "app_id", "brutal" }
				};
				HttpResponseMessage httpResponseMessage = await AuthHandler.httpClient.PostAsync("http://auth.x10.mx/api/apiv2.php", new FormUrlEncodedContent(nameValueCollection));
				HttpResponseMessage httpResponseMessage2 = httpResponseMessage;
				string text = await httpResponseMessage2.Content.ReadAsStringAsync();
				AuthHandler.WriteLog("Phản hồi: " + text);
				Dictionary<string, string> dictionary = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
				string[] array = text.Split(new char[] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries);
				string[] array2 = array;
				for (int i = 0; i < array2.Length; i++)
				{
					string[] array3 = array2[i].Split(new char[] { '=' }, 2);
					if (array3.Length == 2)
					{
						dictionary[array3[0].Trim()] = array3[1].Trim();
					}
				}
				string a;
				string text2;
				string text3;
				string text4;
				string text5;
				string text6;
				string text7;
				string text8;
				string text9;
				string text10;
				string text11;
				AuthResponse authResponse = new AuthResponse
				{
					success = (dictionary.TryGetValue("success", out a) && a == "true"),
					message = (dictionary.TryGetValue("message", out text2) ? text2 : ""),
					plan = (dictionary.TryGetValue("plan", out text3) ? text3 : ""),
					expires_at = (dictionary.TryGetValue("expires_at", out text4) ? text4 : ""),
					lifetime = (dictionary.TryGetValue("lifetime", out text5) && text5.Equals("true", StringComparison.OrdinalIgnoreCase)),
					note = (dictionary.TryGetValue("note", out text6) ? text6 : ""),
					license_key = (dictionary.TryGetValue("license_key", out text7) ? text7 : ""),
					device_id = (dictionary.TryGetValue("device_id", out text8) ? text8 : ""),
					device_name = (dictionary.TryGetValue("device_name", out text9) ? text9 : ""),
					activated_at = (dictionary.TryGetValue("activated_at", out text10) ? text10 : ""),
					app_id = (dictionary.TryGetValue("app_id", out text11) ? text11 : "")
				};
				if (!string.IsNullOrEmpty(authResponse.app_id) && !authResponse.app_id.Equals("brutal", StringComparison.OrdinalIgnoreCase))
				{
					authResponse.success = false;
					authResponse.message = "Key này chỉ dành cho ứng dụng: " + authResponse.app_id;
					AuthHandler.WriteLog("Ứng dụng không khớp, từ chối xác thực!");
				}
				DateTime value;
				if (DateTime.TryParse(authResponse.expires_at, out value))
				{
					AuthHandler.ExpirationDate = new DateTime?(value);
				}
				result = authResponse;
			}
			catch (Exception ex)
			{
				AuthHandler.WriteLog("Lỗi: " + ex.Message);
				result = new AuthResponse
				{
					success = false,
					message = "Lỗi hệ thống: " + ex.Message
				};
			}
			return result;
		}

		// Token: 0x060000DB RID: 219 RVA: 0x000063A4 File Offset: 0x000045A4
		private static void WriteLog(string message)
		{
			try
			{
				File.AppendAllText(AuthHandler.logFilePath, string.Format("[{0:HH:mm:ss}] {1}\n", DateTime.Now, message));
			}
			catch
			{
			}
		}

		// Token: 0x060000DC RID: 220 RVA: 0x000063E8 File Offset: 0x000045E8
		private static string GetHardwareId()
		{
			try
			{
				Process process = new Process
				{
					StartInfo = new ProcessStartInfo
					{
						FileName = "wmic",
						Arguments = "cpu get ProcessorId",
						RedirectStandardOutput = true,
						UseShellExecute = false,
						CreateNoWindow = true
					}
				};
				process.Start();
				string text = process.StandardOutput.ReadToEnd();
				process.WaitForExit();
				string[] array = text.Split(new char[] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries);
				if (array.Length > 1)
				{
					string s = array[1].Trim();
					using (SHA256 sha = SHA256.Create())
					{
						byte[] value = sha.ComputeHash(Encoding.UTF8.GetBytes(s));
						return BitConverter.ToString(value).Replace("-", "").ToLower();
					}
				}
			}
			catch
			{
			}
			return "UNKNOWN_HWID";
		}

		// Token: 0x04000130 RID: 304
		private static readonly HttpClient httpClient = new HttpClient
		{
			Timeout = TimeSpan.FromSeconds(10.0)
		};

		// Token: 0x04000131 RID: 305
		private static readonly string logFilePath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Desktop), "saitama_auth.txt");

		// Token: 0x04000132 RID: 306
		private const string CurrentApp = "brutal";

		// Token: 0x04000133 RID: 307
		private const string apiUrl = "http://auth.x10.mx/api/apiv2.php";
	}
}
