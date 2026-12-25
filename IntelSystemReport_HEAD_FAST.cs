using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Management;
using System.Net;
using System.Net.Security;
using System.Net.Sockets;
using System.Numerics;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Runtime.Serialization;
using System.Runtime.Serialization.Json;
using System.Runtime.Versioning;
using System.Security;
using System.Security.Cryptography;
using System.Security.Cryptography.X509Certificates;
using System.Security.Permissions;
using System.Security.Principal;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;
using AIMBOT;
using Cryptographic;
using KeyAuth;

[assembly: CompilationRelaxations(8)]
[assembly: RuntimeCompatibility(WrapNonExceptionThrows = true)]
[assembly: Debuggable(DebuggableAttribute.DebuggingModes.IgnoreSymbolStoreSequencePoints)]
[assembly: AssemblyTitle("Intel System Report")]
[assembly: AssemblyDescription("")]
[assembly: AssemblyConfiguration("")]
[assembly: AssemblyCompany("")]
[assembly: AssemblyProduct("Intel System Report")]
[assembly: AssemblyCopyright("Copyright ©  2025")]
[assembly: AssemblyTrademark("")]
[assembly: ComVisible(false)]
[assembly: Guid("d1e2fa57-f2ff-41f0-965c-fa47eecae677")]
[assembly: AssemblyFileVersion("1.0.0.0")]
[assembly: TargetFramework(".NETFramework,Version=v4.8", FrameworkDisplayName = ".NET Framework 4.8")]
[assembly: SecurityPermission(SecurityAction.RequestMinimum, SkipVerification = true)]
[assembly: AssemblyVersion("1.0.0.0")]
[module: UnverifiableCode]
namespace KeyAuth
{
	public class api
	{
		[DataContract]
		private class response_structure
		{
			[DataMember]
			public bool success { get; set; }

			[DataMember]
			public bool newSession { get; set; }

			[DataMember]
			public string sessionid { get; set; }

			[DataMember]
			public string contents { get; set; }

			[DataMember]
			public string response { get; set; }

			[DataMember]
			public string message { get; set; }

			[DataMember]
			public string ownerid { get; set; }

			[DataMember]
			public string download { get; set; }

			[DataMember(IsRequired = false, EmitDefaultValue = false)]
			public user_data_structure info { get; set; }

			[DataMember(IsRequired = false, EmitDefaultValue = false)]
			public app_data_structure appinfo { get; set; }

			[DataMember]
			public List<msg> messages { get; set; }

			[DataMember]
			public List<users> users { get; set; }

			[DataMember(Name = "2fa", IsRequired = false, EmitDefaultValue = false)]
			public TwoFactorData twoFactor { get; set; }
		}

		public class msg
		{
			public string message { get; set; }

			public string author { get; set; }

			public string timestamp { get; set; }
		}

		public class users
		{
			public string credential { get; set; }
		}

		[DataContract]
		private class user_data_structure
		{
			[DataMember]
			public string username { get; set; }

			[DataMember]
			public string ip { get; set; }

			[DataMember]
			public string hwid { get; set; }

			[DataMember]
			public string createdate { get; set; }

			[DataMember]
			public string lastlogin { get; set; }

			[DataMember]
			public List<Data> subscriptions { get; set; }
		}

		[DataContract]
		private class app_data_structure
		{
			[DataMember]
			public string numUsers { get; set; }

			[DataMember]
			public string numOnlineUsers { get; set; }

			[DataMember]
			public string numKeys { get; set; }

			[DataMember]
			public string version { get; set; }

			[DataMember]
			public string customerPanelLink { get; set; }

			[DataMember]
			public string downloadLink { get; set; }
		}

		public class app_data_class
		{
			public string numUsers { get; set; }

			public string numOnlineUsers { get; set; }

			public string numKeys { get; set; }

			public string version { get; set; }

			public string customerPanelLink { get; set; }

			public string downloadLink { get; set; }
		}

		public class user_data_class
		{
			public string username { get; set; }

			public string ip { get; set; }

			public string hwid { get; set; }

			public string createdate { get; set; }

			public string lastlogin { get; set; }

			public List<Data> subscriptions { get; set; }
		}

		public class Data
		{
			public string subscription { get; set; }

			public string expiry { get; set; }

			public string timeleft { get; set; }

			public string key { get; set; }
		}

		[DataContract]
		private class TwoFactorData
		{
			[DataMember(Name = "secret_code")]
			public string SecretCode { get; set; }

			[DataMember(Name = "QRCode")]
			public string QRCode { get; set; }
		}

		public class response_class
		{
			public bool success { get; set; }

			public string message { get; set; }
		}

		public string name;

		public string ownerid;

		public string version;

		public string path;

		public string seed;

		private static string sessionid;

		private static string enckey;

		private bool initialized;

		public app_data_class app_data = new app_data_class();

		public user_data_class user_data = new user_data_class();

		public response_class response = new response_class();

		private json_wrapper response_decoder = new json_wrapper(new response_structure());

		[DllImport("kernel32.dll", SetLastError = true)]
		private static extern bool TerminateProcess(IntPtr hProcess, uint uExitCode);

		[DllImport("kernel32.dll", SetLastError = true)]
		private static extern IntPtr GetCurrentProcess();

		[DllImport("kernel32.dll", CharSet = CharSet.Auto, SetLastError = true)]
		private static extern ushort GlobalAddAtom(string lpString);

		[DllImport("kernel32.dll", CharSet = CharSet.Auto, SetLastError = true)]
		private static extern ushort GlobalFindAtom(string lpString);

		public api(string name, string ownerid, string version, string path = null)
		{
			if (ownerid.Length != 10)
			{
				Process.Start("https://youtube.com/watch?v=RfDTdiBq4_o");
				Process.Start("https://keyauth.cc/app/");
				Thread.Sleep(2000);
				error("Application not setup correctly. Please watch the YouTube video for setup.");
				TerminateProcess(GetCurrentProcess(), 1u);
			}
			this.name = name;
			this.ownerid = ownerid;
			this.version = version;
			this.path = path;
		}

		public void init()
		{
			Random random = new Random();
			int num = random.Next(5, 51);
			StringBuilder stringBuilder = new StringBuilder(num);
			for (int i = 0; i < num; i++)
			{
				char value = (char)random.Next(32, 127);
				stringBuilder.Append(value);
			}
			seed = stringBuilder.ToString();
			checkAtom();
			NameValueCollection nameValueCollection = new NameValueCollection
			{
				["type"] = "init",
				["ver"] = version,
				["hash"] = checksum(Process.GetCurrentProcess().MainModule.FileName),
				["name"] = name,
				["ownerid"] = ownerid
			};
			if (!string.IsNullOrEmpty(path))
			{
				nameValueCollection.Add("token", File.ReadAllText(path));
				nameValueCollection.Add("thash", TokenHash(path));
			}
			string text = req(nameValueCollection);
			if (text == "KeyAuth_Invalid")
			{
				error("Application not found");
				TerminateProcess(GetCurrentProcess(), 1u);
			}
			response_structure response_structure = response_decoder.string_to_generic<response_structure>(text);
			if (response_structure.ownerid == ownerid)
			{
				load_response_struct(response_structure);
				if (response_structure.success)
				{
					sessionid = response_structure.sessionid;
					initialized = true;
				}
				else if (response_structure.message == "invalidver")
				{
					app_data.downloadLink = response_structure.download;
				}
			}
			else
			{
				TerminateProcess(GetCurrentProcess(), 1u);
			}
		}

		private void checkAtom()
		{
			Thread thread = new Thread((ThreadStart)delegate
			{
				while (true)
				{
					Thread.Sleep(60000);
					if (GlobalFindAtom(seed) == 0)
					{
						TerminateProcess(GetCurrentProcess(), 1u);
					}
				}
			});
			thread.IsBackground = true;
			thread.Start();
		}

		public static string TokenHash(string tokenPath)
		{
			using SHA256 sHA = SHA256.Create();
			using FileStream inputStream = File.OpenRead(tokenPath);
			return BitConverter.ToString(sHA.ComputeHash(inputStream)).Replace("-", string.Empty);
		}

		public void CheckInit()
		{
			if (!initialized)
			{
				error("You must run the function KeyAuthApp.init(); first");
				TerminateProcess(GetCurrentProcess(), 1u);
			}
		}

		public string expirydaysleft(string Type, int subscription)
		{
			CheckInit();
			DateTime dateTime = new DateTime(1970, 1, 1, 0, 0, 0, 0, DateTimeKind.Local).AddSeconds(long.Parse(user_data.subscriptions[subscription].expiry)).ToLocalTime();
			TimeSpan timeSpan = dateTime - DateTime.Now;
			return Type.ToLower() switch
			{
				"months" => Convert.ToString(timeSpan.Days / 30), 
				"days" => Convert.ToString(timeSpan.Days), 
				"hours" => Convert.ToString(timeSpan.Hours), 
				_ => null, 
			};
		}

		public void register(string username, string pass, string key, string email = "")
		{
			CheckInit();
			string value = WindowsIdentity.GetCurrent().User.Value;
			string json = req(new NameValueCollection
			{
				["type"] = "register",
				["username"] = username,
				["pass"] = pass,
				["key"] = key,
				["email"] = email,
				["hwid"] = value,
				["sessionid"] = sessionid,
				["name"] = name,
				["ownerid"] = ownerid
			});
			response_structure response_structure = response_decoder.string_to_generic<response_structure>(json);
			if (response_structure.ownerid == ownerid)
			{
				GlobalAddAtom(seed);
				GlobalAddAtom(ownerid);
				load_response_struct(response_structure);
				if (response_structure.success)
				{
					load_user_data(response_structure.info);
				}
			}
			else
			{
				TerminateProcess(GetCurrentProcess(), 1u);
			}
		}

		public void forgot(string username, string email)
		{
			CheckInit();
			string json = req(new NameValueCollection
			{
				["type"] = "forgot",
				["username"] = username,
				["email"] = email,
				["sessionid"] = sessionid,
				["name"] = name,
				["ownerid"] = ownerid
			});
			response_structure data = response_decoder.string_to_generic<response_structure>(json);
			load_response_struct(data);
		}

		public void login(string username, string pass, string code = null)
		{
			CheckInit();
			string value = WindowsIdentity.GetCurrent().User.Value;
			string json = req(new NameValueCollection
			{
				["type"] = "login",
				["username"] = username,
				["pass"] = pass,
				["hwid"] = value,
				["sessionid"] = sessionid,
				["name"] = name,
				["ownerid"] = ownerid,
				["code"] = code ?? string.Empty
			});
			response_structure response_structure = response_decoder.string_to_generic<response_structure>(json);
			if (response_structure.ownerid == ownerid)
			{
				GlobalAddAtom(seed);
				GlobalAddAtom(ownerid);
				load_response_struct(response_structure);
				if (response_structure.success)
				{
					load_user_data(response_structure.info);
				}
			}
			else
			{
				TerminateProcess(GetCurrentProcess(), 1u);
			}
		}

		public void logout()
		{
			CheckInit();
			string json = req(new NameValueCollection
			{
				["type"] = "logout",
				["sessionid"] = sessionid,
				["name"] = name,
				["ownerid"] = ownerid
			});
			response_structure response_structure = response_decoder.string_to_generic<response_structure>(json);
			if (response_structure.ownerid == ownerid)
			{
				load_response_struct(response_structure);
			}
			else
			{
				TerminateProcess(GetCurrentProcess(), 1u);
			}
		}

		public void web_login()
		{
			CheckInit();
			string value = WindowsIdentity.GetCurrent().User.Value;
			HttpListener httpListener;
			HttpListenerRequest request;
			HttpListenerResponse httpListenerResponse;
			while (true)
			{
				httpListener = new HttpListener();
				string text = "handshake";
				text = "http://localhost:1337/" + text + "/";
				httpListener.Prefixes.Add(text);
				httpListener.Start();
				HttpListenerContext context = httpListener.GetContext();
				request = context.Request;
				httpListenerResponse = context.Response;
				httpListenerResponse.AddHeader("Access-Control-Allow-Methods", "GET, POST");
				httpListenerResponse.AddHeader("Access-Control-Allow-Origin", "*");
				httpListenerResponse.AddHeader("Via", "hugzho's big brain");
				httpListenerResponse.AddHeader("Location", "your kernel ;)");
				httpListenerResponse.AddHeader("Retry-After", "never lmao");
				httpListenerResponse.Headers.Add("Server", "\r\n\r\n");
				if (!(request.HttpMethod == "OPTIONS"))
				{
					break;
				}
				httpListenerResponse.StatusCode = 200;
				Thread.Sleep(1);
				httpListener.Stop();
			}
			httpListener.AuthenticationSchemes = AuthenticationSchemes.Negotiate;
			httpListener.UnsafeConnectionNtlmAuthentication = true;
			httpListener.IgnoreWriteExceptions = true;
			string text2 = request.RawUrl.Replace("/handshake?user=", "").Replace("&token=", " ");
			string value2 = text2.Split()[0];
			string value3 = text2.Split(' ')[1];
			string json = req(new NameValueCollection
			{
				["type"] = "login",
				["username"] = value2,
				["token"] = value3,
				["hwid"] = value,
				["sessionid"] = sessionid,
				["name"] = name,
				["ownerid"] = ownerid
			});
			response_structure response_structure = response_decoder.string_to_generic<response_structure>(json);
			bool flag = true;
			if (response_structure.ownerid == ownerid)
			{
				GlobalAddAtom(seed);
				GlobalAddAtom(ownerid);
				load_response_struct(response_structure);
				if (response_structure.success)
				{
					load_user_data(response_structure.info);
					httpListenerResponse.StatusCode = 420;
					httpListenerResponse.StatusDescription = "SHEESH";
				}
				else
				{
					Console.WriteLine(response_structure.message);
					httpListenerResponse.StatusCode = 200;
					httpListenerResponse.StatusDescription = response_structure.message;
					flag = false;
				}
			}
			else
			{
				TerminateProcess(GetCurrentProcess(), 1u);
			}
			byte[] bytes = Encoding.UTF8.GetBytes("Complete");
			httpListenerResponse.ContentLength64 = bytes.Length;
			httpListenerResponse.OutputStream.Write(bytes, 0, bytes.Length);
			Thread.Sleep(1);
			httpListener.Stop();
			if (!flag)
			{
				TerminateProcess(GetCurrentProcess(), 1u);
			}
		}

		public void button(string button)
		{
			CheckInit();
			HttpListener httpListener = new HttpListener();
			string text = button;
			text = "http://localhost:1337/" + text + "/";
			httpListener.Prefixes.Add(text);
			httpListener.Start();
			HttpListenerContext context = httpListener.GetContext();
			_ = context.Request;
			HttpListenerResponse httpListenerResponse = context.Response;
			httpListenerResponse.AddHeader("Access-Control-Allow-Methods", "GET, POST");
			httpListenerResponse.AddHeader("Access-Control-Allow-Origin", "*");
			httpListenerResponse.AddHeader("Via", "hugzho's big brain");
			httpListenerResponse.AddHeader("Location", "your kernel ;)");
			httpListenerResponse.AddHeader("Retry-After", "never lmao");
			httpListenerResponse.Headers.Add("Server", "\r\n\r\n");
			httpListenerResponse.StatusCode = 420;
			httpListenerResponse.StatusDescription = "SHEESH";
			httpListener.AuthenticationSchemes = AuthenticationSchemes.Negotiate;
			httpListener.UnsafeConnectionNtlmAuthentication = true;
			httpListener.IgnoreWriteExceptions = true;
			httpListener.Stop();
		}

		public void upgrade(string username, string key)
		{
			CheckInit();
			string json = req(new NameValueCollection
			{
				["type"] = "upgrade",
				["username"] = username,
				["key"] = key,
				["sessionid"] = sessionid,
				["name"] = name,
				["ownerid"] = ownerid
			});
			response_structure response_structure = response_decoder.string_to_generic<response_structure>(json);
			if (response_structure.ownerid == ownerid)
			{
				response_structure.success = false;
				load_response_struct(response_structure);
			}
			else
			{
				TerminateProcess(GetCurrentProcess(), 1u);
			}
		}

		public void license(string key, string code = null)
		{
			CheckInit();
			string value = WindowsIdentity.GetCurrent().User.Value;
			string json = req(new NameValueCollection
			{
				["type"] = "license",
				["key"] = key,
				["hwid"] = value,
				["sessionid"] = sessionid,
				["name"] = name,
				["ownerid"] = ownerid,
				["code"] = code ?? string.Empty
			});
			response_structure response_structure = response_decoder.string_to_generic<response_structure>(json);
			if (response_structure.ownerid == ownerid)
			{
				GlobalAddAtom(seed);
				GlobalAddAtom(ownerid);
				load_response_struct(response_structure);
				if (response_structure.success)
				{
					load_user_data(response_structure.info);
				}
			}
			else
			{
				TerminateProcess(GetCurrentProcess(), 1u);
			}
		}

		public void check()
		{
			CheckInit();
			string json = req(new NameValueCollection
			{
				["type"] = "check",
				["sessionid"] = sessionid,
				["name"] = name,
				["ownerid"] = ownerid
			});
			response_structure response_structure = response_decoder.string_to_generic<response_structure>(json);
			if (response_structure.ownerid == ownerid)
			{
				load_response_struct(response_structure);
			}
			else
			{
				TerminateProcess(GetCurrentProcess(), 1u);
			}
		}

		public void disable2fa(string code)
		{
			CheckInit();
			string json = req(new NameValueCollection
			{
				["type"] = "2fadisable",
				["sessionid"] = sessionid,
				["name"] = name,
				["ownerid"] = ownerid,
				["code"] = code
			});
			response_structure response_structure = response_decoder.string_to_generic<response_structure>(json);
			load_response_struct(response_structure);
			Console.WriteLine(response_structure.message);
		}

		public void enable2fa(string code = null)
		{
			CheckInit();
			string json = req(new NameValueCollection
			{
				["type"] = "2faenable",
				["sessionid"] = sessionid,
				["name"] = name,
				["ownerid"] = ownerid,
				["code"] = code
			});
			response_structure response_structure = response_decoder.string_to_generic<response_structure>(json);
			load_response_struct(response_structure);
			if (response_structure.success)
			{
				if (code == null)
				{
					Console.WriteLine("Your 2FA Secret is: " + response_structure.twoFactor.SecretCode);
					Console.Write("Enter the 6 digit authentication code from your authentication app: ");
					string code2 = Console.ReadLine();
					enable2fa(code2);
				}
				else
				{
					Console.WriteLine("2FA has been successfully enabled!");
					Thread.Sleep(3000);
				}
			}
			else
			{
				Console.WriteLine("Error: " + response_structure.message);
				Thread.Sleep(3000);
				TerminateProcess(GetCurrentProcess(), 1u);
			}
		}

		public void setvar(string var, string data)
		{
			CheckInit();
			string json = req(new NameValueCollection
			{
				["type"] = "setvar",
				["var"] = var,
				["data"] = data,
				["sessionid"] = sessionid,
				["name"] = name,
				["ownerid"] = ownerid
			});
			response_structure response_structure = response_decoder.string_to_generic<response_structure>(json);
			if (response_structure.ownerid == ownerid)
			{
				load_response_struct(response_structure);
			}
			else
			{
				TerminateProcess(GetCurrentProcess(), 1u);
			}
		}

		public string getvar(string var)
		{
			CheckInit();
			string json = req(new NameValueCollection
			{
				["type"] = "getvar",
				["var"] = var,
				["sessionid"] = sessionid,
				["name"] = name,
				["ownerid"] = ownerid
			});
			response_structure response_structure = response_decoder.string_to_generic<response_structure>(json);
			if (response_structure.ownerid == ownerid)
			{
				load_response_struct(response_structure);
				if (response_structure.success)
				{
					return response_structure.response;
				}
			}
			else
			{
				TerminateProcess(GetCurrentProcess(), 1u);
			}
			return null;
		}

		public void ban(string reason = null)
		{
			CheckInit();
			string json = req(new NameValueCollection
			{
				["type"] = "ban",
				["reason"] = reason,
				["sessionid"] = sessionid,
				["name"] = name,
				["ownerid"] = ownerid
			});
			response_structure response_structure = response_decoder.string_to_generic<response_structure>(json);
			if (response_structure.ownerid == ownerid)
			{
				load_response_struct(response_structure);
			}
			else
			{
				TerminateProcess(GetCurrentProcess(), 1u);
			}
		}

		public string var(string varid)
		{
			CheckInit();
			string json = req(new NameValueCollection
			{
				["type"] = "var",
				["varid"] = varid,
				["sessionid"] = sessionid,
				["name"] = name,
				["ownerid"] = ownerid
			});
			response_structure response_structure = response_decoder.string_to_generic<response_structure>(json);
			if (response_structure.ownerid == ownerid)
			{
				load_response_struct(response_structure);
				if (response_structure.success)
				{
					return response_structure.message;
				}
			}
			else
			{
				TerminateProcess(GetCurrentProcess(), 1u);
			}
			return null;
		}

		public List<users> fetchOnline()
		{
			CheckInit();
			string json = req(new NameValueCollection
			{
				["type"] = "fetchOnline",
				["sessionid"] = sessionid,
				["name"] = name,
				["ownerid"] = ownerid
			});
			response_structure response_structure = response_decoder.string_to_generic<response_structure>(json);
			load_response_struct(response_structure);
			if (response_structure.success)
			{
				return response_structure.users;
			}
			return null;
		}

		public void fetchStats()
		{
			CheckInit();
			string json = req(new NameValueCollection
			{
				["type"] = "fetchStats",
				["sessionid"] = sessionid,
				["name"] = name,
				["ownerid"] = ownerid
			});
			response_structure response_structure = response_decoder.string_to_generic<response_structure>(json);
			load_response_struct(response_structure);
			if (response_structure.success)
			{
				load_app_data(response_structure.appinfo);
			}
		}

		public List<msg> chatget(string channelname)
		{
			CheckInit();
			string json = req(new NameValueCollection
			{
				["type"] = "chatget",
				["channel"] = channelname,
				["sessionid"] = sessionid,
				["name"] = name,
				["ownerid"] = ownerid
			});
			response_structure response_structure = response_decoder.string_to_generic<response_structure>(json);
			load_response_struct(response_structure);
			if (response_structure.success)
			{
				return response_structure.messages;
			}
			return null;
		}

		public bool chatsend(string msg, string channelname)
		{
			CheckInit();
			string json = req(new NameValueCollection
			{
				["type"] = "chatsend",
				["message"] = msg,
				["channel"] = channelname,
				["sessionid"] = sessionid,
				["name"] = name,
				["ownerid"] = ownerid
			});
			response_structure response_structure = response_decoder.string_to_generic<response_structure>(json);
			load_response_struct(response_structure);
			if (response_structure.success)
			{
				return true;
			}
			return false;
		}

		public bool checkblack()
		{
			CheckInit();
			string value = WindowsIdentity.GetCurrent().User.Value;
			string json = req(new NameValueCollection
			{
				["type"] = "checkblacklist",
				["hwid"] = value,
				["sessionid"] = sessionid,
				["name"] = name,
				["ownerid"] = ownerid
			});
			response_structure response_structure = response_decoder.string_to_generic<response_structure>(json);
			if (response_structure.ownerid == ownerid)
			{
				load_response_struct(response_structure);
				if (response_structure.success)
				{
					return true;
				}
				return false;
			}
			TerminateProcess(GetCurrentProcess(), 1u);
			return true;
		}

		public string webhook(string webid, string param, string body = "", string conttype = "")
		{
			CheckInit();
			string json = req(new NameValueCollection
			{
				["type"] = "webhook",
				["webid"] = webid,
				["params"] = param,
				["body"] = body,
				["conttype"] = conttype,
				["sessionid"] = sessionid,
				["name"] = name,
				["ownerid"] = ownerid
			});
			response_structure response_structure = response_decoder.string_to_generic<response_structure>(json);
			if (response_structure.ownerid == ownerid)
			{
				load_response_struct(response_structure);
				if (response_structure.success)
				{
					return response_structure.response;
				}
			}
			else
			{
				TerminateProcess(GetCurrentProcess(), 1u);
			}
			return null;
		}

		public byte[] download(string fileid)
		{
			CheckInit();
			string json = req(new NameValueCollection
			{
				["type"] = "file",
				["fileid"] = fileid,
				["sessionid"] = sessionid,
				["name"] = name,
				["ownerid"] = ownerid
			});
			response_structure response_structure = response_decoder.string_to_generic<response_structure>(json);
			load_response_struct(response_structure);
			if (response_structure.success)
			{
				return encryption.str_to_byte_arr(response_structure.contents);
			}
			return null;
		}

		public void log(string message)
		{
			CheckInit();
			req(new NameValueCollection
			{
				["type"] = "log",
				["pcuser"] = Environment.UserName,
				["message"] = message,
				["sessionid"] = sessionid,
				["name"] = name,
				["ownerid"] = ownerid
			});
		}

		public void changeUsername(string username)
		{
			CheckInit();
			string json = req(new NameValueCollection
			{
				["type"] = "changeUsername",
				["newUsername"] = username,
				["sessionid"] = sessionid,
				["name"] = name,
				["ownerid"] = ownerid
			});
			response_structure data = response_decoder.string_to_generic<response_structure>(json);
			load_response_struct(data);
		}

		public static string checksum(string filename)
		{
			using MD5 mD = MD5.Create();
			using FileStream inputStream = File.OpenRead(filename);
			return BitConverter.ToString(mD.ComputeHash(inputStream)).Replace("-", "").ToLowerInvariant();
		}

		public static void error(string message)
		{
			string path = "Logs";
			string text = Path.Combine(path, "ErrorLogs.txt");
			if (!Directory.Exists(path))
			{
				Directory.CreateDirectory(path);
			}
			if (!File.Exists(text))
			{
				using (File.Create(text))
				{
					File.AppendAllText(text, DateTime.Now.ToString() + " > This is the start of your error logs file");
				}
			}
			File.AppendAllText(text, DateTime.Now.ToString() + " > " + message + Environment.NewLine);
			Console.Error.WriteLine("Error: " + message);
			Console.Error.WriteLine("Press any key to exit");
			Console.ReadKey();
			Environment.Exit(0);
		}

		private static string req(NameValueCollection post_data)
		{
			try
			{
				using WebClient webClient = new WebClient();
				webClient.Proxy = null;
				ServicePointManager.ServerCertificateValidationCallback = (RemoteCertificateValidationCallback)Delegate.Combine(ServicePointManager.ServerCertificateValidationCallback, new RemoteCertificateValidationCallback(assertSSL));
				byte[] bytes = webClient.UploadValues("https://keyauth.win/api/1.3/", post_data);
				ServicePointManager.ServerCertificateValidationCallback = (object p0, X509Certificate p1, X509Chain p2, SslPolicyErrors p3) => true;
				sigCheck(Encoding.UTF8.GetString(bytes), webClient.ResponseHeaders, post_data.Get(0));
				Logger.LogEvent(Encoding.Default.GetString(bytes) + "\n");
				return Encoding.Default.GetString(bytes);
			}
			catch (WebException ex)
			{
				if (((HttpWebResponse)ex.Response).StatusCode == (HttpStatusCode)429)
				{
					error("You're connecting too fast to loader, slow down.");
					Logger.LogEvent("You're connecting too fast to loader, slow down.");
					TerminateProcess(GetCurrentProcess(), 1u);
					return "";
				}
				error("Connection failure. Please try again, or contact us for help.");
				Logger.LogEvent("Connection failure. Please try again, or contact us for help.");
				TerminateProcess(GetCurrentProcess(), 1u);
				return "";
			}
		}

		private static bool assertSSL(object sender, X509Certificate certificate, X509Chain chain, SslPolicyErrors sslPolicyErrors)
		{
			if ((!certificate.Issuer.Contains("Google Trust Services") && !certificate.Issuer.Contains("Let's Encrypt")) || sslPolicyErrors != SslPolicyErrors.None)
			{
				error("SSL assertion fail, make sure you're not debugging Network. Disable internet firewall on router if possible. & echo: & echo If not, ask the developer of the program to use custom domains to fix this.");
				Logger.LogEvent("SSL assertion fail, make sure you're not debugging Network. Disable internet firewall on router if possible. If not, ask the developer of the program to use custom domains to fix this.");
				return false;
			}
			return true;
		}

		private static void sigCheck(string resp, WebHeaderCollection headers, string type)
		{
			switch (type)
			{
			case "file":
				return;
			case "2faenable":
				return;
			case "2fadisable":
				return;
			}
			try
			{
				string hex = headers["x-signature-ed25519"];
				string text = headers["x-signature-timestamp"];
				if (!long.TryParse(text, out var result))
				{
					error("Failed to parse the timestamp from the server. Please ensure your device's date and time settings are correct.");
					TerminateProcess(GetCurrentProcess(), 1u);
				}
				DateTime utcDateTime = DateTimeOffset.FromUnixTimeSeconds(result).UtcDateTime;
				if ((DateTime.UtcNow - utcDateTime).TotalSeconds > 20.0)
				{
					error("Date/Time settings aren't synced on your device, please sync them to use the program");
					TerminateProcess(GetCurrentProcess(), 1u);
				}
				byte[] signature = encryption.str_to_byte_arr(hex);
				byte[] publicKey = encryption.str_to_byte_arr("5586b4bc69c7a4b487e4563a4cd96afd39140f919bd31cea7d1c6a1e8439422b");
				string s = text + resp;
				byte[] bytes = Encoding.Default.GetBytes(s);
				Console.Write(" Authenticating");
				if (!Ed25519.CheckValid(signature, bytes, publicKey))
				{
					error("Signature checksum failed. Request was tampered with or session ended most likely. & echo: & echo Response: " + resp);
					Logger.LogEvent(resp + "\n");
					TerminateProcess(GetCurrentProcess(), 1u);
				}
			}
			catch
			{
				error("Signature checksum failed. Request was tampered with or session ended most likely. & echo: & echo Response: " + resp);
				Logger.LogEvent(resp + "\n");
				TerminateProcess(GetCurrentProcess(), 1u);
			}
		}

		private void load_app_data(app_data_structure data)
		{
			app_data.numUsers = data.numUsers;
			app_data.numOnlineUsers = data.numOnlineUsers;
			app_data.numKeys = data.numKeys;
			app_data.version = data.version;
			app_data.customerPanelLink = data.customerPanelLink;
		}

		private void load_user_data(user_data_structure data)
		{
			user_data.username = data.username;
			user_data.ip = data.ip;
			user_data.hwid = data.hwid;
			user_data.createdate = data.createdate;
			user_data.lastlogin = data.lastlogin;
			user_data.subscriptions = data.subscriptions;
		}

		private void load_response_struct(response_structure data)
		{
			response.success = data.success;
			response.message = data.message;
		}
	}
	public static class Logger
	{
		public static bool IsLoggingEnabled { get; set; }

		public static void LogEvent(string content)
		{
			if (!IsLoggingEnabled)
			{
				return;
			}
			string fileNameWithoutExtension = Path.GetFileNameWithoutExtension(Assembly.GetEntryAssembly().Location);
			string text = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData), "KeyAuth", "debug", fileNameWithoutExtension);
			if (!Directory.Exists(text))
			{
				Directory.CreateDirectory(text);
			}
			string path = $"{DateTime.Now:MMM_dd_yyyy}_logs.txt";
			string path2 = Path.Combine(text, path);
			try
			{
				content = RedactField(content, "sessionid");
				content = RedactField(content, "ownerid");
				content = RedactField(content, "app");
				content = RedactField(content, "version");
				content = RedactField(content, "fileid");
				content = RedactField(content, "webhooks");
				content = RedactField(content, "nonce");
				using StreamWriter streamWriter = File.AppendText(path2);
				streamWriter.WriteLine($"[{DateTime.Now}] [{AppDomain.CurrentDomain.FriendlyName}] {content}");
			}
			catch (Exception ex)
			{
				Console.WriteLine("Error logging data: " + ex.Message);
			}
		}

		private static string RedactField(string content, string fieldName)
		{
			string pattern = "\"" + fieldName + "\":\"[^\"]*\"";
			string replacement = "\"" + fieldName + "\":\"REDACTED\"";
			return Regex.Replace(content, pattern, replacement);
		}
	}
	public static class encryption
	{
		[DllImport("kernel32.dll", SetLastError = true)]
		private static extern bool TerminateProcess(IntPtr hProcess, uint uExitCode);

		[DllImport("kernel32.dll", SetLastError = true)]
		private static extern IntPtr GetCurrentProcess();

		public static string HashHMAC(string enckey, string resp)
		{
			byte[] bytes = Encoding.UTF8.GetBytes(enckey);
			byte[] bytes2 = Encoding.UTF8.GetBytes(resp);
			return byte_arr_to_str(new HMACSHA256(bytes).ComputeHash(bytes2));
		}

		public static string byte_arr_to_str(byte[] ba)
		{
			StringBuilder stringBuilder = new StringBuilder(ba.Length * 2);
			foreach (byte b in ba)
			{
				stringBuilder.AppendFormat("{0:x2}", b);
			}
			return stringBuilder.ToString();
		}

		public static byte[] str_to_byte_arr(string hex)
		{
			try
			{
				int length = hex.Length;
				byte[] array = new byte[length / 2];
				for (int i = 0; i < length; i += 2)
				{
					array[i / 2] = Convert.ToByte(hex.Substring(i, 2), 16);
				}
				return array;
			}
			catch
			{
				api.error("The session has ended, open program again.");
				TerminateProcess(GetCurrentProcess(), 1u);
				return null;
			}
		}

		public static string iv_key()
		{
			return Guid.NewGuid().ToString().Substring(0, 16);
		}
	}
	public class json_wrapper
	{
		private DataContractJsonSerializer serializer;

		private object current_object;

		public static bool is_serializable(Type to_check)
		{
			if (!to_check.IsSerializable)
			{
				return to_check.IsDefined(typeof(DataContractAttribute), inherit: true);
			}
			return true;
		}

		public json_wrapper(object obj_to_work_with)
		{
			current_object = obj_to_work_with;
			Type type = current_object.GetType();
			serializer = new DataContractJsonSerializer(type);
			if (!is_serializable(type))
			{
				throw new Exception($"the object {current_object} isn't a serializable");
			}
		}

		public object string_to_object(string json)
		{
			using MemoryStream stream = new MemoryStream(Encoding.Default.GetBytes(json));
			return serializer.ReadObject((Stream)stream);
		}

		public T string_to_generic<T>(string json)
		{
			return (T)string_to_object(json);
		}
	}
}
namespace Cryptographic
{
	public class Ed25519
	{
		private static readonly Dictionary<BigInteger, BigInteger> InverseCache = new Dictionary<BigInteger, BigInteger>();

		private const int BitLength = 256;

		private static readonly BigInteger TwoPowBitLengthMinusTwo = BigInteger.Pow(2, 254);

		private static readonly BigInteger[] TwoPowCache = (from i in Enumerable.Range(0, 512)
			select BigInteger.Pow(2, i)).ToArray();

		private static readonly BigInteger Q = BigInteger.Parse("57896044618658097711785492504343953926634992332820282019728792003956564819949");

		private static readonly BigInteger Qm2 = BigInteger.Parse("57896044618658097711785492504343953926634992332820282019728792003956564819947");

		private static readonly BigInteger Qp3 = BigInteger.Parse("57896044618658097711785492504343953926634992332820282019728792003956564819952");

		private static readonly BigInteger L = BigInteger.Parse("7237005577332262213973186563042994240857116359379907606001950938285454250989");

		private static readonly BigInteger D = BigInteger.Parse("-4513249062541557337682894930092624173785641285191125241628941591882900924598840740");

		private static readonly BigInteger I = BigInteger.Parse("19681161376707505956807079304988542015446066515923890162744021073123829784752");

		private static readonly BigInteger By = BigInteger.Parse("46316835694926478169428394003475163141307993866256225615783033603165251855960");

		private static readonly BigInteger Bx = BigInteger.Parse("15112221349535400772501151409588531511454012693041857206046113283949847762202");

		private static readonly Tuple<BigInteger, BigInteger> B = new Tuple<BigInteger, BigInteger>(Bx.Mod(Q), By.Mod(Q));

		private static readonly BigInteger Un = BigInteger.Parse("57896044618658097711785492504343953926634992332820282019728792003956564819967");

		private static readonly BigInteger Two = new BigInteger(2);

		private static readonly BigInteger Eight = new BigInteger(8);

		private static byte[] ComputeHash(byte[] m)
		{
			using SHA512 sHA = SHA512.Create();
			return sHA.ComputeHash(m);
		}

		private static BigInteger ExpMod(BigInteger number, BigInteger exponent, BigInteger modulo)
		{
			BigInteger bigInteger = BigInteger.One;
			BigInteger bigInteger2 = number.Mod(modulo);
			while (exponent > 0L)
			{
				if (!exponent.IsEven)
				{
					bigInteger = (bigInteger * bigInteger2).Mod(modulo);
				}
				bigInteger2 = (bigInteger2 * bigInteger2).Mod(modulo);
				exponent /= (BigInteger)2;
			}
			return bigInteger;
		}

		private static BigInteger Inv(BigInteger x)
		{
			if (!InverseCache.ContainsKey(x))
			{
				InverseCache[x] = ExpMod(x, Qm2, Q);
			}
			return InverseCache[x];
		}

		private static BigInteger RecoverX(BigInteger y)
		{
			BigInteger bigInteger = y * y;
			BigInteger bigInteger2 = (bigInteger - 1) * Inv(D * bigInteger + 1);
			BigInteger bigInteger3 = ExpMod(bigInteger2, Qp3 / Eight, Q);
			if (!(bigInteger3 * bigInteger3 - bigInteger2).Mod(Q).Equals(BigInteger.Zero))
			{
				bigInteger3 = (bigInteger3 * I).Mod(Q);
			}
			if (!bigInteger3.IsEven)
			{
				bigInteger3 = Q - bigInteger3;
			}
			return bigInteger3;
		}

		private static Tuple<BigInteger, BigInteger> Edwards(BigInteger px, BigInteger py, BigInteger qx, BigInteger qy)
		{
			BigInteger bigInteger = px * qx;
			BigInteger bigInteger2 = py * qy;
			BigInteger bigInteger3 = D * bigInteger * bigInteger2;
			BigInteger num = (px * qy + qx * py) * Inv(1 + bigInteger3);
			return new Tuple<BigInteger, BigInteger>(item2: ((py * qy + bigInteger) * Inv(1 - bigInteger3)).Mod(Q), item1: num.Mod(Q));
		}

		private static Tuple<BigInteger, BigInteger> EdwardsSquare(BigInteger x, BigInteger y)
		{
			BigInteger bigInteger = x * x;
			BigInteger bigInteger2 = y * y;
			BigInteger bigInteger3 = D * bigInteger * bigInteger2;
			BigInteger num = 2 * x * y * Inv(1 + bigInteger3);
			return new Tuple<BigInteger, BigInteger>(item2: ((bigInteger2 + bigInteger) * Inv(1 - bigInteger3)).Mod(Q), item1: num.Mod(Q));
		}

		private static Tuple<BigInteger, BigInteger> ScalarMul(Tuple<BigInteger, BigInteger> point, BigInteger scalar)
		{
			Tuple<BigInteger, BigInteger> tuple = new Tuple<BigInteger, BigInteger>(BigInteger.Zero, BigInteger.One);
			Tuple<BigInteger, BigInteger> tuple2 = point;
			while (scalar > 0L)
			{
				if (!scalar.IsEven)
				{
					tuple = Edwards(tuple.Item1, tuple.Item2, tuple2.Item1, tuple2.Item2);
				}
				tuple2 = EdwardsSquare(tuple2.Item1, tuple2.Item2);
				scalar >>= 1;
			}
			return tuple;
		}

		public static byte[] EncodeInt(BigInteger y)
		{
			byte[] array = y.ToByteArray();
			byte[] array2 = new byte[Math.Max(array.Length, 32)];
			Array.Copy(array, array2, array.Length);
			return array2;
		}

		public static byte[] EncodePoint(BigInteger x, BigInteger y)
		{
			byte[] array = EncodeInt(y);
			array[array.Length - 1] |= (byte)((!x.IsEven) ? 128 : 0);
			return array;
		}

		private static int GetBit(byte[] h, int i)
		{
			return (h[i / 8] >> i % 8) & 1;
		}

		public static byte[] PublicKey(byte[] signingKey)
		{
			byte[] h = ComputeHash(signingKey);
			BigInteger twoPowBitLengthMinusTwo = TwoPowBitLengthMinusTwo;
			for (int i = 3; i < 254; i++)
			{
				if (GetBit(h, i) != 0)
				{
					twoPowBitLengthMinusTwo += TwoPowCache[i];
				}
			}
			Tuple<BigInteger, BigInteger> tuple = ScalarMul(B, twoPowBitLengthMinusTwo);
			return EncodePoint(tuple.Item1, tuple.Item2);
		}

		private static BigInteger HashInt(byte[] m)
		{
			byte[] h = ComputeHash(m);
			BigInteger zero = BigInteger.Zero;
			for (int i = 0; i < 512; i++)
			{
				if (GetBit(h, i) != 0)
				{
					zero += TwoPowCache[i];
				}
			}
			return zero;
		}

		public static byte[] Signature(byte[] message, byte[] signingKey, byte[] publicKey)
		{
			byte[] array = ComputeHash(signingKey);
			BigInteger twoPowBitLengthMinusTwo = TwoPowBitLengthMinusTwo;
			for (int i = 3; i < 254; i++)
			{
				if (GetBit(array, i) != 0)
				{
					twoPowBitLengthMinusTwo += TwoPowCache[i];
				}
			}
			BigInteger bigInteger;
			using (MemoryStream memoryStream = new MemoryStream(32 + message.Length))
			{
				memoryStream.Write(array, 32, 32);
				memoryStream.Write(message, 0, message.Length);
				bigInteger = HashInt(memoryStream.ToArray());
			}
			Tuple<BigInteger, BigInteger> tuple = ScalarMul(B, bigInteger);
			byte[] array2 = EncodePoint(tuple.Item1, tuple.Item2);
			BigInteger y;
			using (MemoryStream memoryStream2 = new MemoryStream(32 + publicKey.Length + message.Length))
			{
				memoryStream2.Write(array2, 0, array2.Length);
				memoryStream2.Write(publicKey, 0, publicKey.Length);
				memoryStream2.Write(message, 0, message.Length);
				y = (bigInteger + HashInt(memoryStream2.ToArray()) * twoPowBitLengthMinusTwo).Mod(L);
			}
			using MemoryStream memoryStream3 = new MemoryStream(64);
			memoryStream3.Write(array2, 0, array2.Length);
			byte[] array3 = EncodeInt(y);
			memoryStream3.Write(array3, 0, array3.Length);
			return memoryStream3.ToArray();
		}

		private static bool IsOnCurve(BigInteger x, BigInteger y)
		{
			BigInteger bigInteger = x * x;
			BigInteger bigInteger2 = y * y;
			BigInteger bigInteger3 = D * bigInteger2 * bigInteger;
			return (bigInteger2 - bigInteger - bigInteger3 - 1).Mod(Q).Equals(BigInteger.Zero);
		}

		private static BigInteger DecodeInt(byte[] s)
		{
			return new BigInteger(s) & Un;
		}

		private static Tuple<BigInteger, BigInteger> DecodePoint(byte[] pointBytes)
		{
			BigInteger bigInteger = new BigInteger(pointBytes) & Un;
			BigInteger bigInteger2 = RecoverX(bigInteger);
			if (((!bigInteger2.IsEven) ? 1 : 0) != GetBit(pointBytes, 255))
			{
				bigInteger2 = Q - bigInteger2;
			}
			Tuple<BigInteger, BigInteger> result = new Tuple<BigInteger, BigInteger>(bigInteger2, bigInteger);
			if (!IsOnCurve(bigInteger2, bigInteger))
			{
				throw new ArgumentException("Decoding point that is not on curve");
			}
			return result;
		}

		public static bool CheckValid(byte[] signature, byte[] message, byte[] publicKey)
		{
			Console.Write(".");
			if (signature.Length != 64)
			{
				throw new ArgumentException("Signature length is wrong");
			}
			if (publicKey.Length != 32)
			{
				throw new ArgumentException("Public key length is wrong");
			}
			Tuple<BigInteger, BigInteger> tuple = DecodePoint(Arrays.CopyOfRange(signature, 0, 32));
			Tuple<BigInteger, BigInteger> point = DecodePoint(publicKey);
			BigInteger scalar = DecodeInt(Arrays.CopyOfRange(signature, 32, 64));
			BigInteger scalar2;
			using (MemoryStream memoryStream = new MemoryStream(32 + publicKey.Length + message.Length))
			{
				byte[] array = EncodePoint(tuple.Item1, tuple.Item2);
				memoryStream.Write(array, 0, array.Length);
				memoryStream.Write(publicKey, 0, publicKey.Length);
				memoryStream.Write(message, 0, message.Length);
				scalar2 = HashInt(memoryStream.ToArray());
			}
			Console.Write(".");
			Tuple<BigInteger, BigInteger> tuple2 = ScalarMul(B, scalar);
			Console.Write(".");
			Tuple<BigInteger, BigInteger> tuple3 = ScalarMul(point, scalar2);
			Tuple<BigInteger, BigInteger> tuple4 = Edwards(tuple.Item1, tuple.Item2, tuple3.Item1, tuple3.Item2);
			if (!tuple2.Item1.Equals(tuple4.Item1) || !tuple2.Item2.Equals(tuple4.Item2))
			{
				return false;
			}
			return true;
		}
	}
	internal static class Arrays
	{
		public static byte[] CopyOfRange(byte[] original, int from, int to)
		{
			int num = to - from;
			byte[] array = new byte[num];
			Array.Copy(original, from, array, 0, num);
			return array;
		}
	}
	internal static class BigIntegerHelpers
	{
		public static BigInteger Mod(this BigInteger num, BigInteger modulo)
		{
			BigInteger bigInteger = num % modulo;
			if (!(bigInteger < 0L))
			{
				return bigInteger;
			}
			return bigInteger + modulo;
		}
	}
}
namespace IntelSystemReport
{
	internal class Program
	{
		public class UserSession
		{
			public string Username { get; set; }

			public DateTime Created { get; set; }

			public DateTime Expires { get; set; }

			public bool IsValid { get; set; }
		}

		public class FastAimbotManager
		{
			private struct CURSORINFO
			{
				public int cbSize;

				public int flags;

				public IntPtr hCursor;

				public int ptX;

				public int ptY;
			}

			private const int CURSOR_SHOWING = 1;

			private const int VK_LBUTTON = 1;

			private bool wasFiring;

			private const int VK_F1 = 112;

			private const int VK_F2 = 113;

			private const int VK_F3 = 114;

			private const int VK_F4 = 115;

			private const int VK_F5 = 116;

			private const int VK_F6 = 117;

			private const int VK_F7 = 118;

			private const int VK_F8 = 119;

			private const int VK_F9 = 120;

			private const int VK_F12 = 123;

			private const int VK_F10 = 121;

			// AimBot Collider External V7A OB56 update (142-byte AoB):
			// entityBase + 0x100 = head collider, entityBase - 0x3D4 = locked aiming collider.
			private static readonly string ColliderScan = "FF FF FF FF 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 FF FF FF FF 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 ?? ?? ?? ?? ?? ?? ?? ?? ?? ?? ?? ?? ?? ?? ?? ?? ?? ?? ?? ?? ?? ?? ?? ?? ?? ?? ?? ?? ?? ?? ?? ?? ?? ?? ?? ?? 00 00 00 00 00 00 00 00 00 00 00 00 00 00 A5 43";

			private readonly string ColliderScanPrefix = BuildScanPrefix(ColliderScan);

			private const long ColliderHeadOffset = 256L; // +0x100 head collider

			private const long ColliderLockedOffset = -980L; // -0x3D4 locked aiming collider

			// Female character "high fake damage" fix (AimBot Collider External V7A OB56):
			// normalizes the female damage/collider pointer table to the standard 0x06146585 slot.
			private static readonly string FemaleFixFind = "6D 00 00 00 F2 A9 06 06 D3 72 17 06 41 23 05 06 45 23 05 06 47 23 05 06 48 23 05 06 49 23 05 06 4A 23 05 06 4C 23 05 06 4D 23 05 06 4E 23 05 06 50 23 05 06 51 23 05 06 52 23 05 06 53 23 05 06 54 23 05 06 55 23 05 06 56 23 05 06 58 23 05 06 59 23 05 06 5A 23 05 06 5B 23 05 06 5C 23 05 06 84 65 14 06 86 65 14 06 87 65 14 06 88 65 14 06 89 65 14 06 8A 65 14 06 8B 65 14 06 8D 65 14 06 8E 65 14 06 91 65 14 06 92 65 14 06 93 65 14 06 95 65 14 06 96 65 14 06 97 65 14 06 98 65 14 06 99 65 14 06 9A 65 14 06 9C 65 14 06 9D 65 14 06 9E 65 14 06 9F 65 14 06 A0 65 14 06 A1 65 14 06 A2 65 14 06 A3 65 14 06 A4 65 14 06 A5 65 14 06 A6 65 14 06 A7 65 14 06 A8 65 14 06 C2 A7 23 06 C3 A7 23 06 C4 A7 23 06 A9 65 14 06 AC 65 14 06 AD 65 14 06 AE 65 14 06 78 B3 12 06 7F 65 14 06 71 23 05 06 72 23 05 06 B3 65 14 06 46 23 05 06 4F 23 05 06 85 65 14 06 9B 65 14 06 4B 23 05 06 57 23 05 06 8C 65 14 06 94 65 14 06 8F 65 14 06 AB 65 14 06 90 65 14 06";

			private static readonly string FemaleFixReplace = "6D 00 00 00 F2 A9 06 06 D3 72 17 06 85 65 14 06 85 65 14 06 85 65 14 06 85 65 14 06 85 65 14 06 85 65 14 06 85 65 14 06 85 65 14 06 85 65 14 06 85 65 14 06 85 65 14 06 85 65 14 06 85 65 14 06 85 65 14 06 85 65 14 06 85 65 14 06 85 65 14 06 85 65 14 06 85 65 14 06 85 65 14 06 85 65 14 06 84 65 14 06 86 65 14 06 87 65 14 06 88 65 14 06 89 65 14 06 8A 65 14 06 8B 65 14 06 8D 65 14 06 8E 65 14 06 91 65 14 06 92 65 14 06 93 65 14 06 95 65 14 06 96 65 14 06 97 65 14 06 98 65 14 06 99 65 14 06 9A 65 14 06 9C 65 14 06 9D 65 14 06 9E 65 14 06 9F 65 14 06 A0 65 14 06 A1 65 14 06 A2 65 14 06 A3 65 14 06 A4 65 14 06 A5 65 14 06 A6 65 14 06 A7 65 14 06 A8 65 14 06 C2 A7 23 06 C3 A7 23 06 C4 A7 23 06 A9 65 14 06 AC 65 14 06 AD 65 14 06 AE 65 14 06 78 B3 12 06 85 65 14 06 85 65 14 06 72 23 05 06 85 65 14 06 85 65 14 06 85 65 14 06 85 65 14 06 85 65 14 06 85 65 14 06 57 65 14 06 8C 65 14 06 8F 65 14 06 8F 65 14 06 AB 65 14 06 AA 65 14 06";

			private static readonly string FemaleFixScanPrefix = "6D 00 00 00 F2 A9 06 06 D3 72 17 06";

			private static readonly byte[] FemaleFixFindBytes = ParseHexBytes(FemaleFixFind);

			private static readonly byte[] FemaleFixReplaceBytes = ParseHexBytes(FemaleFixReplace);

			private volatile bool isFemaleFixEnabled;

			private readonly object femaleFixLock = new object();

			private readonly Dictionary<long, byte[]> femaleOriginalBytes = new Dictionary<long, byte[]>();

			private readonly HashSet<int> femaleFixTriedPids = new HashSet<int>();

			private static byte[] ParseHexBytes(string hex)
			{
				string[] parts = hex.Split(' ');
				byte[] bytes = new byte[parts.Length];
				for (int i = 0; i < parts.Length; i++)
				{
					bytes[i] = Convert.ToByte(parts[i], 16);
				}
				return bytes;
			}

			private static readonly string AimbotScan = "FF FF FF FF 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 FF FF FF FF 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 ?? ?? ?? ?? ?? 00 00 00 00 ?? ?? ?? ?? 00 00 00 00 00 00 00 ?? ?? ?? ?? ?? 00 00 00 00 ?? ?? ?? ?? 00 00 00 00 00 00 00 00 00 00 00 00 00 00 A5 43";

			private readonly string AimbotScanPrefix = BuildScanPrefix(AimbotScan);

			private const long HeadReadOffset = 188L;

			private const long HeadWriteOffset = 184L;

			private const long HeadFastReadOffset = 188L;

			private const long HeadFastWriteOffset = 184L;

			private List<long> cachedColliderAddresses = new List<long>();

			private Dictionary<long, int> colliderOriginalWriteValues = new Dictionary<long, int>();

			private HashSet<long> colliderWrittenAddrs = new HashSet<long>();

			private volatile bool isColliderEnabled;

			private readonly object colliderWriteLock = new object();

			private Thread colliderThread;

			private int colliderSwaps;

			private string colliderGateStat = "";

			private bool headUsedFast = true;

			private List<long> cachedAddresses = new List<long>();

			// Saved original chest/neck payload per entity, so every tick re-applies the
			// same swap instead of toggling the pair back and forth.
			private Dictionary<long, int> chestTargets = new Dictionary<long, int>();

			private Dictionary<long, int> headSwapTargets = new Dictionary<long, int>();

			private Dictionary<long, int> OriginalReadValues = new Dictionary<long, int>();

			private Dictionary<long, int> OriginalWriteValues = new Dictionary<long, int>();

			private HashSet<long> writtenAddrs = new HashSet<long>();

			private Dictionary<long, bool> addrFast = new Dictionary<long, bool>();

			private int cachedProcId = -1;

			private volatile bool isHeadEnabled;

			private readonly object lockObject = new object();

			private readonly object headWriteLock = new object();

			private readonly SemaphoreSlim headOpGate = new SemaphoreSlim(1, 1);

			private readonly HashSet<long> headWrittenAddrs = new HashSet<long>();

			private Thread headThread;

			// Aim power: 1 = LOW (5ms), 2 = HIGH (2ms), 3 = MAX (1ms, high-priority writer threads).
			private volatile int aimPower = 3;

			private volatile int aimIntervalMs = 1;

			private volatile ThreadPriority aimThreadPriority = ThreadPriority.AboveNormal;

			private const int HeadWriteIntervalMs = 5;

			public int AimPower
			{
				get { return aimPower; }
			}

			public string SetAimPower(int level)
			{
				if (level < 1 || level > 3)
				{
					return "Invalid power level";
				}
				aimPower = level;
				aimIntervalMs = (level == 3) ? 1 : ((level == 2) ? 2 : 5);
				aimThreadPriority = (level == 3) ? ThreadPriority.AboveNormal : ((level == 2) ? ThreadPriority.Normal : ThreadPriority.BelowNormal);
				try
				{
					if (headThread != null && headThread.IsAlive)
					{
						headThread.Priority = aimThreadPriority;
					}
					if (colliderThread != null && colliderThread.IsAlive)
					{
						colliderThread.Priority = aimThreadPriority;
					}
				}
				catch
				{
				}
				string name = (level == 3) ? "MAX" : ((level == 2) ? "HIGH" : "LOW");
				LastLog = "✓ AimBot Power " + name + " (" + aimIntervalMs + "ms)";
				LogScan("AIMPOWER level=" + level + " interval=" + aimIntervalMs);
				return LastLog;
			}

			private const int HeadAttachCheckTicks = 200;

			private Mem memory = new Mem();

			private Thread pollThread;

			private volatile bool pollRunning;

			private ulong cachedLibBase;

			private volatile bool isVisibleEnabled;

			private int visTick;

			private const long HipOffset = 1184L;

			private const long HeadColOffset = 864L;

			private Dictionary<long, int> visOriginals = new Dictionary<long, int>();

			private List<long> censusEntities = new List<long>();

			private long censusedLp;

			private int visSwaps;

			private static readonly string LocSAWMY = "20 00 00 00 69 00 6E 00 67 00 61 00 6D 00 65 00 2F 00 70 00 69 00 63 00 6B 00 75 00 70 00 2F 00 70 00 69 00 63 00 6B 00 75 00 70 00 5F 00 61 00 77 00 6D 00 5F 00 67 00 6F 00 6C 00 64 00";

			private static readonly string LocRAWMY = "1D 00 00 00 65 00 66 00 66 00 65 00 63 00 74 00 73 00 2F 00 76 00 66 00 78 00 5F 00 69 00 6E 00 61 00 67 00 6D 00 65 00 5F 00 6C 00 61 00 73 00 65 00 72 00 5F 00 73 00 68 00 6F 00 70 00";

			private static readonly string LocSM82B = "19 00 00 00 69 00 6E 00 67 00 61 00 6D 00 65 00 2F 00 70 00 69 00 63 00 6B 00 75 00 70 00 2F 00 70 00 69 00 63 00 6B 00 75 00 70 00 5F 00 62 00 6D 00 39 00 34 00 00 00 ?? ?? ?? ?? ?? ??";

			private static readonly string LocRM82B = "1D 00 00 00 65 00 66 00 66 00 65 00 63 00 74 00 73 00 2F 00 76 00 66 00 78 00 5F 00 69 00 6E 00 61 00 67 00 6D 00 65 00 5F 00 6C 00 61 00 73 00 65 00 72 00 5F 00 73 00 68 00 6F 00 70 00";

			private static readonly string LocSM24 = "18 00 00 00 69 00 6E 00 67 00 61 00 6D 00 65 00 2F 00 70 00 69 00 63 00 6B 00 75 00 70 00 2F 00 70 00 69 00 63 00 6B 00 75 00 70 00 5F 00 6D 00 32 00 34 ?? ?? ?? ?? ??";

			private static readonly string LocRM24 = "19 00 00 00 65 00 66 00 66 00 65 00 63 00 74 00 73 00 2F 00 76 00 66 00 78 00 5F 00 69 00 6E 00 67 00 61 00 6D 00 65 00 5F 00 6C 00 61 00 73 00 65 00 72 00 00 00 00 00";

			private static readonly string LocSVSK = "1A 00 00 00 69 00 6E 00 67 00 61 00 6D 00 65 00 2F 00 70 00 69 00 63 00 6B 00 75 00 70 00 2F 00 70 00 69 00 63 00 6B 00 75 00 70 00 5F 00 76 00 73 00 6B ?? ?? ?? ?? ??";

			private static readonly string LocRVSK = "19 00 00 00 65 00 66 00 66 00 65 00 63 00 74 00 73 00 2F 00 76 00 66 00 78 00 5F 00 69 00 6E 00 67 00 61 00 6D 00 65 00 5F 00 6C 00 61 00 73 00 65 00 72 00 00 00 00 00";

			private int headSwaps;

			private string gateStat = "";

			private Dictionary<long, bool> slotLive = new Dictionary<long, bool>();

			private int slotLiveCount;

			public string LastLog { get; private set; } = "";

			public bool IsHeadEnabled => isHeadEnabled;

			public bool IsColliderEnabled => isColliderEnabled;

			public bool IsVisibleEnabled => isVisibleEnabled;

			[DllImport("user32.dll")]
			private static extern short GetAsyncKeyState(int vKey);

			[DllImport("user32.dll")]
			private static extern bool GetCursorInfo(ref CURSORINFO pci);

			private bool FireGate()
			{
				try
				{
					if ((GetAsyncKeyState(1) & 0x8000) == 0)
					{
						return false;
					}
					CURSORINFO pci = new CURSORINFO
					{
						cbSize = Marshal.SizeOf(typeof(CURSORINFO))
					};
					if (GetCursorInfo(ref pci))
					{
						return (pci.flags & 1) == 0;
					}
					return true;
				}
				catch
				{
					return false;
				}
			}

			private static string BuildScanPrefix(string pat)
			{
				string[] array = pat.Split(' ');
				int num = -1;
				for (int i = 0; i + 1 < array.Length; i++)
				{
					if (array[i] == "A5" && array[i + 1] == "43")
					{
						num = i + 2;
						break;
					}
				}
				if (num <= 0)
				{
					num = array.Length;
				}
				return string.Join(" ", array.Take(num));
			}

			public FastAimbotManager()
			{
				pollRunning = true;
				pollThread = new Thread((ThreadStart)delegate
				{
					while (pollRunning)
					{
						try
						{
							PollKeys();
						}
						catch
						{
						}
						Thread.Sleep(50);
					}
				});
				pollThread.IsBackground = true;
				pollThread.Start();
				headThread = new Thread((ThreadStart)delegate
				{
					int attachTicks = 0;
					while (pollRunning)
					{
						try
						{
							lock (headWriteLock)
							{
								if (isHeadEnabled && !ScanActive)
								{
									attachTicks++;
									if (attachTicks >= HeadAttachCheckTicks)
									{
										attachTicks = 0;
										if (!AttachProcess())
										{
											isHeadEnabled = false;
											LogScan("HEAD LOST pid=" + cachedProcId + " attach check failed; head disabled");
										}
									}
									if (isHeadEnabled)
									{
										SwapAngles();
									}
								}
								else
								{
									attachTicks = 0;
								}
							}
						}
						catch
						{
						}
						Thread.Sleep(aimIntervalMs);
					}
				});
				headThread.IsBackground = true;
				headThread.Priority = aimThreadPriority;
				headThread.Start();
				colliderThread = new Thread((ThreadStart)delegate
				{
					int attachTicks = 0;
					while (pollRunning)
					{
						try
						{
							lock (colliderWriteLock)
							{
								if (isColliderEnabled && !ScanActive)
								{
									attachTicks++;
									if (attachTicks >= HeadAttachCheckTicks)
									{
										attachTicks = 0;
										if (!AttachProcess())
										{
											isColliderEnabled = false;
											LogScan("COLLIDER LOST pid=" + cachedProcId + " attach check failed; collider disabled");
										}
									}
									if (isColliderEnabled)
									{
										SwapColliderAngles();
									}
								}
								else
								{
									attachTicks = 0;
								}
							}
						}
						catch
						{
						}
						Thread.Sleep(aimIntervalMs);
					}
				});
				colliderThread.IsBackground = true;
				colliderThread.Priority = aimThreadPriority;
				colliderThread.Start();
			}

			public async Task<string> FastScanHeadOnly()
			{
				await headOpGate.WaitAsync().ConfigureAwait(false);
				try
				{
					return await FastScanAll();
				}
				catch (OperationCanceledException)
				{
					return "✓ Scan cancelled";
				}
				finally
				{
					headOpGate.Release();
				}
			}

			public async Task<string> FastScanAndLoadHead()
			{
				await headOpGate.WaitAsync().ConfigureAwait(false);
				try
				{
					string text = await FastScanAll();
					bool hasCache;
					lock (lockObject)
					{
						hasCache = cachedAddresses.Count > 0;
					}
					if (hasCache)
					{
						string text2 = text;
						text = text2 + "\n" + await FastEnableHeadCore().ConfigureAwait(false);
					}
					return text;
				}
				catch (OperationCanceledException)
				{
					return "✓ Scan cancelled";
				}
				finally
				{
					headOpGate.Release();
				}
			}

			private static void LogScan(string line)
			{
				try
				{
					File.AppendAllText(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "ScanLog.txt"), "[" + DateTime.Now.ToString("T") + "] " + line + "\r\n");
				}
				catch
				{
				}
			}

			private void MarkWritten(long a)
			{
				lock (lockObject)
				{
					writtenAddrs.Add(a);
				}
			}

			private bool WriteHeadTracked(long target, int value)
			{
				try
				{
					lock (lockObject)
					{
						if (!OriginalWriteValues.ContainsKey(target))
						{
							byte[] array = memory.SunIsKind(target.ToString("X"), 4L);
							if (array == null || array.Length < 4)
							{
								return false;
							}
							OriginalWriteValues[target] = BitConverter.ToInt32(array, 0);
						}
					}
					if (!memory.WriteMemory(target.ToString("X"), "int", value.ToString()))
					{
						return false;
					}
					lock (lockObject)
					{
						headWrittenAddrs.Add(target);
					}
					return true;
				}
				catch
				{
					return false;
				}
			}

			private bool RestoreWritten()
			{
				lock (headWriteLock)
				{
					List<long> list;
					Dictionary<long, int> dictionary;
					lock (lockObject)
					{
						list = new List<long>(headWrittenAddrs);
						dictionary = new Dictionary<long, int>(OriginalWriteValues);
					}
					bool allRestored = true;
					List<long> list2 = new List<long>();
					foreach (long item in list)
					{
						if (!dictionary.TryGetValue(item, out var value))
						{
							allRestored = false;
							LogScan("HEAD RESTORE missing-original addr=0x" + item.ToString("X"));
							continue;
						}
						bool flag = false;
						for (int i = 0; i < 3 && !flag; i++)
						{
							try
							{
								flag = memory.WriteMemory(item.ToString("X"), "int", value.ToString());
							}
							catch
							{
								flag = false;
							}
							if (!flag)
							{
								Thread.Sleep(2);
							}
						}
						if (flag)
						{
							list2.Add(item);
						}
						else
						{
							allRestored = false;
						}
					}
					lock (lockObject)
					{
						foreach (long item2 in list2)
						{
							headWrittenAddrs.Remove(item2);
							OriginalWriteValues.Remove(item2);
							OriginalReadValues.Remove(item2);
						}
					}
					return allRestored;
				}
			}

			private bool WriteColliderTracked(long target, int value)
			{
				try
				{
					lock (lockObject)
					{
						if (!colliderOriginalWriteValues.ContainsKey(target))
						{
							byte[] array = memory.SunIsKind(target.ToString("X"), 4L);
							if (array == null || array.Length < 4)
							{
								return false;
							}
							colliderOriginalWriteValues[target] = BitConverter.ToInt32(array, 0);
						}
					}
					if (!memory.WriteMemory(target.ToString("X"), "int", value.ToString()))
					{
						return false;
					}
					lock (lockObject)
					{
						colliderWrittenAddrs.Add(target);
					}
					return true;
				}
				catch
				{
					return false;
				}
			}

			private bool RestoreWrittenCollider()
			{
				lock (colliderWriteLock)
				{
					List<long> list;
					Dictionary<long, int> dictionary;
					lock (lockObject)
					{
						list = new List<long>(colliderWrittenAddrs);
						dictionary = new Dictionary<long, int>(colliderOriginalWriteValues);
					}
					bool allRestored = true;
					List<long> list2 = new List<long>();
					foreach (long item in list)
					{
						if (!dictionary.TryGetValue(item, out var value))
						{
							allRestored = false;
							LogScan("COLLIDER RESTORE missing-original addr=0x" + item.ToString("X"));
							continue;
						}
						bool flag = false;
						for (int i = 0; i < 3 && !flag; i++)
						{
							try
							{
								flag = memory.WriteMemory(item.ToString("X"), "int", value.ToString());
							}
							catch
							{
								flag = false;
							}
							if (!flag)
							{
								Thread.Sleep(2);
							}
						}
						if (flag)
						{
							list2.Add(item);
						}
						else
						{
							allRestored = false;
						}
					}
					lock (lockObject)
					{
						foreach (long item2 in list2)
						{
							colliderWrittenAddrs.Remove(item2);
							colliderOriginalWriteValues.Remove(item2);
						}
					}
					return allRestored;
				}
			}

			private bool PatternMatchesAt(long addr, string pattern)
			{
				try
				{
					string[] array = pattern.Split(' ');
					byte[] array2 = memory.SunIsKind(addr.ToString("X"), array.Length);
					if (array2 == null || array2.Length < array.Length)
					{
						return false;
					}
					for (int i = 0; i < array.Length; i++)
					{
						string text = array[i];
						if (!(text == "??") && !(text == "?") && array2[i] != Convert.ToByte(text, 16))
						{
							return false;
						}
					}
					return true;
				}
				catch
				{
					return false;
				}
			}

			public async Task<string> FastScanAndLoadNoRecoil()
			{
				if (!AttachProcess())
				{
					return "✗ Process not available";
				}
				IEnumerable<long> enumerable = await memory.AoBScan2("00 0A 81 EE 10 0A 10 EE 10 8C BD E8 00 00 7A 44 F0 48 2D E9 10 B0 8D E2 02 8B 2D ED 08 D0 4D E2 00 50 A0 E1 10 1A 08 EE 08 40 95 E5 00 00 54 E3", writable: true, executable: true);
				if (enumerable == null || !enumerable.Any())
				{
					return "✗ NoRecoil pattern not found";
				}
				int num = 0;
				foreach (long item in enumerable)
				{
					try
					{
						memory.WriteMemory((item + 16).ToString("X"), "byte", "EF");
						memory.WriteMemory((item + 48).ToString("X"), "byte", "8D");
						num++;
					}
					catch
					{
					}
				}
				LastLog = $"✓ NoRecoil patched at {num} locations";
				return LastLog;
			}

			private static readonly Dictionary<string, List<long>> scanHitCache = new Dictionary<string, List<long>>();

			private List<long> GetCachedScanHits(int procId, string key, string pattern)
			{
				List<long> snapshot;
				lock (scanHitCache)
				{
					List<long> cached;
					if (!scanHitCache.TryGetValue(procId + ":" + key, out cached))
					{
						return null;
					}
					snapshot = new List<long>(cached);
				}
				List<long> alive = new List<long>();
				foreach (long addr in snapshot)
				{
					try
					{
						if (PatternMatchesAt(addr, pattern))
						{
							alive.Add(addr);
						}
					}
					catch
					{
					}
				}
				return alive;
			}

			private void SaveCachedScanHits(int procId, string key, List<long> hits)
			{
				lock (scanHitCache)
				{
					scanHitCache[procId + ":" + key] = new List<long>(hits);
				}
			}

			private void ClearScanHitCache()
			{
				lock (scanHitCache)
				{
					scanHitCache.Clear();
				}
			}

			private async Task<string> FastScanAll()
			{
				lock (headWriteLock)
				{
					isHeadEnabled = false;
				}
				Process process = FindEmulatorProcess();
				if (process == null)
				{
					return "✗ No emulator process found";
				}
				int procId = process.Id;
				try
				{
					process.Dispose();
				}
				catch
				{
				}
				if (cachedProcId > 0 && cachedProcId != procId)
				{
					int pending;
					lock (lockObject)
					{
						pending = headWrittenAddrs.Count;
						headWrittenAddrs.Clear();
						OriginalWriteValues.Clear();
						OriginalReadValues.Clear();
						colliderWrittenAddrs.Clear();
						colliderOriginalWriteValues.Clear();
						cachedColliderAddresses.Clear();
						chestTargets.Clear();
						headSwapTargets.Clear();
					}
					ClearScanHitCache();
					LogScan("HEAD PID-CHANGE old=" + cachedProcId + " new=" + procId + " clearedPending=" + pending);
				}
				else if (memory.OpenProcess(procId))
				{
					RestoreWritten();
				}
				lock (lockObject)
				{
					cachedAddresses.Clear();
					addrFast.Clear();
					slotLive.Clear();
					slotLiveCount = 0;
					chestTargets.Clear();
					headSwapTargets.Clear();
				}
				if (!memory.OpenProcess(procId))
				{
					return "✗ Failed to open process — run as admin?";
				}
				cachedProcId = procId;
				CancellationTokenSource cts = new CancellationTokenSource();
				CancellationTokenSource previousCts = ScanCts;
				if (previousCts != null)
				{
					try
					{
						previousCts.Cancel();
					}
					catch
					{
					}
				}
				ScanCts = cts;
				ScanActive = true;
				ScanProgress = 0.0;
				try
				{
					Progress<double> progress = new Progress<double>(delegate(double p)
					{
						ScanProgress = p;
					});
					List<long> matched = GetCachedScanHits(procId, "head", AimbotScan);
					int rawCount = 0;
					bool usedMapped = false;
					if (matched != null && matched.Count > 0)
					{
						LogScan("HEAD CACHE pid=" + procId + " matched=" + matched.Count);
					}
					else
					{
						string aimbotScanPrefix = AimbotScanPrefix;
						for (int attempt = 0; attempt < 2; attempt++)
						{
							if (attempt == 1)
							{
								LogScan("HEAD RETRY pid=" + procId + " pass=2 mapped=True delay=250 raw=" + rawCount + " matched=0");
								await Task.Delay(250, cts.Token).ConfigureAwait(false);
								if (!AttachProcess())
								{
									LogScan("HEAD RETRY pid=" + procId + " process lost before mapped pass");
									return "✗ Process lost during scan";
								}
								ScanProgress = 0.0;
							}
							IEnumerable<long> scanHits = await memory.AoBScan2(aimbotScanPrefix, writable: true, executable: true, "", progress, cts.Token, attempt == 1).ConfigureAwait(false);
							List<long> rawHits = ((scanHits != null) ? scanHits.ToList() : new List<long>());
							rawCount = rawHits.Count;
							matched = rawHits.Where((long a) => PatternMatchesAt(a, AimbotScan)).Distinct().OrderBy((long a) => a).ToList();
							usedMapped = attempt == 1;
							LogScan("HEAD TRY pid=" + procId + " pass=" + (attempt + 1) + " mapped=" + (attempt == 1 ? "1" : "0") + " raw=" + rawCount + " matched=" + matched.Count);
							if (matched.Count > 0)
							{
								SaveCachedScanHits(procId, "head", matched);
								break;
							}
						}
					}
					if (matched == null || matched.Count == 0)
					{
						LogScan("HEAD MISS pid=" + procId + " raw=" + rawCount + " mapped=1");
						return "✗ Pattern not found (load into a match / wait for the game, then retry)";
					}
					lock (lockObject)
					{
						cachedAddresses.Clear();
						addrFast.Clear();
						chestTargets.Clear();
						headSwapTargets.Clear();
						foreach (long item in matched)
						{
							cachedAddresses.Add(item);
							addrFast[item] = true;
						}
					}
					string text = (usedMapped ? "M" : "F");
					LastLog = $"✓ Found {cachedAddresses.Count} head addresses [" + text + "]";
					int num5 = 0;
					try
					{
						num5 = ValidateSlots();
					}
					catch
					{
					}
					LastLog = LastLog + " live=" + num5;
					LogScan("HEAD pid=" + procId + " tier=" + text + " raw=" + rawCount + " uniq=" + matched.Count + " live=" + num5 + " " + LastLog + " mapped=" + (usedMapped ? "1" : "0"));
					return LastLog;
				}
				catch (OperationCanceledException)
				{
					return "✓ Scan cancelled";
				}
				catch (Exception ex)
				{
					LogScan("HEAD SCANERR pid=" + procId + " " + ex.GetType().Name + ": " + ex.Message);
					return "✗ Scan error: " + ex.Message;
				}
				finally
				{
					if (object.ReferenceEquals(ScanCts, cts))
					{
						ScanCts = null;
					}
					ScanActive = false;
					try
					{
						cts.Dispose();
					}
					catch
					{
					}
				}
			}

			private async Task<string> FastScanAllCollider()
			{
				lock (colliderWriteLock)
				{
					isColliderEnabled = false;
				}
				Process process = FindEmulatorProcess();
				if (process == null)
				{
					return "✗ No emulator process found";
				}
				int procId = process.Id;
				try
				{
					process.Dispose();
				}
				catch
				{
				}
				if (cachedProcId > 0 && cachedProcId != procId)
				{
					int pending;
					lock (lockObject)
					{
						pending = colliderWrittenAddrs.Count;
						colliderWrittenAddrs.Clear();
						colliderOriginalWriteValues.Clear();
						headWrittenAddrs.Clear();
						OriginalWriteValues.Clear();
						OriginalReadValues.Clear();
						cachedAddresses.Clear();
						addrFast.Clear();
						slotLive.Clear();
						slotLiveCount = 0;
						chestTargets.Clear();
						headSwapTargets.Clear();
					}
					ClearScanHitCache();
					LogScan("COLLIDER PID-CHANGE old=" + cachedProcId + " new=" + procId + " clearedPending=" + pending);
				}
				else if (memory.OpenProcess(procId))
				{
					RestoreWrittenCollider();
				}
				lock (lockObject)
				{
					cachedColliderAddresses.Clear();
				}
				if (!memory.OpenProcess(procId))
				{
					return "✗ Failed to open process — run as admin?";
				}
				cachedProcId = procId;
				CancellationTokenSource cts = new CancellationTokenSource();
				CancellationTokenSource previousCts = ScanCts;
				if (previousCts != null)
				{
					try
					{
						previousCts.Cancel();
					}
					catch
					{
					}
				}
				ScanCts = cts;
				ScanActive = true;
				ScanProgress = 0.0;
				try
				{
					Progress<double> progress = new Progress<double>(delegate(double p)
					{
						ScanProgress = p;
					});
					List<long> matched = GetCachedScanHits(procId, "collider", ColliderScan);
					int rawCount = 0;
					bool usedMapped = false;
					if (matched != null && matched.Count > 0)
					{
						LogScan("COLLIDER CACHE pid=" + procId + " matched=" + matched.Count);
					}
					else
					{
						string colliderScanPrefix = ColliderScanPrefix;
						for (int attempt = 0; attempt < 2; attempt++)
						{
							if (attempt == 1)
							{
								LogScan("COLLIDER RETRY pid=" + procId + " pass=2 mapped=True delay=250 raw=" + rawCount + " matched=0");
								await Task.Delay(250, cts.Token).ConfigureAwait(false);
								if (!AttachProcess())
								{
									LogScan("COLLIDER RETRY pid=" + procId + " process lost before mapped pass");
									return "✗ Process lost during scan";
								}
								ScanProgress = 0.0;
							}
							IEnumerable<long> scanHits = await memory.AoBScan2(colliderScanPrefix, writable: true, executable: true, "", progress, cts.Token, attempt == 1).ConfigureAwait(false);
							List<long> rawHits = ((scanHits != null) ? scanHits.ToList() : new List<long>());
							rawCount = rawHits.Count;
							matched = rawHits.Where((long a) => PatternMatchesAt(a, ColliderScan)).Distinct().OrderBy((long a) => a).ToList();
							usedMapped = attempt == 1;
							LogScan("COLLIDER TRY pid=" + procId + " pass=" + (attempt + 1) + " mapped=" + (attempt == 1 ? "1" : "0") + " raw=" + rawCount + " matched=" + matched.Count);
							if (matched.Count > 0)
							{
								SaveCachedScanHits(procId, "collider", matched);
								break;
							}
						}
					}
					if (matched == null || matched.Count == 0)
					{
						LogScan("COLLIDER MISS pid=" + procId + " raw=" + rawCount + " mapped=1");
						return "✗ Pattern not found (load into a match / wait for the game, then retry)";
					}
					lock (lockObject)
					{
						cachedColliderAddresses.Clear();
						chestTargets.Clear();
						headSwapTargets.Clear();
						foreach (long item in matched)
						{
							cachedColliderAddresses.Add(item);
						}
					}
					string text = (usedMapped ? "M" : "F");
					LastLog = $"✓ Found {cachedColliderAddresses.Count} collider addresses [" + text + "]";
					int num5 = 0;
					try
					{
						num5 = ValidateColliderSlots();
					}
					catch
					{
					}
					LastLog = LastLog + " live=" + num5;
					LogScan("COLLIDER pid=" + procId + " tier=" + text + " raw=" + rawCount + " uniq=" + matched.Count + " live=" + num5 + " " + LastLog + " mapped=" + (usedMapped ? "1" : "0"));
					return LastLog;
				}
				catch (OperationCanceledException)
				{
					return "✓ Scan cancelled";
				}
				catch (Exception ex)
				{
					LogScan("COLLIDER SCANERR pid=" + procId + " " + ex.GetType().Name + ": " + ex.Message);
					return "✗ Scan error: " + ex.Message;
				}
				finally
				{
					if (object.ReferenceEquals(ScanCts, cts))
					{
						ScanCts = null;
					}
					ScanActive = false;
					try
					{
						cts.Dispose();
					}
					catch
					{
					}
				}
			}

			private int ValidateColliderSlots()
			{
				int live = 0;
				List<long> list;
				lock (lockObject)
				{
					list = new List<long>(cachedColliderAddresses);
				}
				foreach (long item in list)
				{
					try
					{
						byte[] headBytes = memory.SunIsKind((item + ColliderHeadOffset).ToString("X"), 4L);
						if (headBytes != null && headBytes.Length >= 4 && BitConverter.ToInt32(headBytes, 0) != 0)
						{
							live++;
						}
					}
					catch
					{
					}
				}
				return live;
			}

			public async Task<string> FastValidate()
			{
				Dictionary<long, bool> tiers;
				lock (lockObject)
				{
					if (cachedAddresses.Count == 0)
					{
						return "Scan first";
					}
					tiers = new Dictionary<long, bool>(addrFast);
				}
				if (!AttachProcess())
				{
					return "Process mismatch, rescan";
				}
				await Task.Yield();
				string aimbotScan = AimbotScan;
				List<long> list = new List<long>();
				Dictionary<long, bool> dictionary = new Dictionary<long, bool>();
				foreach (KeyValuePair<long, bool> item in tiers)
				{
					try
					{
						if (PatternMatchesAt(item.Key, aimbotScan) || PatternMatchesAt(item.Key, AimbotScan))
						{
							list.Add(item.Key);
							dictionary[item.Key] = item.Value;
						}
					}
					catch
					{
					}
				}
				int num = tiers.Count - list.Count;
				lock (lockObject)
				{
					cachedAddresses = new List<long>(list);
					addrFast = new Dictionary<long, bool>(dictionary);
				}
				int num2 = ValidateSlots();
				LastLog = "✓ Validate alive=" + list.Count + "/" + tiers.Count + " dropped=" + num + " liveAngles=" + num2;
				try
				{
					File.AppendAllText(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "ScanLog.txt"), "[" + DateTime.Now.ToString("T") + "] VALIDATE " + LastLog + " pid=" + cachedProcId + "\r\n");
				}
				catch
				{
				}
				return LastLog;
			}

			private int ValidateSlots()
			{
				Dictionary<long, bool> dictionary;
				lock (lockObject)
				{
					dictionary = new Dictionary<long, bool>(addrFast);
				}
				int num = 0;
				Dictionary<long, bool> dictionary2 = new Dictionary<long, bool>();
				foreach (KeyValuePair<long, bool> item in dictionary)
				{
					long num2 = 0L;
					bool flag = false;
					try
					{
						flag = AnglesOk(item.Key, HeadWriteOffset, HeadReadOffset);
					}
					catch
					{
					}
					dictionary2[item.Key] = flag;
					if (flag)
					{
						num++;
					}
				}
				lock (lockObject)
				{
					slotLive = dictionary2;
					slotLiveCount = num;
					return num;
				}
			}

			private uint ReadU32(ulong addr)
			{
				try
				{
					byte[] array = memory.SunIsKind(addr.ToString("X"), 4L);
					if (array == null || array.Length < 4)
					{
						return uint.MaxValue;
					}
					return BitConverter.ToUInt32(array, 0);
				}
				catch
				{
					return uint.MaxValue;
				}
			}

			private async Task<ulong> AutoBase()
			{
				if (cachedLibBase != 0L)
				{
					try
					{
						byte[] array = memory.SunIsKind((cachedLibBase + 171192060).ToString("X"), 4L);
						if (array != null && array.Length >= 4 && BitConverter.ToUInt32(array, 0) != 0)
						{
							return cachedLibBase;
						}
					}
					catch
					{
					}
					cachedLibBase = 0uL;
				}
				string dir = AppDomain.CurrentDomain.BaseDirectory;
				IEnumerable<long> enumerable = await memory.AoBScan2("7F 45 4C 46 01", writable: true, executable: true);
				int num = enumerable?.Count() ?? 0;
				int num2 = 0;
				int num3 = 0;
				ulong num4 = 0uL;
				float num5 = 0f;
				if (enumerable != null)
				{
					foreach (long item in from x in enumerable.Distinct()
						orderby x
						select x)
					{
						num2++;
						if (num2 > 2000)
						{
							break;
						}
						uint num6 = ReadU32((ulong)(item + 171192060));
						if (num6 == 0 || num6 == uint.MaxValue)
						{
							continue;
						}
						uint num7 = ReadU32(num6);
						if (num7 == 0 || num7 == uint.MaxValue)
						{
							continue;
						}
						uint num8 = ReadU32(num7 + 92);
						if (num8 == 0 || num8 == uint.MaxValue)
						{
							continue;
						}
						uint num9 = ReadU32(num8);
						if (num9 == 0 || num9 == uint.MaxValue)
						{
							continue;
						}
						uint num10 = ReadU32(num9 + 80);
						if (num10 == 0 || num10 == uint.MaxValue)
						{
							continue;
						}
						uint num11 = ReadU32(num10 + 200);
						if (num11 == 0 || num11 == uint.MaxValue)
						{
							continue;
						}
						uint num12 = ReadU32(num11 + 16);
						if (num12 == 0 || num12 == uint.MaxValue || num12 > 128)
						{
							continue;
						}
						num3++;
						uint num13 = ReadU32(num10 + 148);
						if (num13 != 0 && num13 != uint.MaxValue)
						{
							float num14 = 0f;
							bool flag = true;
							for (int num15 = 0; num15 < 4; num15++)
							{
								try
								{
									byte[] array2 = memory.SunIsKind(((ulong)(num13 + 4804 + num15 * 4)).ToString("X"), 4L);
									if (array2 == null || array2.Length < 4)
									{
										flag = false;
										break;
									}
									float num16 = BitConverter.ToSingle(array2, 0);
									if (float.IsNaN(num16) || float.IsInfinity(num16))
									{
										flag = false;
										break;
									}
									num14 += num16 * num16;
								}
								catch
								{
									flag = false;
									break;
								}
							}
							if (flag && num14 >= 0.9f && num14 <= 1.1f)
							{
								num4 = (ulong)item;
								num5 = num14;
							}
						}
						if (num4 == 0L)
						{
							num4 = (ulong)item;
						}
						break;
					}
				}
				if (num4 != 0L)
				{
					cachedLibBase = num4;
					try
					{
						File.AppendAllText(Path.Combine(dir, "ScanLog.txt"), "[" + DateTime.Now.ToString("T") + "] AUTOBASE lib=0x" + num4.ToString("X") + " hits=" + num + " tested=" + num2 + " walked=" + num3 + " quatnorm=" + num5.ToString("F3") + "\r\n");
					}
					catch
					{
					}
					return num4;
				}
				try
				{
					File.AppendAllText(Path.Combine(dir, "ScanLog.txt"), "[" + DateTime.Now.ToString("T") + "] AUTOBASE no-walk hits=" + num + " tested=" + num2 + "\r\n");
				}
				catch
				{
				}
				try
				{
					string path = Path.Combine(dir, "libbase.txt");
					if (File.Exists(path))
					{
						string text = File.ReadAllText(path).Trim();
						if (text.StartsWith("0x") || text.StartsWith("0X"))
						{
							text = text.Substring(2);
						}
						int num17 = text.IndexOfAny(new char[4] { ' ', '\t', '\r', '\n' });
						if (num17 >= 0)
						{
							text = text.Substring(0, num17);
						}
						ulong num18 = Convert.ToUInt64(text, 16);
						if (num18 != 0L)
						{
							cachedLibBase = num18;
							try
							{
								File.AppendAllText(Path.Combine(dir, "ScanLog.txt"), "[" + DateTime.Now.ToString("T") + "] AUTOBASE fallback=file lib=0x" + num18.ToString("X") + "\r\n");
							}
							catch
							{
							}
							return num18;
						}
					}
				}
				catch
				{
				}
				return 0uL;
			}

			public async Task<string> FastBoneProbe()
			{
				string dir = AppDomain.CurrentDomain.BaseDirectory;
				Process process = FindEmulatorProcess();
				if (process == null)
				{
					return "✗ No emulator process found";
				}
				cachedProcId = process.Id;
				if (!memory.OpenProcess(cachedProcId))
				{
					return "✗ Failed to open process — run as admin?";
				}
				ulong num = await AutoBase();
				if (num == 0L)
				{
					return "✗ Auto-base failed (no ELF+chain) - see ScanLog";
				}
				StringBuilder log = new StringBuilder();
				log.Append("lib=0x" + num.ToString("X") + " (auto)\r\n");
				long[] array = new long[6] { 171192060L, 0L, 92L, 0L, 80L, 148L };
				string[] array2 = new string[6] { "InitBase", "Facade", "Statics", "CurrentGame", "Match", "LocalPlayer" };
				ulong num2 = 0uL;
				bool flag = true;
				for (int i = 0; i < array.Length; i++)
				{
					ulong addr = ((i == 0) ? (num + (ulong)array[i]) : (num2 + (ulong)array[i]));
					uint num3 = ReadU32(addr);
					if (num3 == uint.MaxValue)
					{
						log.Append(array2[i] + " @0x" + addr.ToString("X") + " UNREADABLE\r\n");
						flag = false;
						break;
					}
					log.Append(array2[i] + " @0x" + addr.ToString("X") + " = 0x" + num3.ToString("X8") + "\r\n");
					if (num3 == 0)
					{
						log.Append("NULL at " + array2[i] + "\r\n");
						flag = false;
						break;
					}
					num2 = num3;
				}
				if (!flag)
				{
					try
					{
						File.AppendAllText(Path.Combine(dir, "ScanLog.txt"), "[" + DateTime.Now.ToString("T") + "] BONEPROBE chain-broken\r\n" + log.ToString());
					}
					catch
					{
					}
					return "✗ Chain broken - see ScanLog";
				}
				ulong num4 = num2;
				uint num5 = ReadU32(num4 + 1284);
				log.Append("AvatarManager @0x" + (num4 + 1284).ToString("X") + " = 0x" + num5.ToString("X8") + "\r\n");
				uint num6 = ((num5 != 0 && num5 != uint.MaxValue) ? ReadU32((ulong)num5 + 168uL) : 0u);
				log.Append("Avatar @+0xA8 = 0x" + num6.ToString("X8") + "\r\n");
				uint nodes = ((num6 != 0 && num6 != uint.MaxValue) ? ReadU32((ulong)num6 + 112uL) : 0u);
				log.Append("Nodes @+0x70 = 0x" + nodes.ToString("X8") + "\r\n");
				string text;
				if (nodes == 0 || nodes == uint.MaxValue)
				{
					text = "✗ Avatar walk dead (mgr/avatar/nodes) - see ScanLog";
				}
				else
				{
					uint[] a1 = new uint[48];
					float[] f1 = new float[48];
					for (int j = 0; j < 48; j++)
					{
						uint value = (a1[j] = ReadU32((ulong)(nodes + j * 4)));
						try
						{
							f1[j] = BitConverter.ToSingle(BitConverter.GetBytes(value), 0);
						}
						catch
						{
							f1[j] = float.NaN;
						}
					}
					float[] array3 = new float[4];
					for (int k = 0; k < 4; k++)
					{
						try
						{
							byte[] array4 = memory.SunIsKind((num4 + 4804 + (ulong)(k * 4)).ToString("X"), 4L);
							array3[k] = ((array4 != null && array4.Length >= 4) ? BitConverter.ToSingle(array4, 0) : float.NaN);
						}
						catch
						{
							array3[k] = float.NaN;
						}
					}
					log.Append("quat1=" + array3[0].ToString("F3") + "," + array3[1].ToString("F3") + "," + array3[2].ToString("F3") + "," + array3[3].ToString("F3") + " <- STRAFE/TURN NOW (5s)\r\n");
					await Task.Delay(5000);
					int num7 = 0;
					for (int l = 0; l < 48; l++)
					{
						uint num8 = ReadU32((ulong)(nodes + l * 4));
						float num9 = float.NaN;
						try
						{
							num9 = BitConverter.ToSingle(BitConverter.GetBytes(num8), 0);
						}
						catch
						{
						}
						bool flag2 = num8 != a1[l];
						float num10 = ((!float.IsNaN(num9) && !float.IsNaN(f1[l])) ? Math.Abs(num9 - f1[l]) : 0f);
						if (flag2 && num10 > 0.001f)
						{
							num7++;
						}
						log.Append("n" + l + ": 0x" + a1[l].ToString("X8") + "->0x" + num8.ToString("X8") + " f=" + f1[l].ToString("F2") + "->" + num9.ToString("F2") + (flag2 ? " CHG" : "") + "\r\n");
					}
					text = "✓ Bone probe logged moving=" + num7 + "/" + 48 + " - see ScanLog BONEPROBE";
				}
				try
				{
					File.AppendAllText(Path.Combine(dir, "ScanLog.txt"), "[" + DateTime.Now.ToString("T") + "] BONEPROBE\r\n" + log.ToString());
				}
				catch
				{
				}
				LastLog = text;
				return text;
			}

			public async Task<string> FastCensus()
			{
				string dir = AppDomain.CurrentDomain.BaseDirectory;
				Process process = FindEmulatorProcess();
				if (process == null)
				{
					return "✗ No emulator process found";
				}
				cachedProcId = process.Id;
				if (!memory.OpenProcess(cachedProcId))
				{
					return "✗ Failed to open process — run as admin?";
				}
				ulong libBase = await AutoBase();
				if (libBase == 0L)
				{
					return "✗ Auto-base failed - see ScanLog";
				}
				await Task.Yield();
				StringBuilder stringBuilder = new StringBuilder();
				stringBuilder.Append("lib=0x" + libBase.ToString("X") + " (auto)\r\n");
				long[] array = new long[5] { 171192060L, 0L, 92L, 0L, 80L };
				string[] array2 = new string[5] { "InitBase", "Facade", "Statics", "CurrentGame", "Match" };
				ulong num = 0uL;
				bool flag = true;
				for (int i = 0; i < array.Length; i++)
				{
					ulong addr = ((i == 0) ? (libBase + (ulong)array[i]) : (num + (ulong)array[i]));
					uint num2 = ReadU32(addr);
					if (num2 == uint.MaxValue)
					{
						stringBuilder.Append(array2[i] + " UNREADABLE\r\n");
						flag = false;
						break;
					}
					stringBuilder.Append(array2[i] + "=0x" + num2.ToString("X8") + "\r\n");
					if (num2 == 0)
					{
						stringBuilder.Append("NULL at " + array2[i] + "\r\n");
						flag = false;
						break;
					}
					num = num2;
				}
				string text;
				if (!flag)
				{
					text = "✗ Chain broken - see ScanLog";
				}
				else
				{
					ulong num3 = num;
					uint num4 = ReadU32(num3 + 148);
					uint num5 = ((num4 != 0 && num4 != uint.MaxValue) ? ReadU32(num4) : 0u);
					uint num6 = ReadU32(num3 + 200);
					uint num7 = ((num6 != 0 && num6 != uint.MaxValue) ? ReadU32(num6 + 16) : 0u);
					uint num8 = ((num6 != 0 && num6 != uint.MaxValue) ? ReadU32(num6 + 40) : 0u);
					stringBuilder.Append("LP=0x" + num4.ToString("X8") + " klass=0x" + num5.ToString("X8") + "\r\n");
					stringBuilder.Append("dict=0x" + num6.ToString("X8") + " count=" + num7 + " arr=0x" + num8.ToString("X8") + "\r\n");
					int num9 = 0;
					int num10 = 0;
					int num11 = 0;
					if (num8 != 0 && num8 != uint.MaxValue && num7 != 0 && num7 <= 128)
					{
						for (uint num12 = 0u; num12 < num7 && num12 < 64; num12++)
						{
							ReadU32((ulong)num8 + (ulong)(num12 * 16));
							uint num13 = ReadU32((ulong)((long)num8 + (long)(num12 * 16) + 4));
							int num14;
							switch (num13)
							{
							case uint.MaxValue:
								num11++;
								continue;
							default:
								num14 = (int)ReadU32(num13);
								break;
							case 0u:
								num14 = 0;
								break;
							}
							uint num15 = (uint)num14;
							bool flag2 = num5 != 0 && num15 == num5;
							if (flag2)
							{
								num9++;
							}
							else
							{
								num10++;
							}
							float num16 = float.NaN;
							float num17 = float.NaN;
							float num18 = float.NaN;
							if (num13 != 0 && num15 != uint.MaxValue)
							{
								try
								{
									byte[] array3 = memory.SunIsKind(((ulong)num13 + 117uL).ToString("X"), 4L);
									byte[] array4 = memory.SunIsKind(((ulong)num13 + 121uL).ToString("X"), 4L);
									byte[] array5 = memory.SunIsKind(((ulong)num13 + 125uL).ToString("X"), 4L);
									if (array3 != null && array3.Length >= 4)
									{
										num16 = BitConverter.ToSingle(array3, 0);
									}
									if (array4 != null && array4.Length >= 4)
									{
										num17 = BitConverter.ToSingle(array4, 0);
									}
									if (array5 != null && array5.Length >= 4)
									{
										num18 = BitConverter.ToSingle(array5, 0);
									}
								}
								catch
								{
								}
							}
							stringBuilder.Append("e" + num12 + ": ent=0x" + num13.ToString("X8") + " klass=0x" + num15.ToString("X8") + (flag2 ? " PLAYER" : "") + " pos=[" + num16.ToString("F1") + "," + num17.ToString("F1") + "," + num18.ToString("F1") + "]\r\n");
						}
					}
					int num19 = 0;
					try
					{
						lock (lockObject)
						{
							num19 = cachedAddresses.Count;
						}
					}
					catch
					{
					}
					text = "✓ Census dict=" + num7 + " players=" + num9 + " others=" + num10 + " pattern=" + num19 + " - see ScanLog";
					stringBuilder.Append("SUMMARY dict=" + num7 + " players=" + num9 + " others=" + num10 + " unread=" + num11 + " patternCached=" + num19 + "\r\n");
				}
				try
				{
					File.AppendAllText(Path.Combine(dir, "ScanLog.txt"), "[" + DateTime.Now.ToString("T") + "] CENSUS\r\n" + stringBuilder.ToString());
				}
				catch
				{
				}
				LastLog = text;
				return text;
			}

			public async Task<string> FastEnableFemaleFix()
			{
				await headOpGate.WaitAsync().ConfigureAwait(false);
				try
				{
					return await EnableFemaleFixCore().ConfigureAwait(false);
				}
				finally
				{
					headOpGate.Release();
				}
			}

			private async Task<string> EnableFemaleFixCore()
			{
				lock (femaleFixLock)
				{
					if (isFemaleFixEnabled && femaleOriginalBytes.Count > 0)
					{
						return "✓ Female Fix already ON (" + femaleOriginalBytes.Count + " blocks)";
					}
				}
				Process process = FindEmulatorProcess();
				if (process == null)
				{
					return "✗ No emulator process found";
				}
				int procId = process.Id;
				try
				{
					process.Dispose();
				}
				catch
				{
				}
				if (cachedProcId != procId)
				{
					lock (femaleFixLock)
					{
						femaleOriginalBytes.Clear();
						isFemaleFixEnabled = false;
					}
					ClearScanHitCache();
					cachedProcId = procId;
				}
				lock (femaleFixTriedPids)
				{
					if (femaleFixTriedPids.Contains(procId))
					{
						return "✗ Female Fix pattern not found on this game build";
					}
				}
				if (!memory.OpenProcess(procId))
				{
					return "✗ Failed to open process — run as admin?";
				}
				List<long> matched = GetCachedScanHits(procId, "femalefix", FemaleFixFind);
				if (matched == null || matched.Count == 0)
				{
					Progress<double> progress = new Progress<double>(delegate(double p)
					{
						ScanProgress = p;
					});
					IEnumerable<long> hits = await memory.AoBScan2(FemaleFixScanPrefix, writable: true, executable: true, "", progress, CancellationToken.None, includeMapped: false).ConfigureAwait(false);
					matched = ((hits != null) ? hits.ToList() : new List<long>()).Where((long a) => PatternMatchesAt(a, FemaleFixFind)).Distinct().OrderBy((long a) => a).ToList();
					if (matched.Count > 0)
					{
						SaveCachedScanHits(procId, "femalefix", matched);
					}
				}
				if (matched.Count == 0)
				{
					lock (femaleFixTriedPids)
					{
						femaleFixTriedPids.Add(procId);
					}
					LogScan("FEMALEFIX MISS pid=" + procId);
					return "✗ Female Fix pattern not found on this game build";
				}
				int applied = 0;
				lock (femaleFixLock)
				{
					foreach (long addr in matched)
					{
						try
						{
							byte[] orig = memory.SunIsKind(addr.ToString("X"), FemaleFixFindBytes.Length);
							if (orig == null || orig.Length != FemaleFixFindBytes.Length)
							{
								continue;
							}
							if (!femaleOriginalBytes.ContainsKey(addr))
							{
								femaleOriginalBytes[addr] = orig;
							}
							if (memory.WriteRawBytes(addr, FemaleFixReplaceBytes))
							{
								applied++;
							}
						}
						catch
						{
						}
					}
					isFemaleFixEnabled = applied > 0;
				}
				LastLog = "✓ Female Fix ON blocks=" + applied;
				LogScan("FEMALEFIX-ON pid=" + procId + " blocks=" + applied);
				return LastLog;
			}

			public string FastDisableFemaleFix()
			{
				lock (femaleFixLock)
				{
					if (!isFemaleFixEnabled && femaleOriginalBytes.Count == 0)
					{
						return "Female Fix already OFF";
					}
					int restored = 0;
					bool attached = cachedProcId > 0 && memory.OpenProcess(cachedProcId);
					if (attached)
					{
						foreach (KeyValuePair<long, byte[]> item in femaleOriginalBytes)
						{
							try
							{
								if (memory.WriteRawBytes(item.Key, item.Value))
								{
									restored++;
								}
							}
							catch
							{
							}
						}
					}
					femaleOriginalBytes.Clear();
					isFemaleFixEnabled = false;
					LastLog = "✓ Female Fix OFF restored=" + restored;
					LogScan("FEMALEFIX-OFF restored=" + restored + " attached=" + (attached ? "1" : "0"));
					return LastLog;
				}
			}

			public async Task<string> FastEnableHeadAimbot()
			{
				if (isHeadEnabled)
				{
					return "Head already enabled";
				}
				await headOpGate.WaitAsync().ConfigureAwait(false);
				try
				{
					return await FastEnableHeadCore().ConfigureAwait(false);
				}
				finally
				{
					headOpGate.Release();
				}
			}

			private async Task<string> FastEnableHeadCore()
			{
				bool hasCache;
				lock (lockObject)
				{
					hasCache = cachedAddresses.Count > 0;
				}
				if (!hasCache)
				{
					string text = await FastScanAll().ConfigureAwait(false);
					lock (lockObject)
					{
						hasCache = cachedAddresses.Count > 0;
					}
					if (!hasCache)
					{
						return text.Contains("cancelled") ? "Scan cancelled" : text;
					}
				}
				if (!AttachProcess())
				{
					LogScan("HEAD RECOVER pid=" + cachedProcId + " attach failed; rescanning");
					string text2 = await FastScanAll().ConfigureAwait(false);
					lock (lockObject)
					{
						hasCache = cachedAddresses.Count > 0;
					}
					if (!hasCache)
					{
						return text2.Contains("cancelled") ? "Scan cancelled" : text2;
					}
					if (!AttachProcess())
					{
						return "Process mismatch, rescan";
					}
				}
				DisableColliderCore();
				await EnableFemaleFixCore().ConfigureAwait(false);
				lock (headWriteLock)
				{
					if (isHeadEnabled)
					{
						return "Head already enabled";
					}
					SwapAngles();
					isHeadEnabled = true;
				}
				LastLog = "✓ Head ON swaps=" + headSwaps;
				LogScan("HEAD-ON swaps=" + headSwaps + " gates=" + gateStat + " addrs=" + cachedAddresses.Count);
				return LastLog;
			}

			public async Task<string> FastDisableHeadAimbot()
			{
				await headOpGate.WaitAsync().ConfigureAwait(false);
				try
				{
					return DisableHeadCore();
				}
				finally
				{
					headOpGate.Release();
				}
			}

			private string DisableHeadCore()
			{
				int pending;
				lock (lockObject)
				{
					pending = headWrittenAddrs.Count;
				}
				bool wasEnabled = isHeadEnabled;
				if (!wasEnabled && pending == 0)
				{
					return "Head already disabled";
				}
				lock (headWriteLock)
				{
					isHeadEnabled = false;
				}
				bool attached = AttachProcess();
				bool restored = attached && RestoreWritten();
				lock (lockObject)
				{
					pending = headWrittenAddrs.Count;
					if (pending == 0)
					{
						chestTargets.Clear();
						headSwapTargets.Clear();
					}
				}
				if (restored)
				{
					LastLog = "✓ Head OFF";
				}
				else
				{
					LastLog = "Head OFF (restore pending=" + pending + (attached ? "" : ", process unavailable") + ")";
				}
				LogScan("HEAD-OFF pid=" + cachedProcId + " was=" + (wasEnabled ? "1" : "0") + " attached=" + (attached ? "1" : "0") + " restored=" + (restored ? "1" : "0") + " pending=" + pending);
				return LastLog;
			}

			public async Task<string> FastScanColliderOnly()
			{
				await headOpGate.WaitAsync().ConfigureAwait(false);
				try
				{
					return await FastScanAllCollider();
				}
				catch (OperationCanceledException)
				{
					return "✓ Scan cancelled";
				}
				finally
				{
					headOpGate.Release();
				}
			}

			public async Task<string> FastEnableCollider()
			{
				if (isColliderEnabled)
				{
					return "Collider already enabled";
				}
				await headOpGate.WaitAsync().ConfigureAwait(false);
				try
				{
					return await FastEnableColliderCore().ConfigureAwait(false);
				}
				finally
				{
					headOpGate.Release();
				}
			}

			private async Task<string> FastEnableColliderCore()
			{
				bool hasCache;
				lock (lockObject)
				{
					hasCache = cachedColliderAddresses.Count > 0;
				}
				if (!hasCache)
				{
					string text = await FastScanAllCollider().ConfigureAwait(false);
					lock (lockObject)
					{
						hasCache = cachedColliderAddresses.Count > 0;
					}
					if (!hasCache)
					{
						return text.Contains("cancelled") ? "Scan cancelled" : text;
					}
				}
				if (!AttachProcess())
				{
					LogScan("COLLIDER RECOVER pid=" + cachedProcId + " attach failed; rescanning");
					string text2 = await FastScanAllCollider().ConfigureAwait(false);
					lock (lockObject)
					{
						hasCache = cachedColliderAddresses.Count > 0;
					}
					if (!hasCache)
					{
						return text2.Contains("cancelled") ? "Scan cancelled" : text2;
					}
					if (!AttachProcess())
					{
						return "Process mismatch, rescan";
					}
				}
				DisableHeadCore();
				await EnableFemaleFixCore().ConfigureAwait(false);
				lock (colliderWriteLock)
				{
					if (isColliderEnabled)
					{
						return "Collider already enabled";
					}
					SwapColliderAngles();
					isColliderEnabled = true;
				}
				LastLog = "✓ Collider ON swaps=" + colliderSwaps;
				LogScan("COLLIDER-ON swaps=" + colliderSwaps + " gates=" + colliderGateStat + " addrs=" + cachedColliderAddresses.Count);
				return LastLog;
			}

			public async Task<string> FastDisableCollider()
			{
				await headOpGate.WaitAsync().ConfigureAwait(false);
				try
				{
					return DisableColliderCore();
				}
				finally
				{
					headOpGate.Release();
				}
			}

			private string DisableColliderCore()
			{
				int pending;
				lock (lockObject)
				{
					pending = colliderWrittenAddrs.Count;
				}
				bool wasEnabled = isColliderEnabled;
				if (!wasEnabled && pending == 0)
				{
					return "Collider already disabled";
				}
				lock (colliderWriteLock)
				{
					isColliderEnabled = false;
				}
				bool attached = AttachProcess();
				bool restored = attached && RestoreWrittenCollider();
				lock (lockObject)
				{
					pending = colliderWrittenAddrs.Count;
					if (pending == 0)
					{
						chestTargets.Clear();
						headSwapTargets.Clear();
					}
				}
				if (restored)
				{
					LastLog = "✓ Collider OFF";
				}
				else
				{
					LastLog = "Collider OFF (restore pending=" + pending + (attached ? "" : ", process unavailable") + ")";
				}
				LogScan("COLLIDER-OFF pid=" + cachedProcId + " was=" + (wasEnabled ? "1" : "0") + " attached=" + (attached ? "1" : "0") + " restored=" + (restored ? "1" : "0") + " pending=" + pending);
				return LastLog;
			}

			private bool ColliderOk(int hip, int head)
			{
				if (hip == 0 || head == 0)
				{
					return false;
				}
				if (hip == -1 || head == -1)
				{
					return false;
				}
				return true;
			}

			private void SwapVisible()
			{
				int num = 0;
				List<long> list;
				lock (lockObject)
				{
					list = new List<long>(censusEntities);
				}
				long num2 = censusedLp;
				foreach (long item in list)
				{
					try
					{
						if (item == num2)
						{
							continue;
						}
						byte[] array = memory.SunIsKind((item + 1184).ToString("X"), 4L);
						byte[] array2 = memory.SunIsKind((item + 864).ToString("X"), 4L);
						if (array == null || array2 == null || array.Length < 4 || array2.Length < 4)
						{
							continue;
						}
						int num3 = BitConverter.ToInt32(array, 0);
						int head = BitConverter.ToInt32(array2, 0);
						if (!ColliderOk(num3, head))
						{
							continue;
						}
						lock (lockObject)
						{
							if (!visOriginals.ContainsKey(item))
							{
								visOriginals[item] = num3;
							}
						}
						memory.WriteMemory((item + 1184).ToString("X"), "int", head.ToString());
						MarkWritten(item + 1184);
						num++;
					}
					catch
					{
					}
				}
				visSwaps = num;
			}

			private void RestoreVisible()
			{
				List<KeyValuePair<long, int>> list;
				lock (lockObject)
				{
					list = new List<KeyValuePair<long, int>>(visOriginals);
					visOriginals.Clear();
				}
				foreach (KeyValuePair<long, int> item in list)
				{
					try
					{
						memory.WriteMemory((item.Key + 1184).ToString("X"), "int", item.Value.ToString());
					}
					catch
					{
					}
				}
			}

			private async Task<int> RefreshCensusEntities()
			{
				List<long> kept = new List<long>();
				long self = 0L;
				try
				{
					ulong num = await AutoBase();
					if (num == 0L)
					{
						return 0;
					}
					long[] array = new long[5] { 171192060L, 0L, 92L, 0L, 80L };
					ulong num2 = 0uL;
					for (int i = 0; i < array.Length; i++)
					{
						ulong addr = ((i == 0) ? (num + (ulong)array[i]) : (num2 + (ulong)array[i]));
						uint num3 = ReadU32(addr);
						if (num3 == 0 || num3 == uint.MaxValue)
						{
							return 0;
						}
						num2 = num3;
					}
					ulong num4 = num2;
					uint num5 = ReadU32(num4 + 148);
					uint num6 = ((num5 != 0 && num5 != uint.MaxValue) ? ReadU32(num5) : 0u);
					uint num7 = ReadU32(num4 + 200);
					uint num8 = ((num7 != 0 && num7 != uint.MaxValue) ? ReadU32(num7 + 16) : 0u);
					uint num9 = ((num7 != 0 && num7 != uint.MaxValue) ? ReadU32(num7 + 40) : 0u);
					if (num9 == 0 || num9 == uint.MaxValue || num8 == 0 || num8 > 128)
					{
						return 0;
					}
					self = num5;
					for (uint num10 = 0u; num10 < num8 && num10 < 64; num10++)
					{
						uint num11 = ReadU32((ulong)((long)num9 + (long)(num10 * 16) + 4));
						if (num11 != 0 && num11 != uint.MaxValue)
						{
							uint num12 = ReadU32(num11);
							if (num12 != 0 && num12 != uint.MaxValue && (num6 == 0 || num12 == num6) && num11 != self)
							{
								kept.Add(num11);
							}
						}
					}
				}
				catch
				{
				}
				lock (lockObject)
				{
					censusEntities = kept;
					censusedLp = self;
				}
				return kept.Count;
			}

			private int ColliderProbe()
			{
				string baseDirectory = AppDomain.CurrentDomain.BaseDirectory;
				StringBuilder stringBuilder = new StringBuilder();
				int num = 0;
				int num2 = 0;
				List<long> list;
				lock (lockObject)
				{
					list = new List<long>(censusEntities);
				}
				foreach (long item in list)
				{
					try
					{
						num2++;
						byte[] array = memory.SunIsKind((item + 1184).ToString("X"), 4L);
						byte[] array2 = memory.SunIsKind((item + 864).ToString("X"), 4L);
						byte[] array3 = memory.SunIsKind((item + 84).ToString("X"), 4L);
						byte[] array4 = memory.SunIsKind((item + 80).ToString("X"), 4L);
						int hip = ((array != null && array.Length >= 4) ? BitConverter.ToInt32(array, 0) : 0);
						int head = ((array2 != null && array2.Length >= 4) ? BitConverter.ToInt32(array2, 0) : 0);
						int num3 = ((array3 != null && array3.Length >= 4) ? BitConverter.ToInt32(array3, 0) : 0);
						int num4 = ((array4 != null && array4.Length >= 4) ? BitConverter.ToInt32(array4, 0) : (-1));
						bool flag = ColliderOk(hip, head);
						if (flag)
						{
							num++;
						}
						stringBuilder.Append("e=0x" + item.ToString("X") + " hip=0x" + hip.ToString("X8") + " head=0x" + head.ToString("X8") + " locked=0x" + num3.ToString("X8") + " dead=" + num4 + (flag ? " PASS" : "") + "\r\n");
					}
					catch
					{
					}
				}
				stringBuilder.Append("SUMMARY foes=" + num2 + " pass=" + num + "\r\n");
				try
				{
					File.AppendAllText(Path.Combine(baseDirectory, "ScanLog.txt"), "[" + DateTime.Now.ToString("T") + "] VISPROBE\r\n" + stringBuilder.ToString());
				}
				catch
				{
				}
				return num;
			}

			public async Task<string> FastEnableVisibleAimbot()
			{
				if (isVisibleEnabled)
				{
					return "Visible already enabled";
				}
				int num = 0;
				lock (lockObject)
				{
					num = censusEntities.Count;
				}
				if (num == 0)
				{
					return "No foes censused - Visible ON first";
				}
				if (!AttachProcess())
				{
					return "Process mismatch, rescan";
				}
				SwapVisible();
				isVisibleEnabled = true;
				LastLog = "✓ Visible ON swaps=" + visSwaps;
				try
				{
					File.AppendAllText(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "ScanLog.txt"), "[" + DateTime.Now.ToString("T") + "] VISIBLE-ON swaps=" + visSwaps + " addrs=" + censusEntities.Count + "\r\n");
				}
				catch
				{
				}
				return LastLog;
			}

			public async Task<string> FastDisableVisibleAimbot()
			{
				if (!isVisibleEnabled)
				{
					return "Visible already disabled";
				}
				if (AttachProcess())
				{
					RestoreVisible();
				}
				isVisibleEnabled = false;
				LastLog = "✓ Visible OFF (colliders restored)";
				return LastLog;
			}

			public async Task<string> FastScanAndEnableVisible()
			{
				_ = 1;
				try
				{
					if (ScanCts != null)
					{
						try
						{
							ScanCts.Cancel();
						}
						catch
						{
						}
					}
					ScanCts = new CancellationTokenSource();
					ScanActive = true;
					ScanProgress = 0.0;
					Process process = FindEmulatorProcess();
					if (process == null)
					{
						return "✗ No emulator process";
					}
					cachedProcId = process.Id;
					if (!memory.OpenProcess(cachedProcId))
					{
						return "✗ Attach failed - run as admin?";
					}
					int foes = await RefreshCensusEntities();
					if (foes == 0)
					{
						return "✗ No foes censused - enter a LIVE match, then retry";
					}
					int pass = ColliderProbe();
					if (pass == 0)
					{
						return "✗ Collider slots dead on this build (0/" + foes + " pass) - see ScanLog VISPROBE, zero writes made";
					}
					string text = await FastEnableVisibleAimbot();
					return "✓ Census foes=" + foes + " probe=" + pass + "\n" + text;
				}
				catch (OperationCanceledException)
				{
					return "✓ Scan cancelled";
				}
				finally
				{
					ScanActive = false;
				}
			}

			private static string LocSearch(string name)
			{
				return name.ToUpperInvariant() switch
				{
					"AWMY" => LocSAWMY, 
					"M82B" => LocSM82B, 
					"M24" => LocSM24, 
					"VSK" => LocSVSK, 
					_ => null, 
				};
			}

			private static string LocReplace(string name)
			{
				return name.ToUpperInvariant() switch
				{
					"AWMY" => LocRAWMY, 
					"M82B" => LocRM82B, 
					"M24" => LocRM24, 
					"VSK" => LocRVSK, 
					_ => null, 
				};
			}

			public async Task<string> SetLocation(string name, bool on)
			{
				try
				{
					string text = (on ? LocSearch(name) : LocReplace(name));
					string replace = (on ? LocReplace(name) : LocSearch(name));
					if (text == null || replace == null)
					{
						return "Unknown location (AWMY/M82B/M24/VSK)";
					}
					Process process = FindEmulatorProcess();
					if (process == null)
					{
						return "Emulator not found";
					}
					if (!memory.OpenProcess(process.Id))
					{
						return "Attach failed";
					}
					IEnumerable<long> enumerable = await memory.AoBScan2(text, writable: true, executable: true);
					if (enumerable == null || !enumerable.Any())
					{
						return "No Pattern Found";
					}
					int num = 0;
					foreach (long item in enumerable)
					{
						try
						{
							string[] array = replace.Split(' ');
							List<string> list = new List<string>();
							string[] array2 = array;
							foreach (string text2 in array2)
							{
								if (text2 == "??" || text2 == "?")
								{
									break;
								}
								list.Add(text2);
							}
							if (list.Count != 0)
							{
								memory.WriteMemory(item.ToString("X"), "bytes", string.Join(" ", list));
								num++;
							}
						}
						catch
						{
						}
					}
					return "Location " + name.ToUpperInvariant() + (on ? (" Enabled (" + num + ")") : (" Disabled (" + num + ")"));
				}
				catch (Exception ex)
				{
					return "ERROR: " + ex.Message;
				}
			}

			private bool AttachProcess()
			{
				Process process = FindEmulatorProcess();
				if (process == null)
				{
					return false;
				}
				try
				{
					if (process.Id != cachedProcId)
					{
						return false;
					}
					return memory.OpenProcess(process.Id);
				}
				finally
				{
					try
					{
						process.Dispose();
					}
					catch
					{
					}
				}
			}

			private static bool SlotPairOk(int chest, int neck)
			{
				if (chest == 0 || neck == 0 || chest == -1 || neck == -1 || chest == neck)
				{
					return false;
				}
				uint ux = (uint)chest;
				uint uy = (uint)neck;
				// OB56 V7A chest/neck hitbox slots are encoded 32-bit values:
				// every slot of an entity shares the upper 20 bits and differs in the low 12.
				if ((ux >> 12) == (uy >> 12))
				{
					return true;
				}
				// Also support plain float yaw/pitch builds.
				float fx = BitConverter.ToSingle(BitConverter.GetBytes(chest), 0);
				float fy = BitConverter.ToSingle(BitConverter.GetBytes(neck), 0);
				if (float.IsNaN(fx) || float.IsInfinity(fx) || float.IsNaN(fy) || float.IsInfinity(fy))
				{
					return false;
				}
				return fx >= -5f && fx <= 365f && Math.Abs(fx) >= 1E-06f && fy >= -95f && fy <= 95f && Math.Abs(fy) >= 1E-06f;
			}

			private bool AnglesOk(long e, long ro, long wo)
			{
				try
				{
					byte[] array = memory.SunIsKind((e + ro).ToString("X"), 4L);
					byte[] array2 = memory.SunIsKind((e + wo).ToString("X"), 4L);
					if (array == null || array2 == null || array.Length < 4 || array2.Length < 4)
					{
						return false;
					}
					return SlotPairOk(BitConverter.ToInt32(array, 0), BitConverter.ToInt32(array2, 0));
				}
				catch
				{
					return false;
				}
			}

			private int ApplyColliderSwap(List<long> list, Func<long, int, bool> writer, out string stat)
			{
				int swaps = 0;
				int valid = 0;
				int invalid = 0;
				uint sampleHead = 0u;
				uint sampleLocked = 0u;
				bool haveSample = false;
				foreach (long item in list)
				{
					try
					{
						long headAddr = item + ColliderHeadOffset;
						long lockedAddr = item + ColliderLockedOffset;
						byte[] headBytes = memory.SunIsKind(headAddr.ToString("X"), 4L);
						byte[] lockedBytes = memory.SunIsKind(lockedAddr.ToString("X"), 4L);
						if (headBytes == null || lockedBytes == null || headBytes.Length < 4 || lockedBytes.Length < 4)
						{
							invalid++;
							continue;
						}
						int head = BitConverter.ToInt32(headBytes, 0);
						int locked = BitConverter.ToInt32(lockedBytes, 0);
						if (head == 0 || head == -1)
						{
							invalid++;
							continue;
						}
						valid++;
						if (!haveSample)
						{
							sampleHead = (uint)head;
							sampleLocked = (uint)locked;
							haveSample = true;
						}
						if (locked == head || writer(lockedAddr, head))
						{
							swaps++;
						}
					}
					catch
					{
						invalid++;
					}
				}
				stat = "COLLIDER m:" + valid + "/" + list.Count + "s" + invalid + " sR=0x" + sampleHead.ToString("X8", CultureInfo.InvariantCulture) + " sW=0x" + sampleLocked.ToString("X8", CultureInfo.InvariantCulture);
				return swaps;
			}

			private int ApplyAngleSwap(List<long> list, out string stat)
			{
				int swaps = 0;
				int valid = 0;
				int invalid = 0;
				Func<long, int, bool> writer = WriteHeadTracked;
				uint sampleChest = 0u;
				uint sampleNeck = 0u;
				bool haveSample = false;
				foreach (long item in list)
				{
					try
					{
						long chestAddr = item + HeadWriteOffset;
						long neckAddr = item + HeadReadOffset;
						byte[] chestBytes = memory.SunIsKind(chestAddr.ToString("X"), 4L);
						byte[] neckBytes = memory.SunIsKind(neckAddr.ToString("X"), 4L);
						if (chestBytes == null || neckBytes == null || chestBytes.Length < 4 || neckBytes.Length < 4)
						{
							invalid++;
							continue;
						}
						int chest = BitConverter.ToInt32(chestBytes, 0);
						int neck = BitConverter.ToInt32(neckBytes, 0);
						if (!SlotPairOk(chest, neck))
						{
							invalid++;
							continue;
						}
						valid++;
						if (!haveSample)
						{
							sampleChest = (uint)chest;
							sampleNeck = (uint)neck;
							haveSample = true;
						}
						int targetChest;
						int targetNeck;
						lock (lockObject)
						{
							if (!chestTargets.TryGetValue(item, out targetChest) || !headSwapTargets.TryGetValue(item, out targetNeck))
							{
								targetChest = neck;
								targetNeck = chest;
								chestTargets[item] = targetChest;
								headSwapTargets[item] = targetNeck;
							}
						}
						bool chestOk = true;
						bool neckOk = true;
						byte[] curChest = memory.SunIsKind(chestAddr.ToString("X"), 4L);
						if (curChest == null || BitConverter.ToInt32(curChest, 0) != targetChest)
						{
							chestOk = writer(chestAddr, targetChest);
						}
						byte[] curNeck = memory.SunIsKind(neckAddr.ToString("X"), 4L);
						if (curNeck == null || BitConverter.ToInt32(curNeck, 0) != targetNeck)
						{
							neckOk = writer(neckAddr, targetNeck);
						}
						if (chestOk && neckOk)
						{
							swaps++;
						}
					}
					catch
					{
						invalid++;
					}
				}
				stat = "m:" + valid + "/" + list.Count + "s" + invalid + " sR=0x" + sampleNeck.ToString("X8", CultureInfo.InvariantCulture) + " sW=0x" + sampleChest.ToString("X8", CultureInfo.InvariantCulture);
				return swaps;
			}

			private void SwapAngles()
			{
				List<long> list;
				lock (lockObject)
				{
					list = new List<long>(cachedAddresses);
				}
				headSwaps = ApplyAngleSwap(list, out gateStat);
			}

			private void SwapColliderAngles()
			{
				List<long> list;
				lock (lockObject)
				{
					list = new List<long>(cachedColliderAddresses);
				}
				colliderSwaps = ApplyColliderSwap(list, WriteColliderTracked, out colliderGateStat);
			}

			private void SwapStyle(long ro, long wo)
			{
				List<long> list;
				lock (lockObject)
				{
					list = new List<long>(cachedAddresses);
				}
				foreach (long item in list)
				{
					lock (lockObject)
					{
						if (addrFast.ContainsKey(item))
						{
							_ = addrFast[item];
						}
					}
					try
					{
						byte[] array = memory.SunIsKind((item + ro).ToString("X"), 4L);
						byte[] array2 = memory.SunIsKind((item + wo).ToString("X"), 4L);
						if (array != null && array2 != null && array.Length >= 4 && array2.Length >= 4)
						{
							int num = BitConverter.ToInt32(array, 0);
							memory.WriteMemory((item + wo).ToString("X"), "int", num.ToString());
							MarkWritten(item + wo);
						}
					}
					catch
					{
					}
				}
			}

			public string GetStatus()
			{
				return string.Format("Head: {0} ({1} addrs) | Collider: {2} ({3} addrs) | FemaleFix: {4} | Visible: {5}", isHeadEnabled ? "ON" : "OFF", cachedAddresses.Count, isColliderEnabled ? "ON" : "OFF", cachedColliderAddresses.Count, isFemaleFixEnabled ? "ON" : "OFF", isVisibleEnabled ? "ON" : "OFF");
			}

			public string GetCurrentBinds()
			{
				return "F6=Scan F7=NeckON F8=NeckOFF F9=HeadON F10=HeadOFF";
			}

			public static string ExtractCountLabel(string scanResult)
			{
				if (string.IsNullOrEmpty(scanResult)) return "0 entities found";
				System.Text.RegularExpressions.Match m = System.Text.RegularExpressions.Regex.Match(scanResult, @"(\d+)\s*(?:heads?|hits?|entities|targets?|found)", System.Text.RegularExpressions.RegexOptions.IgnoreCase);
				if (m.Success) return m.Groups[1].Value + " entities found";
				System.Text.RegularExpressions.Match m2 = System.Text.RegularExpressions.Regex.Match(scanResult, @"\b(\d+)\b");
				if (m2.Success && scanResult.IndexOf('✓') >= 0) return m2.Groups[1].Value + " entities found";
				return scanResult.IndexOf('✓') >= 0 ? "Entities ready" : "0 entities found";
			}

			private static int _isScanning = 0;

			public void PollKeys()
			{
				if ((GetAsyncKeyState(0x75) & 0x8000) != 0) // F6: Scan only
				{
					if (Interlocked.CompareExchange(ref _isScanning, 1, 0) != 0) return;
					try
					{
						Program.ShowEmulatorPopup("SCANNING...", "Searching entities...", true, false);
						string scanRes = FastScanHeadOnly().GetAwaiter().GetResult();
						Program.ShowEmulatorPopup("SCAN COMPLETE", ExtractCountLabel(scanRes), scanRes.IndexOf('✓') >= 0, true);
					}
					finally { Interlocked.Exchange(ref _isScanning, 0); }
					Thread.Sleep(250);
				}
				else if ((GetAsyncKeyState(0x78) & 0x8000) != 0) // F9: Head ON
				{
					string enRes = FastEnableHeadAimbot().GetAwaiter().GetResult();
					if (enRes.IndexOf('✓') < 0 && enRes.IndexOf("already", StringComparison.OrdinalIgnoreCase) < 0)
					{
						Program.ShowEmulatorPopup("SCANNING...", "Searching entities...", true, false);
						string scanRes = FastScanHeadOnly().GetAwaiter().GetResult();
						enRes = FastEnableHeadAimbot().GetAwaiter().GetResult();
						Program.ShowEmulatorPopup("AIM BOT ON", ExtractCountLabel(scanRes), enRes.IndexOf('✓') >= 0, true);
					}
					else
					{
						Program.ShowEmulatorPopup("AIM BOT ON", "Active", true, true);
					}
					Thread.Sleep(150);
				}
				else if ((GetAsyncKeyState(0x79) & 0x8000) != 0) // F10: Head OFF
				{
					FastDisableHeadAimbot().GetAwaiter().GetResult();
					Program.ShowEmulatorPopup("HEAD OFF", "Restored", false, true);
					Thread.Sleep(150);
				}
				else if ((GetAsyncKeyState(0x76) & 0x8000) != 0) // F7: Neck ON
				{
					string enRes = FastEnableHeadAimbot().GetAwaiter().GetResult();
					if (enRes.IndexOf('✓') < 0 && enRes.IndexOf("already", StringComparison.OrdinalIgnoreCase) < 0)
					{
						Program.ShowEmulatorPopup("SCANNING...", "Searching entities...", true, false);
						string scanRes = FastScanHeadOnly().GetAwaiter().GetResult();
						enRes = FastEnableHeadAimbot().GetAwaiter().GetResult();
						Program.ShowEmulatorPopup("NECK AIM ON", ExtractCountLabel(scanRes), enRes.IndexOf('✓') >= 0, true);
					}
					else
					{
						Program.ShowEmulatorPopup("NECK AIM ON", "Active", true, true);
					}
					Thread.Sleep(150);
				}
				else if ((GetAsyncKeyState(0x77) & 0x8000) != 0) // F8: Neck OFF
				{
					FastDisableHeadAimbot().GetAwaiter().GetResult();
					Program.ShowEmulatorPopup("NECK OFF", "Restored", false, true);
					Thread.Sleep(150);
				}
				if (isVisibleEnabled && !ScanActive)
				{
					visTick++;
					bool flag = FireGate();
					if (flag && visTick % 4 == 0)
					{
						try
						{
							SwapVisible();
						}
						catch
						{
						}
					}
					if (!flag && wasFiring)
					{
						try
						{
							if (AttachProcess())
							{
								RestoreVisible();
							}
						}
						catch
						{
						}
					}
					wasFiring = flag;
					if (visTick % 40 == 0)
					{
						try
						{
							RefreshCensusEntities().GetAwaiter().GetResult();
						}
						catch
						{
						}
					}
				}
				else
				{
					visTick = 0;
					wasFiring = false;
				}
			}
		}

		private const int PORT = 9000;

		private const string APP_NAME = "Ify206313's Application";

		private const string OWNER_ID = "3tZJq4aweS";

		private const string VERSION = "1.0";

		public static api KeyAuthApp = new api("Ify206313's Application", "3tZJq4aweS", "1.0");

		private static FastAimbotManager fastAimbot = new FastAimbotManager();

		public static double ScanProgress = 0.0;

		public static volatile bool ScanActive = false;

		public static CancellationTokenSource ScanCts = null;

		private static Dictionary<string, UserSession> Sessions = new Dictionary<string, UserSession>();

		private const int SW_HIDE = 0;

		private const int SW_SHOW = 5;

		private static readonly string[] EmulatorProcessNames = new string[12]
		{
			"HD-Player", "hdplayer", "hdplayer64", "hdplayer32", "ldplayer", "LDPlayer", "BlueStacks", "Bluestacks", "MSIAppPlayer", "msi",
			"MEmu", "Nox"
		};

		[DllImport("kernel32.dll")]
		private static extern IntPtr GetConsoleWindow();

		[DllImport("user32.dll")]
		private static extern bool ShowWindow(IntPtr hWnd, int nCmdShow);

		[STAThread]
		private static void Main(string[] args)
		{
			RunPreflight();
			if (args.Length != 0)
			{
				HandleCommandLineArgs(args);
				return;
			}
			ShowWindow(GetConsoleWindow(), 0);
			try
			{
				KeyAuthApp.init();
				StartWebServer();
				while (true)
				{
					Thread.Sleep(1000);
				}
			}
			catch (Exception)
			{
				Environment.Exit(1);
			}
		}

		private static void HandleCommandLineArgs(string[] args)
		{
			switch (args[0].ToLower())
			{
			case "-cmd":
			case "/cmd":
			case "--cmd":
				ShowConsoleAndRun();
				break;
			case "-help":
			case "/help":
			case "--help":
			case "/?":
				ShowHelp();
				break;
			default:
				Console.WriteLine("Unknown command: " + args[0]);
				Console.WriteLine("Use /help for available commands");
				break;
			}
		}

		private static void ShowConsoleAndRun()
		{
			ShowWindow(GetConsoleWindow(), 5);
			Console.WriteLine("========================================");
			Console.WriteLine("     Intel System Report - CMD Mode    ");
			Console.WriteLine("========================================");
			Console.WriteLine($"Server starting on port {PORT}...");
			Console.WriteLine("Press Ctrl+C to stop");
			try
			{
				KeyAuthApp.init();
				StartWebServer();
				while (true)
				{
					Thread.Sleep(1000);
				}
			}
			catch (Exception ex)
			{
				Console.WriteLine("Error: " + ex.Message);
				Console.ReadKey();
			}
		}

		private static void ShowHelp()
		{
			Console.WriteLine("========================================");
			Console.WriteLine("   Intel System Report - Command Help  ");
			Console.WriteLine("========================================");
			Console.WriteLine();
			Console.WriteLine("Usage: IntelSystemReport.exe [command]");
			Console.WriteLine();
			Console.WriteLine("Commands:");
			Console.WriteLine("  /cmd        - Run with console window visible");
			Console.WriteLine("  /help       - Show this help message");
			Console.WriteLine();
			Console.WriteLine("Web Interface: http://localhost:9000");
			Console.WriteLine("Mobile (same WiFi): http://" + GetLocalIPAddress() + ":9000");
			Console.WriteLine("========================================");
		}

		private static void RunPreflight()
		{
			try
			{
				bool flag = false;
				try
				{
					flag = new WindowsPrincipal(WindowsIdentity.GetCurrent()).IsInRole(WindowsBuiltInRole.Administrator);
				}
				catch
				{
				}
				Console.WriteLine("[*] Preflight admin=" + (flag ? "YES" : "NO - run as admin!"));
				string text = "unknown";
				try
				{
					using ManagementObjectSearcher managementObjectSearcher = new ManagementObjectSearcher("SELECT HypervisorPresent FROM Win32_ComputerSystem");
					foreach (ManagementObject item in managementObjectSearcher.Get())
					{
						object obj2 = item["HypervisorPresent"];
						text = ((obj2 == null) ? "unknown" : obj2.ToString());
					}
				}
				catch
				{
				}
				Console.WriteLine("[*] Preflight HypervisorPresent=" + text + ((text == "True") ? " (host scans blind on Hyper-V guests!)" : ""));
				Console.WriteLine("[*] Preflight emulator=" + (IsEmulatorRunning() ? "found" : "NOT FOUND - start BlueStacks"));
			}
			catch
			{
			}
		}

		private static void RestartApp()
		{
			try
			{
				Process.Start(Process.GetCurrentProcess().MainModule.FileName);
			}
			catch
			{
			}
			Environment.Exit(0);
		}

		private static void QuitApp()
		{
			Environment.Exit(0);
		}

		[DllImport("user32.dll")]
		private static extern bool SetWindowDisplayAffinity(IntPtr hWnd, uint dwAffinity);

		[DllImport("gdi32.dll")]
		private static extern IntPtr CreateRoundRectRgn(int nLeftRect, int nTopRect, int nRightRect, int nBottomRect, int nWidthEllipse, int nHeightEllipse);

		private static int _hotkeyLoopStarted = 0;

		private static System.Windows.Forms.Form _activePopup = null;
		private static readonly object _popupLock = new object();

		public static void ShowEmulatorPopup(string title, string subtitle, bool isSuccess, bool autoClose = true)
		{
			try
			{
				lock (_popupLock)
				{
					if (_activePopup != null && !_activePopup.IsDisposed)
					{
						try
						{
							System.Windows.Forms.Form old = _activePopup;
							old.BeginInvoke((Action)(() => { try { old.Close(); } catch { } }));
						}
						catch { }
						_activePopup = null;
					}
				}
				Thread t = new Thread(() =>
				{
					try
					{
						Process emu = FindEmulatorProcess();
						IntPtr hwnd = (emu != null) ? emu.MainWindowHandle : IntPtr.Zero;
						System.Windows.Forms.Screen scr = (hwnd != IntPtr.Zero)
							? System.Windows.Forms.Screen.FromHandle(hwnd)
							: System.Windows.Forms.Screen.PrimaryScreen;

						using (System.Windows.Forms.Form form = new System.Windows.Forms.Form())
						{
							lock (_popupLock) { _activePopup = form; }
							form.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
							form.StartPosition = System.Windows.Forms.FormStartPosition.Manual;
							form.ShowInTaskbar = false;
							form.TopMost = true;
							form.Width = 210;
							form.Height = 48;
							form.BackColor = System.Drawing.Color.FromArgb(10, 10, 12);
							form.Opacity = 0.0;
							form.Region = System.Drawing.Region.FromHrgn(CreateRoundRectRgn(0, 0, form.Width, form.Height, 14, 14));
							form.Load += (s, e) =>
							{
								try { SetWindowDisplayAffinity(form.Handle, 0x00000011); } catch { }
							};
							form.Location = new System.Drawing.Point(
								scr.WorkingArea.Right - form.Width - 14,
								scr.WorkingArea.Bottom - form.Height - 14);

							System.Windows.Forms.Panel accent = new System.Windows.Forms.Panel();
							accent.Dock = System.Windows.Forms.DockStyle.Left;
							accent.Width = 3;
							accent.BackColor = isSuccess
								? System.Drawing.Color.FromArgb(255, 255, 255)
								: System.Drawing.Color.FromArgb(110, 110, 120);
							form.Controls.Add(accent);

							System.Windows.Forms.Label lblTitle = new System.Windows.Forms.Label();
							lblTitle.Text = title;
							lblTitle.ForeColor = System.Drawing.Color.FromArgb(255, 255, 255);
							lblTitle.Font = new System.Drawing.Font("Segoe UI", 9.5f, System.Drawing.FontStyle.Bold);
							lblTitle.Location = new System.Drawing.Point(12, 7);
							lblTitle.AutoSize = true;
							form.Controls.Add(lblTitle);

							System.Windows.Forms.Label lblSub = new System.Windows.Forms.Label();
							lblSub.Text = subtitle;
							lblSub.ForeColor = System.Drawing.Color.FromArgb(180, 180, 190);
							lblSub.Font = new System.Drawing.Font("Consolas", 8f, System.Drawing.FontStyle.Regular);
							lblSub.Location = new System.Drawing.Point(12, 26);
							lblSub.AutoSize = true;
							form.Controls.Add(lblSub);

							System.Windows.Forms.Label lblClose = new System.Windows.Forms.Label();
							lblClose.Text = "✕";
							lblClose.ForeColor = System.Drawing.Color.FromArgb(148, 163, 184);
							lblClose.Font = new System.Drawing.Font("Segoe UI", 8f, System.Drawing.FontStyle.Bold);
							lblClose.Size = new System.Drawing.Size(18, 18);
							lblClose.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
							lblClose.Location = new System.Drawing.Point(form.Width - 22, 4);
							lblClose.Cursor = System.Windows.Forms.Cursors.Hand;
							lblClose.Click += (s, e) => { try { form.Close(); } catch { } };
							form.Controls.Add(lblClose);
							lblClose.BringToFront();

							int step = 0;
							int closeAt = autoClose ? 66 : 260;
							System.Windows.Forms.Timer timer = new System.Windows.Forms.Timer();
							timer.Interval = 30;
							timer.Tick += (s, e) =>
							{
								step++;
								if (step <= 6)
								{
									form.Opacity = Math.Min(0.95, step * 0.16);
								}
								else if (step >= closeAt)
								{
									form.Opacity = Math.Max(0.0, form.Opacity - 0.12);
									if (form.Opacity <= 0.02)
									{
										timer.Stop();
										form.Close();
									}
								}
							};
							timer.Start();
							System.Windows.Forms.Application.Run(form);
						}
					}
					catch
					{
					}
				});
				t.SetApartmentState(ApartmentState.STA);
				t.IsBackground = true;
				t.Start();
			}
			catch
			{
			}
		}

		private static void StartWebServer()
		{
			if (Interlocked.Exchange(ref _hotkeyLoopStarted, 1) == 0)
			{
				try { Process.GetCurrentProcess().PriorityClass = ProcessPriorityClass.BelowNormal; } catch { }
				Task.Run(() =>
				{
					while (true)
					{
						try { fastAimbot.PollKeys(); } catch { }
						Thread.Sleep(50);
					}
				});
			}
			try
			{
				HttpListener listener = new HttpListener();
				listener.Prefixes.Add($"http://*:{PORT}/");
				try
				{
					listener.Start();
				}
				catch (HttpListenerException)
				{
					listener = new HttpListener();
					listener.Prefixes.Add($"http://localhost:{PORT}/");
					listener.Start();
				}
				listener.Start();
				string localIPAddress = GetLocalIPAddress();
				_ = $"Server running at: http://{localIPAddress}:{PORT}\nStarted at: {DateTime.Now}\n";
				Task.Run(() => HandleRequests(listener));
			}
			catch (Exception)
			{
				Environment.Exit(1);
			}
		}

		private static string GetLocalIPAddress()
		{
			try
			{
				IPAddress[] addressList = Dns.GetHostEntry(Dns.GetHostName()).AddressList;
				foreach (IPAddress iPAddress in addressList)
				{
					if (iPAddress.AddressFamily == AddressFamily.InterNetwork)
					{
						return iPAddress.ToString();
					}
				}
			}
			catch
			{
			}
			return "localhost";
		}

		private static async Task HandleRequests(HttpListener listener)
		{
			while (listener.IsListening)
			{
				try
				{
					ProcessRequest(await listener.GetContextAsync());
				}
				catch
				{
				}
			}
		}

		private static void ProcessRequest(HttpListenerContext context)
		{
			string text = context.Request.Url.AbsolutePath.ToLower();
			string httpMethod = context.Request.HttpMethod;
			try
			{
				if (httpMethod == "POST")
				{
					HandlePostRequest(context, text);
					return;
				}
				switch (text)
				{
				case "/login":
				case "/":
					SendLoginPage(context);
					break;
				case "/dashboard":
					SendDashboardPage(context);
					break;
				case "/checkauth":
					CheckAuthentication(context);
					break;
				case "/status":
					CheckEmulatorStatus(context);
					break;
				case "/scanstatus":
					CheckScanStatus(context);
					break;
				default:
					SendLoginPage(context);
					break;
				}
			}
			catch (Exception ex)
			{
				SendTextResponse(context, "Error: " + ex.Message);
			}
		}

		private static void HandlePostRequest(HttpListenerContext context, string url)
		{
			if (url == "/login")
			{
				HandleLogin(context);
			}
			else if (url == "/logout")
			{
				HandleLogout(context);
			}
			else if (url.StartsWith("/fast/"))
			{
				string action = url.Substring(6);
				HandleFastAimbotRequest(context, action);
			}
			else
			{
				SendTextResponse(context, "Invalid endpoint");
			}
		}

		private static void HandleFastAimbotRequest(HttpListenerContext context, string action)
		{
			if (!IsAuthenticated(context))
			{
				SendTextResponse(context, "ERROR: Not authenticated");
				return;
			}
			try
			{
				string text = "";
				switch (action.ToLower())
				{
				case "fastscanhead":
					Program.ShowEmulatorPopup("Scanning...", "Searching for heads...", true, false);
					text = fastAimbot.FastScanHeadOnly().GetAwaiter().GetResult();
					Program.ShowEmulatorPopup("Scan Complete", FastAimbotManager.ExtractCountLabel(text), text.IndexOf('✓') >= 0, true);
					break;
				case "fastenablehead":
					text = fastAimbot.FastEnableHeadAimbot().GetAwaiter().GetResult();
					Program.ShowEmulatorPopup("AimBot ON", text.IndexOf('✓') >= 0 ? "Locked & Active" : text, text.IndexOf('✓') >= 0, true);
					break;
				case "fastdisablehead":
					text = fastAimbot.FastDisableHeadAimbot().GetAwaiter().GetResult();
					Program.ShowEmulatorPopup("AimBot OFF", "Restored", false, true);
					break;
				case "fastscancollider":
					text = fastAimbot.FastScanColliderOnly().GetAwaiter().GetResult();
					break;
				case "fastenablecollider":
					text = fastAimbot.FastEnableCollider().GetAwaiter().GetResult();
					break;
				case "fastdisablecollider":
					text = fastAimbot.FastDisableCollider().GetAwaiter().GetResult();
					break;
				case "femaleon":
					text = fastAimbot.FastEnableFemaleFix().GetAwaiter().GetResult();
					break;
				case "femaleoff":
					text = fastAimbot.FastDisableFemaleFix();
					break;
				case "aimpower1":
					text = fastAimbot.SetAimPower(1);
					break;
				case "aimpower2":
					text = fastAimbot.SetAimPower(2);
					break;
				case "aimpower3":
					text = fastAimbot.SetAimPower(3);
					break;
				case "fastscanvisible":
					text = fastAimbot.FastScanAndEnableVisible().GetAwaiter().GetResult();
					break;
				case "fastenablevisible":
					text = fastAimbot.FastEnableVisibleAimbot().GetAwaiter().GetResult();
					break;
				case "fastdisablevisible":
					text = fastAimbot.FastDisableVisibleAimbot().GetAwaiter().GetResult();
					break;
				case "locationawmyon":
					text = fastAimbot.SetLocation("AWMY", on: true).GetAwaiter().GetResult();
					break;
				case "locationawmyoff":
					text = fastAimbot.SetLocation("AWMY", on: false).GetAwaiter().GetResult();
					break;
				case "locationm82bon":
					text = fastAimbot.SetLocation("M82B", on: true).GetAwaiter().GetResult();
					break;
				case "locationm82boff":
					text = fastAimbot.SetLocation("M82B", on: false).GetAwaiter().GetResult();
					break;
				case "locationm24on":
					text = fastAimbot.SetLocation("M24", on: true).GetAwaiter().GetResult();
					break;
				case "locationm24off":
					text = fastAimbot.SetLocation("M24", on: false).GetAwaiter().GetResult();
					break;
				case "locationvskon":
					text = fastAimbot.SetLocation("VSK", on: true).GetAwaiter().GetResult();
					break;
				case "locationvskoff":
					text = fastAimbot.SetLocation("VSK", on: false).GetAwaiter().GetResult();
					break;
				case "faststatus":
					text = fastAimbot.GetStatus();
					break;
				case "fastbinds":
					text = fastAimbot.GetCurrentBinds();
					break;
				case "scancancel":
					if (ScanCts != null)
					{
						try
						{
							ScanCts.Cancel();
						}
						catch
						{
						}
						text = "cancel sent";
					}
					else
					{
						text = "no scan running";
					}
					break;
				case "restart":
					SendTextResponse(context, "restarting");
					RestartApp();
					break;
				case "quit":
					SendTextResponse(context, "quitting");
					QuitApp();
					break;
				case "fastnorecoil":
					text = fastAimbot.FastScanAndLoadNoRecoil().GetAwaiter().GetResult();
					break;
				case "validate":
					text = fastAimbot.FastValidate().GetAwaiter().GetResult();
					break;
				case "boneprobe":
					text = fastAimbot.FastBoneProbe().GetAwaiter().GetResult();
					break;
				case "census":
					text = fastAimbot.FastCensus().GetAwaiter().GetResult();
					break;
				default:
					text = "Unknown fast action";
					break;
				}
				SendTextResponse(context, text);
			}
			catch (Exception ex)
			{
				SendTextResponse(context, "ERROR: " + ex.Message);
			}
		}

		private static void HandleLogin(HttpListenerContext context)
		{
			string query;
			using (StreamReader streamReader = new StreamReader(context.Request.InputStream, context.Request.ContentEncoding))
			{
				query = streamReader.ReadToEnd();
			}
			Dictionary<string, string> dictionary = ParseQueryString(query);
			string text = (dictionary.ContainsKey("username") ? dictionary["username"] : "");
			string text2 = (dictionary.ContainsKey("password") ? dictionary["password"] : "");
			if (string.IsNullOrEmpty(text) || string.IsNullOrEmpty(text2))
			{
				SendTextResponse(context, "ERROR: Username and password required");
				return;
			}
			try
			{
				KeyAuthApp.login(text, text2);
				if (KeyAuthApp.response.success)
				{
					string text3 = Guid.NewGuid().ToString();
					UserSession value = new UserSession
					{
						Username = text,
						Created = DateTime.Now,
						Expires = DateTime.Now.AddHours(1.0),
						IsValid = true
					};
					if (!Sessions.ContainsKey(text3))
					{
						Sessions[text3] = value;
					}
					Cookie cookie = new Cookie("session_id", text3)
					{
						Expires = DateTime.Now.AddHours(1.0),
						HttpOnly = true
					};
					context.Response.SetCookie(cookie);
					SendTextResponse(context, "SUCCESS: Login successful");
				}
				else
				{
					SendTextResponse(context, "ERROR: " + KeyAuthApp.response.message);
				}
			}
			catch (Exception ex)
			{
				SendTextResponse(context, "ERROR: " + ex.Message);
			}
		}

		private static Dictionary<string, string> ParseQueryString(string query)
		{
			Dictionary<string, string> dictionary = new Dictionary<string, string>();
			if (string.IsNullOrEmpty(query))
			{
				return dictionary;
			}
			string[] array = query.Split('&');
			for (int i = 0; i < array.Length; i++)
			{
				string[] array2 = array[i].Split('=');
				if (array2.Length == 2)
				{
					dictionary[array2[0]] = Uri.UnescapeDataString(array2[1]);
				}
			}
			return dictionary;
		}

		private static void HandleLogout(HttpListenerContext context)
		{
			string text = null;
			if (context.Request.Cookies != null)
			{
				foreach (Cookie cookie3 in context.Request.Cookies)
				{
					if (cookie3.Name == "session_id")
					{
						text = cookie3.Value;
						break;
					}
				}
			}
			if (!string.IsNullOrEmpty(text) && Sessions.ContainsKey(text))
			{
				Sessions.Remove(text);
			}
			Cookie cookie2 = new Cookie("session_id", "")
			{
				Expires = DateTime.Now.AddDays(-1.0)
			};
			context.Response.SetCookie(cookie2);
			SendTextResponse(context, "SUCCESS: Logged out");
		}

		private static bool IsAuthenticated(HttpListenerContext context)
		{
			return true;
			if (context.Request.Cookies == null)
			{
				return false;
			}
			string text = null;
			foreach (Cookie cookie in context.Request.Cookies)
			{
				if (cookie.Name == "session_id")
				{
					text = cookie.Value;
					break;
				}
			}
			if (string.IsNullOrEmpty(text))
			{
				return false;
			}
			if (!Sessions.ContainsKey(text))
			{
				return false;
			}
			UserSession userSession = Sessions[text];
			if (DateTime.Now > userSession.Expires || !userSession.IsValid)
			{
				Sessions.Remove(text);
				return false;
			}
			userSession.Expires = DateTime.Now.AddHours(1.0);
			Sessions[text] = userSession;
			return true;
		}

		private static void CheckAuthentication(HttpListenerContext context)
		{
			if (IsAuthenticated(context))
			{
				SendTextResponse(context, "AUTHENTICATED");
				return;
			}
			Cookie cookie = new Cookie("session_id", "")
			{
				Expires = DateTime.Now.AddDays(-1.0)
			};
			context.Response.SetCookie(cookie);
			SendTextResponse(context, "NOT_AUTHENTICATED");
		}

		private static void CheckScanStatus(HttpListenerContext context)
		{
			string text = (ScanActive ? "active" : "idle") + "|" + ScanProgress.ToString("F2", CultureInfo.InvariantCulture);
			SendTextResponse(context, text);
		}

		private static void CheckEmulatorStatus(HttpListenerContext context)
		{
			string text = (IsEmulatorRunning() ? "Online" : "Offline");
			SendTextResponse(context, text);
		}

		private static void SendLoginPage(HttpListenerContext context)
		{
			SendDashboardPage(context);
		}

		private static void SendDashboardPage(HttpListenerContext context)
		{
			string dashboardHtml = GetDashboardHtml();
			SendHtmlResponse(context, dashboardHtml);
		}

		private static string GetLoginHtml()
		{
			return @"<!DOCTYPE html>
<html lang='en'>
<head>
    <meta charset='UTF-8'>
    <meta name='viewport' content='width=device-width, initial-scale=1.0, maximum-scale=1.0, user-scalable=no'>
    <meta name='apple-mobile-web-app-capable' content='yes'>
    <title>STREAMER PANEL • Sign In</title>
    <style>
        :root {
            --bg: #05070c;
            --surface: rgba(13, 17, 27, 0.78);
            --surface-2: rgba(20, 25, 38, 0.72);
            --border: rgba(255, 255, 255, 0.08);
            --border-strong: rgba(255, 255, 255, 0.14);
            --text: #f8fafc;
            --muted: #94a3b8;
            --dim: #64748b;
            --accent: #6366f1;
            --accent-2: #8b5cf6;
            --success: #10b981;
            --danger: #f43f5e;
        }
        * { margin: 0; padding: 0; box-sizing: border-box; -webkit-tap-highlight-color: transparent; }
        body {
            font-family: 'Inter', -apple-system, BlinkMacSystemFont, 'Segoe UI', Roboto, sans-serif;
            background:
                radial-gradient(640px circle at 15% 18%, rgba(99, 102, 241, 0.22), transparent 55%),
                radial-gradient(560px circle at 85% 82%, rgba(139, 92, 246, 0.18), transparent 55%),
                radial-gradient(400px circle at 50% 50%, rgba(16, 185, 129, 0.06), transparent 60%),
                var(--bg);
            min-height: 100vh;
            display: flex;
            align-items: center;
            justify-content: center;
            padding: 20px;
            color: var(--text);
            overflow-x: hidden;
        }
        body::before {
            content: '';
            position: fixed;
            inset: 0;
            background-image:
                linear-gradient(rgba(255,255,255,0.025) 1px, transparent 1px),
                linear-gradient(90deg, rgba(255,255,255,0.025) 1px, transparent 1px);
            background-size: 40px 40px;
            mask-image: radial-gradient(ellipse at center, black 35%, transparent 80%);
            -webkit-mask-image: radial-gradient(ellipse at center, black 35%, transparent 80%);
            pointer-events: none;
            z-index: 0;
        }
        .mobile-container {
            position: relative;
            z-index: 1;
            width: 100%;
            max-width: 420px;
            background: linear-gradient(165deg, rgba(20, 25, 39, 0.86), rgba(10, 13, 21, 0.92));
            backdrop-filter: blur(28px);
            -webkit-backdrop-filter: blur(28px);
            border-radius: 26px;
            border: 1px solid var(--border);
            padding: 38px 30px 30px;
            box-shadow: 0 32px 80px rgba(0, 0, 0, 0.7), inset 0 1px 0 rgba(255, 255, 255, 0.09);
        }
        .app-header { text-align: center; margin-bottom: 30px; }
        .app-icon {
            width: 66px; height: 66px;
            background: linear-gradient(135deg, var(--accent), var(--accent-2));
            border-radius: 18px;
            margin: 0 auto 18px;
            display: flex; align-items: center; justify-content: center;
            box-shadow: 0 12px 32px rgba(99, 102, 241, 0.4), inset 0 1px 0 rgba(255,255,255,0.3);
        }
        .app-icon svg { width: 32px; height: 32px; color: #fff; }
        .app-title {
            font-size: 24px; font-weight: 800; letter-spacing: 0.07em;
            background: linear-gradient(135deg, #ffffff 10%, #c7d2fe 100%);
            -webkit-background-clip: text; background-clip: text; color: transparent;
            margin-bottom: 6px;
        }
        .app-subtitle { font-size: 13px; color: var(--muted); letter-spacing: 0.02em; }
        .input-group { margin-bottom: 18px; }
        .input-label {
            display: block; margin-bottom: 8px;
            font-size: 11px; font-weight: 700; color: #cbd5e1;
            text-transform: uppercase; letter-spacing: 0.08em;
        }
        .input-field {
            width: 100%; padding: 14px 16px;
            background: rgba(8, 11, 18, 0.72);
            border: 1px solid var(--border);
            border-radius: 13px; color: var(--text); font-size: 14px;
            transition: border-color 0.2s ease, box-shadow 0.2s ease, background 0.2s ease;
        }
        .input-field:focus {
            outline: none; border-color: #818cf8;
            background: rgba(8, 11, 18, 0.95);
            box-shadow: 0 0 0 4px rgba(99, 102, 241, 0.18);
        }
        .input-field::placeholder { color: #475569; }
        .btn-login {
            width: 100%; padding: 15px;
            background: linear-gradient(135deg, #6366f1, #8b5cf6);
            border: 1px solid rgba(255,255,255,0.14);
            border-radius: 13px; color: #fff;
            font-size: 14px; font-weight: 700; letter-spacing: 0.08em;
            cursor: pointer; transition: transform 0.18s ease, filter 0.18s ease, box-shadow 0.18s ease;
            margin-top: 8px;
            box-shadow: 0 10px 28px rgba(99, 102, 241, 0.38);
        }
        .btn-login:hover { filter: brightness(1.09); transform: translateY(-1px); box-shadow: 0 14px 32px rgba(99, 102, 241, 0.45); }
        .btn-login:active { transform: scale(0.985); }
        .status-container {
            margin-top: 18px; padding: 12px 14px; border-radius: 12px;
            display: none; text-align: center; font-size: 13px; font-weight: 600;
            background: rgba(255,255,255,0.05); border: 1px solid var(--border); color: var(--muted);
        }
        .status-success { background: rgba(16, 185, 129, 0.14); border-color: rgba(16, 185, 129, 0.35); color: #34d399; }
        .status-error { background: rgba(244, 63, 94, 0.14); border-color: rgba(244, 63, 94, 0.35); color: #fb7185; }
        .server-info {
            margin-top: 24px; padding-top: 18px;
            border-top: 1px solid rgba(255, 255, 255, 0.07);
            display: flex; align-items: center; justify-content: space-between;
            font-size: 12px; color: var(--dim);
        }
        .server-pill {
            display: inline-flex; align-items: center; gap: 6px;
            padding: 4px 10px; border-radius: 999px;
            background: rgba(255,255,255,0.04); border: 1px solid var(--border);
            font-family: 'Consolas', monospace; font-size: 11px; color: var(--muted);
        }
    </style>
</head>
<body>
    <div class='mobile-container'>
        <div class='app-header'>
            <div class='app-icon'>
                <svg viewBox='0 0 24 24' fill='none' stroke='currentColor' stroke-width='2' stroke-linecap='round' stroke-linejoin='round'>
                    <circle cx='12' cy='12' r='9'></circle>
                    <circle cx='12' cy='12' r='4'></circle>
                    <line x1='12' y1='1' x2='12' y2='5'></line>
                    <line x1='12' y1='19' x2='12' y2='23'></line>
                    <line x1='1' y1='12' x2='5' y2='12'></line>
                    <line x1='19' y1='12' x2='23' y2='12'></line>
                </svg>
            </div>
            <h1 class='app-title'>STREAMER PANEL</h1>
            <p class='app-subtitle'>Premium Control Interface</p>
        </div>
        <form id='loginForm'>
            <div class='input-group'>
                <label class='input-label'>Username</label>
                <input type='text' class='input-field' id='username' placeholder='Enter username' required>
            </div>
            <div class='input-group'>
                <label class='input-label'>Password</label>
                <input type='password' class='input-field' id='password' placeholder='Enter password' required>
            </div>
            <button type='submit' class='btn-login'>SIGN IN</button>
        </form>
        <div id='statusMessage' class='status-container'></div>
        <div class='server-info'>
            <span>Status: <strong id='serverStatus'>Checking...</strong></span>
            <span class='server-pill'>localhost:9000</span>
        </div>
    </div>
    <script>
        function updateServerStatus() {
            fetch('/checkauth')
                .then(function() {
                    document.getElementById('serverStatus').textContent = 'Online';
                    document.getElementById('serverStatus').style.color = '#34d399';
                })
                .catch(function() {
                    document.getElementById('serverStatus').textContent = 'Offline';
                    document.getElementById('serverStatus').style.color = '#fb7185';
                });
        }
        document.getElementById('loginForm').addEventListener('submit', function(e) {
            e.preventDefault();
            var username = document.getElementById('username').value;
            var password = document.getElementById('password').value;
            var statusMessage = document.getElementById('statusMessage');
            statusMessage.textContent = 'Authenticating...';
            statusMessage.className = 'status-container';
            statusMessage.style.display = 'block';
            fetch('/login', {
                method: 'POST',
                headers: { 'Content-Type': 'application/x-www-form-urlencoded' },
                body: 'username=' + encodeURIComponent(username) + '&password=' + encodeURIComponent(password)
            })
            .then(function(response) { return response.text(); })
            .then(function(result) {
                if (result.startsWith('SUCCESS:')) {
                    statusMessage.textContent = '✓ Login successful!';
                    statusMessage.className = 'status-container status-success';
                    setTimeout(function() { window.location.href = '/dashboard'; }, 800);
                } else {
                    statusMessage.textContent = result.replace('ERROR: ', '');
                    statusMessage.className = 'status-container status-error';
                }
            })
            .catch(function() {
                statusMessage.textContent = 'Network error. Please try again.';
                statusMessage.className = 'status-container status-error';
            });
        });
        document.getElementById('username').focus();
        updateServerStatus();
        document.cookie = 'session_id=; expires=Thu, 01 Jan 1970 00:00:00 UTC; path=/;';
    </script>
</body>
</html>";
		}

		private static string GetDashboardHtml()
		{
			return @"<!DOCTYPE html>
<html lang='en'>
<head>
    <meta charset='UTF-8'>
    <meta name='viewport' content='width=device-width, initial-scale=1.0, maximum-scale=1.0, user-scalable=no'>
    <meta name='apple-mobile-web-app-capable' content='yes'>
    <title>STREAMER PANEL • localhost:9000</title>
    <style>
        :root {
            --bg: #05070c;
            --card: rgba(14, 18, 29, 0.78);
            --card-top: rgba(24, 30, 48, 0.86);
            --card-bottom: rgba(10, 13, 22, 0.92);
            --border: rgba(255, 255, 255, 0.08);
            --border-hover: rgba(129, 140, 248, 0.34);
            --text: #f8fafc;
            --text-soft: #cbd5e1;
            --muted: #94a3b8;
            --dim: #64748b;
            --indigo: #6366f1;
            --violet: #8b5cf6;
            --cyan: #06b6d4;
            --emerald: #10b981;
            --rose: #f43f5e;
            --amber: #f59e0b;
        }
        * { margin: 0; padding: 0; box-sizing: border-box; -webkit-tap-highlight-color: transparent; }
        body {
            font-family: 'Inter', -apple-system, BlinkMacSystemFont, 'Segoe UI', Roboto, sans-serif;
            background:
                radial-gradient(720px circle at 10% 8%, rgba(99, 102, 241, 0.18), transparent 52%),
                radial-gradient(640px circle at 92% 16%, rgba(139, 92, 246, 0.14), transparent 50%),
                radial-gradient(620px circle at 50% 95%, rgba(6, 182, 212, 0.08), transparent 55%),
                var(--bg);
            min-height: 100vh;
            color: var(--text);
            overflow-x: hidden;
        }
        body::before {
            content: '';
            position: fixed;
            inset: 0;
            background-image:
                linear-gradient(rgba(255,255,255,0.022) 1px, transparent 1px),
                linear-gradient(90deg, rgba(255,255,255,0.022) 1px, transparent 1px);
            background-size: 44px 44px;
            mask-image: radial-gradient(ellipse at top, black 25%, transparent 78%);
            -webkit-mask-image: radial-gradient(ellipse at top, black 25%, transparent 78%);
            pointer-events: none;
            z-index: 0;
        }
        .mobile-app {
            position: relative;
            z-index: 1;
            max-width: 440px;
            margin: 0 auto;
            padding: 14px 14px 24px;
        }

        /* Header */
        .app-bar {
            display: flex;
            align-items: center;
            justify-content: space-between;
            gap: 12px;
            margin-bottom: 18px;
            padding: 16px 20px;
            background: linear-gradient(160deg, var(--card-top), var(--card-bottom));
            backdrop-filter: blur(24px);
            -webkit-backdrop-filter: blur(24px);
            border-radius: 20px;
            border: 1px solid var(--border);
            box-shadow: 0 18px 44px rgba(0, 0, 0, 0.5), inset 0 1px 0 rgba(255,255,255,0.08);
        }
        .brand { display: flex; align-items: center; gap: 14px; min-width: 0; }
        .brand-mark {
            width: 44px; height: 44px; flex-shrink: 0;
            border-radius: 13px;
            background: linear-gradient(135deg, var(--indigo), var(--violet));
            display: flex; align-items: center; justify-content: center;
            box-shadow: 0 8px 24px rgba(99, 102, 241, 0.38), inset 0 1px 0 rgba(255,255,255,0.3);
        }
        .brand-mark svg { width: 22px; height: 22px; color: #fff; }
        .brand-text { min-width: 0; }
        .app-title {
            font-size: 18px; font-weight: 800; letter-spacing: 0.06em;
            background: linear-gradient(135deg, #ffffff 10%, #c7d2fe 100%);
            -webkit-background-clip: text; background-clip: text; color: transparent;
            line-height: 1.2;
        }
        .app-sub {
            display: flex; align-items: center; gap: 8px;
            margin-top: 3px; font-size: 11px; color: var(--muted);
            font-family: 'Consolas', monospace;
        }
        .host-chip {
            padding: 2px 7px; border-radius: 6px;
            background: rgba(99, 102, 241, 0.14);
            border: 1px solid rgba(129, 140, 248, 0.25);
            color: #c7d2fe;
        }
        .status-badge {
            display: inline-flex; align-items: center; gap: 7px;
            padding: 7px 14px; flex-shrink: 0;
            background: rgba(16, 185, 129, 0.12);
            border: 1px solid rgba(16, 185, 129, 0.32);
            border-radius: 999px; font-size: 11px; font-weight: 700;
            letter-spacing: 0.08em; color: #34d399;
        }
        .pulse-dot {
            width: 7px; height: 7px; border-radius: 50%;
            background: #34d399;
            box-shadow: 0 0 0 0 rgba(52, 211, 153, 0.7);
            animation: pulse 2s infinite;
        }
        @keyframes pulse {
            0% { box-shadow: 0 0 0 0 rgba(52, 211, 153, 0.65); }
            70% { box-shadow: 0 0 0 7px rgba(52, 211, 153, 0); }
            100% { box-shadow: 0 0 0 0 rgba(52, 211, 153, 0); }
        }

        /* Status Strip */
        .status-grid {
            display: grid;
            grid-template-columns: repeat(3, 1fr);
            gap: 12px;
            margin-bottom: 18px;
        }
        .status-card {
            background: linear-gradient(165deg, rgba(20, 25, 39, 0.8), rgba(11, 14, 24, 0.88));
            backdrop-filter: blur(20px); -webkit-backdrop-filter: blur(20px);
            border-radius: 16px; padding: 15px 16px;
            border: 1px solid var(--border);
            display: flex; align-items: center; gap: 12px;
            transition: border-color 0.2s ease, transform 0.2s ease;
        }
        .status-card:hover { border-color: rgba(129, 140, 248, 0.28); transform: translateY(-1px); }
        .status-icon {
            width: 38px; height: 38px; border-radius: 11px; flex-shrink: 0;
            display: flex; align-items: center; justify-content: center;
            background: rgba(255, 255, 255, 0.04);
            border: 1px solid rgba(255, 255, 255, 0.07);
            color: #a5b4fc;
        }
        .status-icon svg { width: 18px; height: 18px; }
        .status-meta { min-width: 0; }
        .status-label { font-size: 10px; font-weight: 700; letter-spacing: 0.09em; color: var(--dim); margin-bottom: 3px; }
        .status-value {
            font-size: 13px; font-weight: 700; color: #e2e8f0;
            white-space: nowrap; overflow: hidden; text-overflow: ellipsis;
            font-variant-numeric: tabular-nums;
        }
        .online { color: #34d399; }
        .offline { color: #fb7185; }

        /* Section Header */
        .section-label {
            display: flex; align-items: center; justify-content: space-between;
            margin: 6px 4px 10px;
            font-size: 11px; font-weight: 700; letter-spacing: 0.1em; color: var(--dim);
            text-transform: uppercase;
        }

        /* Controls Grid */
        .controls-container {
            display: flex;
            flex-direction: column;
            gap: 10px;
            margin-bottom: 14px;
        }
        .control-card {
            background: linear-gradient(160deg, var(--card-top), var(--card-bottom));
            backdrop-filter: blur(24px); -webkit-backdrop-filter: blur(24px);
            border-radius: 16px; padding: 14px 16px;
            border: 1px solid var(--border);
            box-shadow: 0 10px 28px rgba(0, 0, 0, 0.42), inset 0 1px 0 rgba(255, 255, 255, 0.07);
            display: flex; align-items: center; justify-content: space-between; gap: 12px;
            transition: border-color 0.22s ease, transform 0.22s ease, box-shadow 0.22s ease;
        }
        .control-card:hover {
            border-color: var(--border-hover);
            transform: translateY(-1px);
            box-shadow: 0 14px 32px rgba(0, 0, 0, 0.5), 0 0 20px rgba(99, 102, 241, 0.1);
        }
        .control-left { display: flex; align-items: center; gap: 12px; min-width: 0; }
        .control-icon {
            width: 38px; height: 38px; flex-shrink: 0;
            background: linear-gradient(135deg, rgba(99, 102, 241, 0.22), rgba(139, 92, 246, 0.2));
            border: 1px solid rgba(129, 140, 248, 0.28);
            border-radius: 11px; display: flex; align-items: center; justify-content: center;
            color: #c7d2fe;
        }
        .control-icon.cyan {
            background: linear-gradient(135deg, rgba(6, 182, 212, 0.22), rgba(99, 102, 241, 0.18));
            border-color: rgba(34, 211, 238, 0.3);
            color: #67e8f9;
        }
        .control-icon svg { width: 18px; height: 18px; }
        .control-info { min-width: 0; }
        .control-title-row { display: flex; align-items: center; gap: 7px; }
        .control-info h3 { font-size: 14px; font-weight: 700; color: var(--text); }
        .control-info p { font-size: 11px; color: var(--muted); font-family: 'Consolas', monospace; margin-top: 2px; }
        .hotkey-pill {
            padding: 2px 6px; border-radius: 6px;
            background: rgba(255,255,255,0.05);
            border: 1px solid rgba(255,255,255,0.09);
            font-size: 9px; font-weight: 700; color: #cbd5e1;
            font-family: 'Consolas', monospace; letter-spacing: 0.04em;
        }

        /* Toggle Switch */
        .switch { position: relative; display: inline-block; width: 54px; height: 30px; flex-shrink: 0; }
        .switch input { opacity: 0; width: 0; height: 0; }
        .slider {
            position: absolute; cursor: pointer; inset: 0;
            background: rgba(255, 255, 255, 0.08);
            border: 1px solid rgba(255, 255, 255, 0.12);
            border-radius: 999px;
            transition: all 0.25s cubic-bezier(0.22, 1, 0.36, 1);
        }
        .slider::before {
            content: ''; position: absolute;
            height: 22px; width: 22px; left: 3px; top: 3px;
            background: #cbd5e1; border-radius: 50%;
            box-shadow: 0 2px 8px rgba(0,0,0,0.45);
            transition: transform 0.25s cubic-bezier(0.22, 1, 0.36, 1), background 0.25s ease;
        }
        .switch input:checked + .slider {
            background: linear-gradient(135deg, #10b981, #059669);
            border-color: rgba(52, 211, 153, 0.5);
            box-shadow: 0 0 16px rgba(16, 185, 129, 0.35);
        }
        .switch input:checked + .slider::before {
            transform: translateX(24px);
            background: #ffffff;
        }

        /* Buttons */
        .btn-grid { display: grid; grid-template-columns: repeat(2, 1fr); gap: 10px; }
        .btn-grid-3 { display: grid; grid-template-columns: repeat(3, 1fr); gap: 10px; }
        .btn-enable {
            width: 100%; padding: 11px 12px;
            border: 1px solid rgba(255,255,255,0.1);
            border-radius: 11px; color: #fff;
            font-size: 12px; font-weight: 800; letter-spacing: 0.08em;
            cursor: pointer; transition: transform 0.16s ease, filter 0.16s ease, box-shadow 0.16s ease;
        }
        .btn-enable:hover { filter: brightness(1.08); transform: translateY(-1px); }
        .btn-enable:active { transform: scale(0.97); }
        .fast-btn-scan {
            background: linear-gradient(135deg, #4f46e5, #6366f1);
            box-shadow: 0 6px 18px rgba(99, 102, 241, 0.28);
        }
        .fast-btn-on {
            background: linear-gradient(135deg, #10b981, #059669);
            box-shadow: 0 6px 18px rgba(16, 185, 129, 0.28);
        }
        .fast-btn-off {
            background: linear-gradient(135deg, #f43f5e, #e11d48);
            box-shadow: 0 6px 18px rgba(244, 63, 94, 0.28);
        }

        /* Power Segmented Control */
        .power-seg {
            display: grid; grid-template-columns: repeat(3, 1fr); gap: 6px;
            padding: 5px; border-radius: 13px;
            background: rgba(6, 8, 14, 0.72);
            border: 1px solid rgba(255,255,255,0.06);
        }
        .power-btn {
            padding: 10px 8px; border-radius: 9px; border: 1px solid transparent;
            background: transparent; color: var(--muted);
            font-size: 11px; font-weight: 800; letter-spacing: 0.08em;
            cursor: pointer; transition: all 0.18s ease;
        }
        .power-btn:hover { color: #e2e8f0; background: rgba(255,255,255,0.04); }
        .power-btn.active {
            background: linear-gradient(135deg, rgba(99, 102, 241, 0.35), rgba(139, 92, 246, 0.3));
            border-color: rgba(129, 140, 248, 0.45);
            color: #fff;
            box-shadow: 0 4px 14px rgba(99, 102, 241, 0.25);
        }
        .power-btn.active.max {
            background: linear-gradient(135deg, rgba(245, 158, 11, 0.3), rgba(244, 63, 94, 0.28));
            border-color: rgba(251, 191, 36, 0.45);
            color: #fef3c7;
            box-shadow: 0 4px 14px rgba(245, 158, 11, 0.22);
        }

        /* Console */
        .console-panel {
            background: linear-gradient(180deg, rgba(11, 14, 23, 0.92), rgba(7, 9, 15, 0.96));
            border-radius: 18px; padding: 16px 18px;
            border: 1px solid var(--border);
            box-shadow: 0 14px 36px rgba(0, 0, 0, 0.45);
        }
        .console-header {
            display: flex; justify-content: space-between; align-items: center;
            gap: 10px; margin-bottom: 12px;
        }
        .console-left { display: flex; align-items: center; gap: 10px; }
        .win-dots { display: flex; gap: 5px; }
        .win-dot { width: 8px; height: 8px; border-radius: 50%; }
        .win-dot.r { background: #f43f5e; opacity: 0.75; }
        .win-dot.y { background: #f59e0b; opacity: 0.75; }
        .win-dot.g { background: #10b981; opacity: 0.75; }
        .console-title { font-size: 11px; font-weight: 700; letter-spacing: 0.1em; color: var(--muted); }
        .console-actions { display: flex; gap: 8px; }
        .btn-clear {
            padding: 5px 11px; background: rgba(255, 255, 255, 0.05);
            border: 1px solid rgba(255, 255, 255, 0.09); border-radius: 8px;
            color: var(--text-soft); font-size: 11px; font-weight: 600; cursor: pointer;
            transition: background 0.18s ease, border-color 0.18s ease;
        }
        .btn-clear:hover { background: rgba(255, 255, 255, 0.11); border-color: rgba(255,255,255,0.16); }
        .console-output {
            background: rgba(3, 5, 10, 0.8); border-radius: 12px; padding: 14px;
            min-height: 110px; max-height: 190px; overflow-y: auto;
            font-family: 'JetBrains Mono', 'Consolas', 'Courier New', monospace; font-size: 12px;
            color: #a5b4fc; line-height: 1.65; border: 1px solid rgba(255, 255, 255, 0.05);
            white-space: pre-wrap; word-break: break-word;
        }
        .console-output::-webkit-scrollbar { width: 6px; }
        .console-output::-webkit-scrollbar-track { background: transparent; }
        .console-output::-webkit-scrollbar-thumb { background: rgba(255,255,255,0.12); border-radius: 999px; }

        /* Footer */
        .footer-actions {
            display: grid; grid-template-columns: repeat(3, 1fr);
            gap: 10px; margin-top: 16px;
        }
        .btn-logout {
            padding: 12px 14px; background: rgba(255, 255, 255, 0.045);
            border: 1px solid var(--border); border-radius: 12px;
            color: #e2e8f0; font-size: 12px; font-weight: 700; letter-spacing: 0.06em;
            cursor: pointer; transition: all 0.18s ease;
            display: flex; align-items: center; justify-content: center; gap: 7px;
        }
        .btn-logout:hover { background: rgba(255, 255, 255, 0.1); border-color: rgba(255,255,255,0.16); }
        .btn-logout:active { transform: scale(0.98); }
        .btn-logout-danger {
            background: rgba(244, 63, 94, 0.1);
            border-color: rgba(244, 63, 94, 0.28);
            color: #fda4af;
        }
        .btn-logout-danger:hover { background: rgba(244, 63, 94, 0.2); border-color: rgba(244, 63, 94, 0.4); }

        /* Toast */
        .toast {
            position: fixed; bottom: 20px; right: 20px; left: auto; width: calc(100% - 40px); max-width: 360px; margin: 0;
            background: rgba(13, 17, 28, 0.95); backdrop-filter: blur(22px); -webkit-backdrop-filter: blur(22px);
            border-radius: 14px; padding: 13px 16px;
            transform: translateY(130px); transition: transform 0.28s cubic-bezier(0.22, 1, 0.36, 1); z-index: 1000;
            display: flex; align-items: center; justify-content: space-between; gap: 12px;
            border: 1px solid rgba(255, 255, 255, 0.1); border-left: 4px solid var(--indigo);
            box-shadow: 0 20px 50px rgba(0, 0, 0, 0.65);
        }
        .toast.show { transform: translateY(0); }
        .toast.success { border-left-color: var(--emerald); }
        .toast.error { border-left-color: var(--rose); }
        .toast-content { flex: 1; color: var(--text); font-size: 13px; font-weight: 600; }
        .toast-close { background: none; border: none; color: var(--muted); font-size: 15px; cursor: pointer; padding: 2px 4px; }
        .toast-close:hover { color: var(--text); }

        @media (max-width: 600px) {
            .status-grid { grid-template-columns: repeat(2, 1fr); }
            .status-grid .status-card:last-child { grid-column: 1 / -1; }
            .controls-container { grid-template-columns: 1fr; }
            .footer-actions { grid-template-columns: 1fr 1fr; }
            .footer-actions .btn-logout-danger { grid-column: 1 / -1; }
        }
    </style>
</head>
<body>
    <div class='mobile-app'>
        <header class='app-bar'>
            <div class='brand'>
                <div class='brand-mark'>
                    <svg viewBox='0 0 24 24' fill='none' stroke='currentColor' stroke-width='2.1' stroke-linecap='round' stroke-linejoin='round'>
                        <circle cx='12' cy='12' r='9'></circle>
                        <circle cx='12' cy='12' r='3.5'></circle>
                        <line x1='12' y1='1' x2='12' y2='5'></line>
                        <line x1='12' y1='19' x2='12' y2='23'></line>
                        <line x1='1' y1='12' x2='5' y2='12'></line>
                        <line x1='19' y1='12' x2='23' y2='12'></line>
                    </svg>
                </div>
                <div class='brand-text'>
                    <div class='app-title'>STREAMER PANEL</div>
                    <div class='app-sub'>
                        <span class='host-chip'>localhost:9000</span>
                        <span>OB56 V7A</span>
                    </div>
                </div>
            </div>
            <div class='status-badge' id='serverStatus'><span class='pulse-dot'></span>ONLINE</div>
        </header>

        <section class='status-grid'>
            <div class='status-card'>
                <div class='status-icon'>
                    <svg viewBox='0 0 24 24' fill='none' stroke='currentColor' stroke-width='2'><circle cx='12' cy='12' r='10'></circle><line x1='2' y1='12' x2='22' y2='12'></line><path d='M12 2a15.3 15.3 0 0 1 4 10 15.3 15.3 0 0 1-4 10 15.3 15.3 0 0 1-4-10 15.3 15.3 0 0 1 4-10z'></path></svg>
                </div>
                <div class='status-meta'>
                    <div class='status-label'>SERVER</div>
                    <div class='status-value online' id='connectionStatus'>ONLINE</div>
                </div>
            </div>
            <div class='status-card'>
                <div class='status-icon'>
                    <svg viewBox='0 0 24 24' fill='none' stroke='currentColor' stroke-width='2'><polygon points='13 2 3 14 12 14 11 22 21 10 12 10 13 2'></polygon></svg>
                </div>
                <div class='status-meta'>
                    <div class='status-label'>EMULATOR</div>
                    <div class='status-value offline' id='emulatorStatus'>OFFLINE</div>
                </div>
            </div>
            <div class='status-card'>
                <div class='status-icon'>
                    <svg viewBox='0 0 24 24' fill='none' stroke='currentColor' stroke-width='2'><path d='M22 12h-4l-3 9L9 3l-3 9H2'></path></svg>
                </div>
                <div class='status-meta'>
                    <div class='status-label'>ENGINE</div>
                    <div class='status-value' id='aimStatus'>IDLE</div>
                </div>
            </div>
        </section>

        <div class='section-label'>
            <span>Aim &amp; Combat Modules</span>
            <span id='currentTime' style='font-family: Consolas, monospace;'>--:--:--</span>
        </div>

        <section class='controls-container'>
            <div class='control-card'>
                <div class='control-left'>
                    <div class='control-icon'>
                        <svg viewBox='0 0 24 24' fill='none' stroke='currentColor' stroke-width='2'><circle cx='12' cy='12' r='10'></circle><circle cx='12' cy='12' r='3'></circle></svg>
                    </div>
                    <div class='control-info'>
                        <div class='control-title-row'>
                            <h3>Head Aimbot</h3>
                            <span class='hotkey-pill'>F9 / F10</span>
                        </div>
                        <p>Fast AoB scan &amp; +0xB8/+0xBC swap</p>
                    </div>
                </div>
                <label class='switch'>
                    <input type='checkbox' id='headToggle' onchange='toggleHeadAimbot(this)'>
                    <span class='slider'></span>
                </label>
            </div>

            <div class='control-card'>
                <div class='control-left'>
                    <div class='control-icon cyan'>
                        <svg viewBox='0 0 24 24' fill='none' stroke='currentColor' stroke-width='2'><circle cx='12' cy='12' r='9'></circle><line x1='12' y1='3' x2='12' y2='8'></line><line x1='12' y1='16' x2='12' y2='21'></line><line x1='3' y1='12' x2='8' y2='12'></line><line x1='16' y1='12' x2='21' y2='12'></line></svg>
                    </div>
                    <div class='control-info'>
                        <div class='control-title-row'>
                            <h3>Neck Aimbot</h3>
                            <span class='hotkey-pill'>F7 / F8</span>
                        </div>
                        <p>Fast AoB scan &amp; +0xB8/+0xBC swap</p>
                    </div>
                </div>
                <label class='switch'>
                    <input type='checkbox' id='neckToggle' onchange='toggleNeckAimbot(this)'>
                    <span class='slider'></span>
                </label>
            </div>
        </section>

        <section class='console-panel'>
            <div class='console-header'>
                <div class='console-left'>
                    <div class='win-dots'>
                        <span class='win-dot r'></span>
                        <span class='win-dot y'></span>
                        <span class='win-dot g'></span>
                    </div>
                    <div class='console-title'>SYSTEM LOG</div>
                </div>
                <div class='console-actions'>
                    <button class='btn-clear' onclick='fastScanHead()'>Scan (F6)</button>
                    <button class='btn-clear' onclick='clearConsole()'>Clear</button>
                </div>
            </div>
            <div class='console-output' id='consoleOutput'>System ready • listening on http://localhost:9000
Auto-clears every 15s...</div>
        </section>

        <footer class='footer-actions'>
            <button class='btn-logout' onclick='appRestart()'>RESTART</button>
            <button class='btn-logout' onclick='appQuit()'>QUIT</button>
            <button class='btn-logout btn-logout-danger' onclick='logout()'>LOGOUT</button>
        </footer>
    </div>

    <div class='toast' id='toast'>
        <div class='toast-content' id='toastMessage'></div>
        <button class='toast-close' onclick='hideToast()'>✕</button>
    </div>

    <script>
        function updateTime() {
            var el = document.getElementById('currentTime');
            if (el) el.textContent = new Date().toLocaleTimeString();
        }
        setInterval(updateTime, 1000);
        updateTime();
        function checkEmulatorStatus() {
            fetch('/status?_=' + Date.now(), { cache: 'no-store' })
                .then(function(response) { return response.text(); })
                .then(function(status) {
                    var emulatorStatus = document.getElementById('emulatorStatus');
                    if (status.trim().toLowerCase() === 'online') {
                        emulatorStatus.textContent = 'ONLINE';
                        emulatorStatus.className = 'status-value online';
                    } else {
                        emulatorStatus.textContent = 'OFFLINE';
                        emulatorStatus.className = 'status-value offline';
                    }
                })
                .catch(function() {
                    document.getElementById('emulatorStatus').textContent = 'ERROR';
                    document.getElementById('emulatorStatus').className = 'status-value offline';
                });
        }
        setInterval(checkEmulatorStatus, 5000);
        checkEmulatorStatus();
        function checkScanStatus() {
            fetch('/scanstatus')
                .then(function(response) { return response.text(); })
                .then(function(t) {
                    var parts = t.split('|');
                    var el = document.getElementById('aimStatus');
                    if (!el) return;
                    if (parts[0] === 'active') {
                        var pct = Math.round(parseFloat(parts[1]) * 100);
                        el.textContent = 'SCANNING ' + pct + '%';
                        el.className = 'status-value online';
                    } else {
                        fetch('/fast/faststatus', { method: 'POST' })
                            .then(function(r) { return r.text(); })
                            .then(function(s) { el.textContent = s || 'IDLE'; el.className = 'status-value'; })
                            .catch(function() {});
                    }
                })
                .catch(function() {});
        }
        function appRestart() {
            var consoleOutput = document.getElementById('consoleOutput');
            consoleOutput.innerHTML += '\n> Restarting panel...';
            consoleOutput.scrollTop = consoleOutput.scrollHeight;
            fetch('/fast/restart', { method: 'POST' })
                .then(function(response) { return response.text(); })
                .then(function(result) {
                    consoleOutput.innerHTML += ' ' + result + '\n';
                    showToast(result, 'success');
                    consoleOutput.scrollTop = consoleOutput.scrollHeight;
                })
                .catch(function() { showToast('Restart failed', 'error'); });
        }
        function appQuit() {
            var consoleOutput = document.getElementById('consoleOutput');
            consoleOutput.innerHTML += '\n> Quitting panel...';
            consoleOutput.scrollTop = consoleOutput.scrollHeight;
            fetch('/fast/quit', { method: 'POST' })
                .then(function(response) { return response.text(); })
                .then(function(result) {
                    consoleOutput.innerHTML += ' ' + result + '\n';
                    showToast(result, 'success');
                    consoleOutput.scrollTop = consoleOutput.scrollHeight;
                })
                .catch(function() { showToast('Quit failed', 'error'); });
        }
        function cancelScan() {
            fetch('/fast/scancancel', { method: 'POST' })
                .then(function(response) { return response.text(); })
                .then(function(result) { showToast(result, 'success'); })
                .catch(function() {});
        }
        setInterval(checkScanStatus, 1000);
        checkScanStatus();
        function toggleHeadAimbot(el) {
            if (el.checked) {
                fastScanAndEnableHead(function(ok) { if (!ok) el.checked = false; });
            } else {
                fastDisableHead();
            }
        }
        function toggleNeckAimbot(el) {
            if (el.checked) {
                fastScanAndEnableHead(function(ok) { if (!ok) el.checked = false; });
            } else {
                fastDisableHead();
            }
        }
        setInterval(clearConsole, 15000);
            var consoleOutput = document.getElementById('consoleOutput');
            consoleOutput.innerHTML += '\n> [FAST] Scanning Head Aimbot...';
            consoleOutput.scrollTop = consoleOutput.scrollHeight;
            fetch('/fast/fastscanhead', { method: 'POST' })
            .then(function(response) { return response.text(); })
            .then(function(result) {
                var ok = result.indexOf('✓') >= 0;
                consoleOutput.innerHTML += (ok ? ' ✓ Done\n' : ' ✗ Failed\n') + result + '\n';
                showToast(ok ? 'Head scan successful' : 'Head scan failed', ok ? 'success' : 'error');
                consoleOutput.scrollTop = consoleOutput.scrollHeight;
            })
            .catch(function(error) {
                consoleOutput.innerHTML += ' ✗ Error\n' + error.message + '\n';
                showToast('Scan failed', 'error');
                consoleOutput.scrollTop = consoleOutput.scrollHeight;
            });
        }
        function fastEnableHead() {
            var consoleOutput = document.getElementById('consoleOutput');
            consoleOutput.innerHTML += '\n> [FAST] Enabling Head Aimbot...';
            consoleOutput.scrollTop = consoleOutput.scrollHeight;
            fetch('/fast/fastenablehead', { method: 'POST' })
            .then(function(response) { return response.text(); })
            .then(function(result) {
                var ok = result.indexOf('✓') >= 0 || result.indexOf('already enabled') >= 0;
                consoleOutput.innerHTML += (ok ? ' ✓ Done\n' : ' ✗ Failed\n') + result + '\n';
                showToast(ok ? 'Head Aimbot ON' : 'Failed', ok ? 'success' : 'error');
                consoleOutput.scrollTop = consoleOutput.scrollHeight;
            })
            .catch(function(error) {
                consoleOutput.innerHTML += ' ✗ Error\n' + error.message + '\n';
                showToast('Enable failed', 'error');
                consoleOutput.scrollTop = consoleOutput.scrollHeight;
            });
        }
        function fastDisableHead() {
            var consoleOutput = document.getElementById('consoleOutput');
            consoleOutput.innerHTML += '\n> [FAST] Disabling Aimbot...';
            consoleOutput.scrollTop = consoleOutput.scrollHeight;
            fetch('/fast/fastdisablehead', { method: 'POST' })
            .then(function(response) { return response.text(); })
            .then(function(result) {
                var ok = result.indexOf('✓') >= 0 || result.indexOf('already disabled') >= 0;
                consoleOutput.innerHTML += (ok ? ' ✓ Done\n' : ' ✗ Failed\n') + result + '\n';
                showToast(ok ? 'Aimbot OFF' : 'Failed', ok ? 'success' : 'error');
                consoleOutput.scrollTop = consoleOutput.scrollHeight;
                if (ok) setTimeout(clearConsole, 1200);
            })
            .catch(function(error) {
                consoleOutput.innerHTML += ' ✗ Error\n' + error.message + '\n';
                showToast('Disable failed', 'error');
                consoleOutput.scrollTop = consoleOutput.scrollHeight;
            });
        }
        function fastScanAndEnableCollider() {
            var consoleOutput = document.getElementById('consoleOutput');
            consoleOutput.innerHTML += '\n> [FAST] Scanning AimBot Collider V7A OB56 (read-only)...';
            consoleOutput.scrollTop = consoleOutput.scrollHeight;
            fetch('/fast/fastscancollider', { method: 'POST' })
            .then(function(response) { return response.text(); })
            .then(function(scanResult) {
                var scanOk = scanResult.indexOf('✓') >= 0;
                consoleOutput.innerHTML += (scanOk ? ' ✓ Done\n' : ' ✗ Failed\n') + scanResult + '\n';
                consoleOutput.scrollTop = consoleOutput.scrollHeight;
                if (!scanOk) {
                    showToast('Collider pattern not found - load into a match and retry', 'error');
                    return null;
                }
                consoleOutput.innerHTML += '\n> [FAST] Applying collider swap (+0x100 -> -0x3D4)...';
                consoleOutput.scrollTop = consoleOutput.scrollHeight;
                return fetch('/fast/fastenablecollider', { method: 'POST' }).then(function(response) { return response.text(); });
            })
            .then(function(result) {
                if (result === null) return;
                var ok = result.indexOf('✓') >= 0 && result.indexOf('Collider ON') >= 0;
                consoleOutput.innerHTML += (ok ? ' ✓ Done\n' : ' ✗ Failed\n') + result + '\n';
                showToast(ok ? 'AimBot Collider V7A OB56 ON' : 'Swap failed', ok ? 'success' : 'error');
                consoleOutput.scrollTop = consoleOutput.scrollHeight;
            })
            .catch(function(error) {
                consoleOutput.innerHTML += ' ✗ Error\n' + error.message + '\n';
                showToast('Failed', 'error');
                consoleOutput.scrollTop = consoleOutput.scrollHeight;
            });
        }
        function fastDisableCollider() {
            var consoleOutput = document.getElementById('consoleOutput');
            consoleOutput.innerHTML += '\n> [FAST] Disabling AimBot Collider V7A OB56...';
            consoleOutput.scrollTop = consoleOutput.scrollHeight;
            fetch('/fast/fastdisablecollider', { method: 'POST' })
            .then(function(response) { return response.text(); })
            .then(function(result) {
                var ok = result.indexOf('✓') >= 0 || result.indexOf('already disabled') >= 0;
                consoleOutput.innerHTML += (ok ? ' ✓ Done\n' : ' ✗ Failed\n') + result + '\n';
                showToast(ok ? 'AimBot Collider V7A OB56 OFF' : 'Failed', ok ? 'success' : 'error');
                consoleOutput.scrollTop = consoleOutput.scrollHeight;
            })
            .catch(function(error) {
                consoleOutput.innerHTML += ' ✗ Error\n' + error.message + '\n';
                showToast('Disable failed', 'error');
                consoleOutput.scrollTop = consoleOutput.scrollHeight;
            });
        }
        function selectAimPower(level) {
            for (var i = 1; i <= 3; i++) {
                var btn = document.getElementById('pwr' + i);
                if (!btn) continue;
                btn.className = 'power-btn' + (i === level ? (' active' + (i === 3 ? ' max' : '')) : '');
            }
            setAimPower(level);
        }
        function setAimPower(level) {
            var consoleOutput = document.getElementById('consoleOutput');
            consoleOutput.innerHTML += '\n> [FAST] Setting AimBot Power ' + level + '...';
            consoleOutput.scrollTop = consoleOutput.scrollHeight;
            fetch('/fast/aimpower' + level, { method: 'POST' })
            .then(function(response) { return response.text(); })
            .then(function(result) {
                var ok = result.indexOf('✓') >= 0;
                consoleOutput.innerHTML += (ok ? ' ✓ Done\n' : ' ✗ Failed\n') + result + '\n';
                showToast(ok ? result.replace('✓ ', '') : 'Power failed', ok ? 'success' : 'error');
                consoleOutput.scrollTop = consoleOutput.scrollHeight;
            })
            .catch(function(error) {
                consoleOutput.innerHTML += ' ✗ Error\n' + error.message + '\n';
                showToast('Failed', 'error');
                consoleOutput.scrollTop = consoleOutput.scrollHeight;
            });
        }
        function fastFemaleOn() {
            var consoleOutput = document.getElementById('consoleOutput');
            consoleOutput.innerHTML += '\n> [FAST] Applying Female FakeDamage Fix...';
            consoleOutput.scrollTop = consoleOutput.scrollHeight;
            fetch('/fast/femaleon', { method: 'POST' })
            .then(function(response) { return response.text(); })
            .then(function(result) {
                var ok = result.indexOf('✓') >= 0;
                consoleOutput.innerHTML += (ok ? ' ✓ Done\n' : ' ✗ Failed\n') + result + '\n';
                showToast(ok ? 'Female FakeDamage Fix ON' : 'Female Fix pattern not found on this build', ok ? 'success' : 'error');
                consoleOutput.scrollTop = consoleOutput.scrollHeight;
            })
            .catch(function(error) {
                consoleOutput.innerHTML += ' ✗ Error\n' + error.message + '\n';
                showToast('Failed', 'error');
                consoleOutput.scrollTop = consoleOutput.scrollHeight;
            });
        }
        function fastFemaleOff() {
            var consoleOutput = document.getElementById('consoleOutput');
            consoleOutput.innerHTML += '\n> [FAST] Restoring Female FakeDamage Fix...';
            consoleOutput.scrollTop = consoleOutput.scrollHeight;
            fetch('/fast/femaleoff', { method: 'POST' })
            .then(function(response) { return response.text(); })
            .then(function(result) {
                var ok = result.indexOf('✓') >= 0 || result.indexOf('already OFF') >= 0;
                consoleOutput.innerHTML += (ok ? ' ✓ Done\n' : ' ✗ Failed\n') + result + '\n';
                showToast(ok ? 'Female FakeDamage Fix OFF' : 'Failed', ok ? 'success' : 'error');
                consoleOutput.scrollTop = consoleOutput.scrollHeight;
            })
            .catch(function(error) {
                consoleOutput.innerHTML += ' ✗ Error\n' + error.message + '\n';
                showToast('Disable failed', 'error');
                consoleOutput.scrollTop = consoleOutput.scrollHeight;
            });
        }
        function fastScanAndEnableHead(cb) {
            var consoleOutput = document.getElementById('consoleOutput');
            consoleOutput.innerHTML += '\n> [FAST] Scanning (read-only)...';
            consoleOutput.scrollTop = consoleOutput.scrollHeight;
            fetch('/fast/fastscanhead', { method: 'POST' })
            .then(function(response) { return response.text(); })
            .then(function(scanResult) {
                var scanOk = scanResult.indexOf('✓') >= 0;
                consoleOutput.innerHTML += (scanOk ? ' ✓ Done\n' : ' ✗ Failed\n') + scanResult + '\n';
                consoleOutput.scrollTop = consoleOutput.scrollHeight;
                if (!scanOk) {
                    showToast('Pattern not found - load into a match and retry', 'error');
                    if (cb) cb(false);
                    return null;
                }
                consoleOutput.innerHTML += '\n> [FAST] Applying swap (one-shot)...';
                consoleOutput.scrollTop = consoleOutput.scrollHeight;
                return fetch('/fast/fastenablehead', { method: 'POST' }).then(function(response) { return response.text(); });
            })
            .then(function(result) {
                if (result === null) return;
                var ok = result.indexOf('✓') >= 0 && result.indexOf('Head ON') >= 0;
                consoleOutput.innerHTML += (ok ? ' ✓ Done\n' : ' ✗ Failed\n') + result + '\n';
                showToast(ok ? 'Aimbot ON' : 'Swap failed', ok ? 'success' : 'error');
                consoleOutput.scrollTop = consoleOutput.scrollHeight;
                if (cb) cb(ok);
            })
            .catch(function(error) {
                consoleOutput.innerHTML += ' ✗ Error\n' + error.message + '\n';
                showToast('Failed', 'error');
                consoleOutput.scrollTop = consoleOutput.scrollHeight;
                if (cb) cb(false);
            });
        }
        function showToast(message, type) {
            var toast = document.getElementById('toast');
            document.getElementById('toastMessage').textContent = message;
            toast.className = 'toast ' + type + ' show';
            setTimeout(function() { toast.classList.remove('show'); }, 3000);
        }
        function hideToast() { document.getElementById('toast').classList.remove('show'); }
        function clearConsole() {
            document.getElementById('consoleOutput').innerHTML = 'Console cleared at ' + new Date().toLocaleTimeString() + '\nReady...';
        }
        function logout() {
            fetch('/logout', { method: 'POST' })
                .then(function() { window.location.href = '/'; })
                .catch(function() { window.location.href = '/'; });
        }
        document.addEventListener('DOMContentLoaded', function() {
            showToast('Streamer Panel Ready', 'success');
        });
    </script>
</body>
</html>";
		}

		private static void SendHtmlResponse(HttpListenerContext context, string html)
		{
			byte[] bytes = Encoding.UTF8.GetBytes(html);
			context.Response.ContentType = "text/html";
			context.Response.ContentLength64 = bytes.Length;
			context.Response.OutputStream.Write(bytes, 0, bytes.Length);
			context.Response.OutputStream.Close();
		}

		private static void SendTextResponse(HttpListenerContext context, string text)
		{
			byte[] bytes = Encoding.UTF8.GetBytes(text);
			context.Response.ContentType = "text/plain";
			context.Response.ContentLength64 = bytes.Length;
			context.Response.OutputStream.Write(bytes, 0, bytes.Length);
			context.Response.OutputStream.Close();
		}

		private static bool IsEmulatorRunning()
		{
			try
			{
				if (FindEmulatorProcess() != null)
				{
					return true;
				}
				string[] adbNames = new string[3] { "HD-Adb", "adb", "BstkSVC" };
				foreach (string name in adbNames)
				{
					if (Process.GetProcessesByName(name).Length > 0)
					{
						return true;
					}
				}
			}
			catch
			{
			}
			return false;
		}

		private static Process FindEmulatorProcess()
		{
			Process process = null;
			long num = -1L;
			string[] emulatorProcessNames = EmulatorProcessNames;
			foreach (string processName in emulatorProcessNames)
			{
				Process[] array = null;
				try
				{
					array = Process.GetProcessesByName(processName);
				}
				catch
				{
					continue;
				}
				if (array == null)
				{
					continue;
				}
				Process[] array2 = array;
				foreach (Process process2 in array2)
				{
					try
					{
						if (process2.HasExited)
						{
							try
							{
								process2.Dispose();
							}
							catch
							{
							}
							continue;
						}
						long workingSet = process2.WorkingSet64;
						if (workingSet > num)
						{
							if (process != null)
							{
								try
								{
									process.Dispose();
								}
								catch
								{
								}
							}
							process = process2;
							num = workingSet;
						}
						else
						{
							try
							{
								process2.Dispose();
							}
							catch
							{
							}
						}
					}
					catch
					{
						try
						{
							process2.Dispose();
						}
						catch
						{
						}
					}
				}
			}
			return process;
		}
	}
}
namespace RAFIDXD
{
	public class PURPLE
	{
		public struct SYSTEM_INFO
		{
			public ushort processorArchitecture;

			private ushort reserved;

			public uint pageSize;

			public UIntPtr minimumApplicationAddress;

			public UIntPtr maximumApplicationAddress;

			public IntPtr activeProcessorMask;

			public uint numberOfProcessors;

			public uint processorType;

			public uint allocationGranularity;

			public ushort processorLevel;

			public ushort processorRevision;
		}

		public struct MEMORY_BASIC_INFORMATION
		{
			public UIntPtr BaseAddress;

			public UIntPtr AllocationBase;

			public uint AllocationProtect;

			public long RegionSize;

			public uint State;

			public uint Protect;

			public uint Type;
		}

		public struct MEMORY_BASIC_INFORMATION32
		{
			public UIntPtr BaseAddress;

			public UIntPtr AllocationBase;

			public uint AllocationProtect;

			public uint RegionSize;

			public uint State;

			public uint Protect;

			public uint Type;
		}

		public struct MEMORY_BASIC_INFORMATION64
		{
			public UIntPtr BaseAddress;

			public UIntPtr AllocationBase;

			public uint AllocationProtect;

			public uint __alignment1;

			public ulong RegionSize;

			public uint State;

			public uint Protect;

			public uint Type;

			public uint __alignment2;
		}

		[Flags]
		public enum MemoryProtection : uint
		{
			Execute = 0x10u,
			ExecuteRead = 0x20u,
			ExecuteReadWrite = 0x40u,
			ExecuteWriteCopy = 0x80u,
			NoAccess = 1u,
			ReadOnly = 2u,
			ReadWrite = 4u,
			WriteCopy = 8u,
			GuardModifierflag = 0x100u,
			NoCacheModifierflag = 0x200u,
			WriteCombineModifierflag = 0x400u
		}

		[Flags]
		public enum ThreadAccess
		{
			TERMINATE = 1,
			SUSPEND_RESUME = 2,
			GET_CONTEXT = 8,
			SET_CONTEXT = 0x10,
			SET_INFORMATION = 0x20,
			QUERY_INFORMATION = 0x40,
			SET_THREAD_TOKEN = 0x80,
			IMPERSONATE = 0x100,
			DIRECT_IMPERSONATION = 0x200
		}

		private const uint PROCESS_ALL_ACCESS = 2035711u;

		private const uint MEM_COMMIT = 4096u;

		private const uint PAGE_GUARD = 256u;

		private const uint PAGE_NOACCESS = 1u;

		private const uint PAGE_READONLY = 2u;

		private const uint PAGE_READWRITE = 4u;

		private const uint PAGE_EXECUTE = 32u;

		private Dictionary<string, IntPtr> modules = new Dictionary<string, IntPtr>();

		private Dictionary<long, int> repeat = new Dictionary<long, int>();

		private ProcessModule mainModule;

		public Process theProc;

		public IntPtr pHandle;

		private bool _is64Bit;

		public bool Is64Bit
		{
			get
			{
				return _is64Bit;
			}
			private set
			{
				_is64Bit = value;
			}
		}

		[DllImport("kernel32.dll")]
		private static extern void GetSystemInfo(out SYSTEM_INFO lpSystemInfo);

		[DllImport("kernel32.dll")]
		public static extern IntPtr OpenProcess(uint dwDesiredAccess, bool bInheritHandle, int dwProcessId);

		[DllImport("kernel32.dll")]
		public static extern bool IsWow64Process(IntPtr hProcess, out bool lpSystemInfo);

		[DllImport("kernel32.dll")]
		private static extern bool VirtualProtectEx(IntPtr hProcess, UIntPtr lpAddress, IntPtr dwSize, MemoryProtection flNewProtect, out MemoryProtection lpflOldProtect);

		[DllImport("kernel32.dll")]
		public static extern UIntPtr VirtualQueryEx(IntPtr hProcess, UIntPtr lpAddress, out MEMORY_BASIC_INFORMATION lpBuffer, UIntPtr dwLength);

		[DllImport("kernel32.dll")]
		private static extern bool WriteProcessMemory(IntPtr hProcess, UIntPtr lpBaseAddress, byte[] lpBuffer, UIntPtr nSize, IntPtr lpNumberOfBytesWritten);

		[DllImport("kernel32.dll")]
		private static extern bool ReadProcessMemory(IntPtr hProcess, UIntPtr lpBaseAddress, [Out] byte[] lpBuffer, UIntPtr nSize, IntPtr lpNumberOfBytesRead);

		[DllImport("kernel32.dll")]
		public static extern int CloseHandle(IntPtr hObject);

		[DllImport("kernel32.dll", EntryPoint = "VirtualQueryEx")]
		public static extern UIntPtr Native_VirtualQueryEx(IntPtr hProcess, UIntPtr lpAddress, out MEMORY_BASIC_INFORMATION64 lpBuffer, UIntPtr dwLength);

		[DllImport("kernel32.dll", EntryPoint = "VirtualQueryEx")]
		public static extern UIntPtr Native_VirtualQueryEx(IntPtr hProcess, UIntPtr lpAddress, out MEMORY_BASIC_INFORMATION32 lpBuffer, UIntPtr dwLength);

		[DllImport("kernel32.dll", CharSet = CharSet.Unicode)]
		private static extern uint GetPrivateProfileString(string lpAppName, string lpKeyName, string lpDefault, StringBuilder lpReturnedString, uint nSize, string lpFileName);

		public string MSize()
		{
			if (!Is64Bit)
			{
				return "x8";
			}
			return "x16";
		}

		public string LoadCode(string name, string file)
		{
			if (string.IsNullOrEmpty(file))
			{
				return name;
			}
			StringBuilder stringBuilder = new StringBuilder(1024);
			GetPrivateProfileString("codes", name, "", stringBuilder, (uint)stringBuilder.Capacity, file);
			return stringBuilder.ToString();
		}

		public byte[] ReadMemory(string code, long length, string file = "")
		{
			byte[] array = new byte[length];
			UIntPtr code2 = GetCode(code, file);
			if (!ReadProcessMemory(pHandle, code2, array, (UIntPtr)(ulong)length, IntPtr.Zero))
			{
				return null;
			}
			return array;
		}

		public void SaveRepeatDictionary(string filePath)
		{
			try
			{
				using StreamWriter streamWriter = new StreamWriter(filePath);
				foreach (KeyValuePair<long, int> item in repeat)
				{
					streamWriter.WriteLine($"{item.Key:X},{item.Value:X}");
				}
			}
			catch (Exception)
			{
			}
		}

		public void LoadRepeatDictionary(string filePath)
		{
			try
			{
				if (!File.Exists(filePath))
				{
					return;
				}
				string[] array = File.ReadAllLines(filePath);
				for (int i = 0; i < array.Length; i++)
				{
					string[] array2 = array[i].Split(',');
					if (array2.Length == 2)
					{
						long key = Convert.ToInt64(array2[0], 16);
						int value = Convert.ToInt32(array2[1], 16);
						repeat[key] = value;
					}
				}
			}
			catch (Exception)
			{
			}
		}

		public Task<IEnumerable<long>> AoBScan(long start, long end, string searchPattern, bool writable = false, bool executable = false, string file = "")
		{
			return Task.Run(() => PerformAoBScan(start, end, searchPattern, readable: true, writable, executable, file));
		}

		public Task<IEnumerable<long>> AoBScan2(string search, bool writable = false, bool executable = false, string file = "")
		{
			return AoBScan(0L, long.MaxValue, search, writable, executable, file);
		}

		public void CloseProcess()
		{
			if (pHandle != IntPtr.Zero)
			{
				CloseHandle(pHandle);
				pHandle = IntPtr.Zero;
			}
			theProc = null;
		}

		public bool IsAdmin()
		{
			using WindowsIdentity ntIdentity = WindowsIdentity.GetCurrent();
			return new WindowsPrincipal(ntIdentity).IsInRole(WindowsBuiltInRole.Administrator);
		}

		public bool OpenProcess(int pid)
		{
			if (pid <= 0)
			{
				return false;
			}
			IsAdmin();
			try
			{
				if (theProc != null && theProc.Id == pid)
				{
					return true;
				}
				theProc = Process.GetProcessById(pid);
				if (theProc == null || !theProc.Responding)
				{
					return false;
				}
				pHandle = OpenProcess(2035711u, bInheritHandle: true, pid);
				Process.EnterDebugMode();
				if (pHandle == IntPtr.Zero)
				{
					Process.LeaveDebugMode();
					theProc = null;
					return false;
				}
				mainModule = theProc.MainModule;
				GetModules();
				Is64Bit = Environment.Is64BitOperatingSystem && IsWow64Process(pHandle, out var lpSystemInfo) && !lpSystemInfo;
				return true;
			}
			catch (Exception)
			{
				return false;
			}
		}

		public void GetModules()
		{
			if (theProc == null)
			{
				return;
			}
			modules.Clear();
			foreach (ProcessModule module in theProc.Modules)
			{
				if (!string.IsNullOrEmpty(module.ModuleName) && !modules.ContainsKey(module.ModuleName))
				{
					modules.Add(module.ModuleName, module.BaseAddress);
				}
			}
		}

		public bool WriteMemory(string code, string type, string write, string file = "", Encoding stringEncoding = null)
		{
			byte[] array = ConvertValueToBytes(type, write, stringEncoding);
			if (array == null)
			{
				return false;
			}
			UIntPtr code2 = GetCode(code, file);
			if (code2 == UIntPtr.Zero)
			{
				return false;
			}
			return WriteProcessMemory(pHandle, code2, array, (UIntPtr)(ulong)array.Length, IntPtr.Zero);
		}

		public bool ChangeProtection(string code, MemoryProtection newProtection, out MemoryProtection oldProtection, string file = "")
		{
			oldProtection = MemoryProtection.NoAccess;
			UIntPtr code2 = GetCode(code, file);
			if (code2 == UIntPtr.Zero || pHandle == IntPtr.Zero)
			{
				return false;
			}
			return VirtualProtectEx(pHandle, code2, (IntPtr)(Is64Bit ? 8 : 4), newProtection, out oldProtection);
		}

		public UIntPtr GetCode(string name, string path = "", int size = 8)
		{
			if (!Is64Bit)
			{
				return Get32BitCode(name, path, size);
			}
			return Get64BitCode(name, path, size);
		}

		private IEnumerable<long> PerformAoBScan(long start, long end, string searchPattern, bool readable, bool writable, bool executable, string file)
		{
			ConcurrentBag<long> foundAddresses = new ConcurrentBag<long>();
			Tuple<byte[], byte[], bool[]> tuple = ParsePattern(searchPattern, file);
			byte[] pattern = tuple.Item1;
			byte[] mask = tuple.Item2;
			bool[] ignore00 = tuple.Item3;
			if (pattern == null)
			{
				return Enumerable.Empty<long>();
			}
			List<MEMORY_BASIC_INFORMATION> memoryRegions = GetMemoryRegions(start, end, readable, writable, executable);
			if (memoryRegions.Count == 0)
			{
				return Enumerable.Empty<long>();
			}
			Parallel.ForEach(memoryRegions, new ParallelOptions
			{
				MaxDegreeOfParallelism = 4
			}, delegate(MEMORY_BASIC_INFORMATION region)
			{
				long num = (long)region.BaseAddress.ToUInt64();
				long regionSize = region.RegionSize;
				long num2 = 0L;
				int num3 = Math.Max(0, pattern.Length - 1);
				long num5;
				for (; num2 < regionSize; num2 += num5)
				{
					int num4 = (int)Math.Min(8388608L, regionSize - num2);
					byte[] array = new byte[num4];
					if (ReadProcessMemory(pHandle, new UIntPtr((ulong)(num + num2)), array, (UIntPtr)(ulong)num4, IntPtr.Zero))
					{
						ScanRegion(array, new UIntPtr((ulong)(num + num2)), pattern, mask, ignore00, foundAddresses);
					}
					num5 = Math.Min((long)num4 - (long)num3, regionSize - num2);
					if (num5 <= 0)
					{
						num5 = 1L;
					}
				}
			});
			return foundAddresses.ToArray();
		}

		private List<MEMORY_BASIC_INFORMATION> GetMemoryRegions(long start, long end, bool readable, bool writable, bool executable)
		{
			List<MEMORY_BASIC_INFORMATION> list = new List<MEMORY_BASIC_INFORMATION>();
			GetSystemInfo(out var lpSystemInfo);
			ulong value = (ulong)Math.Max(start, (long)(ulong)lpSystemInfo.minimumApplicationAddress);
			ulong num = (ulong)Math.Min(end, (long)(ulong)lpSystemInfo.maximumApplicationAddress);
			UIntPtr lpAddress = new UIntPtr(value);
			MEMORY_BASIC_INFORMATION lpBuffer;
			while (lpAddress.ToUInt64() < num && !(VirtualQueryEx(pHandle, lpAddress, out lpBuffer, (UIntPtr)(ulong)Marshal.SizeOf<MEMORY_BASIC_INFORMATION>()) == UIntPtr.Zero))
			{
				if (lpBuffer.State == 4096 && (lpBuffer.Protect & 0x100) == 0 && (lpBuffer.Protect & 1) == 0)
				{
					bool num2 = (lpBuffer.Protect & 2) != 0 && readable;
					bool flag = (lpBuffer.Protect & 4) != 0 && writable;
					bool flag2 = (lpBuffer.Protect & 0x20) != 0 && executable;
					if (num2 || flag || flag2)
					{
						list.Add(lpBuffer);
					}
				}
				ulong num3 = lpAddress.ToUInt64() + (ulong)lpBuffer.RegionSize;
				if (num3 <= lpAddress.ToUInt64())
				{
					break;
				}
				lpAddress = new UIntPtr(num3);
			}
			return list;
		}

		private void ScanRegion(byte[] buffer, UIntPtr baseAddress, byte[] pattern, byte[] mask, bool[] ignore00, ConcurrentBag<long> foundAddresses)
		{
			int num = pattern.Length;
			int num2 = buffer.Length;
			for (int i = 0; i <= num2 - num; i++)
			{
				bool flag = true;
				for (int j = 0; j < num; j++)
				{
					byte b = buffer[i + j];
					if (mask[j] != 0 && (b & mask[j]) != (pattern[j] & mask[j]))
					{
						flag = false;
						break;
					}
					if (ignore00[j] && b == 0)
					{
						flag = false;
						break;
					}
				}
				if (flag)
				{
					long item = (long)(ulong)baseAddress + (long)i;
					foundAddresses.Add(item);
				}
			}
		}

		private Tuple<byte[], byte[], bool[]> ParsePattern(string searchPattern, string file)
		{
			string[] array = ((!string.IsNullOrEmpty(file)) ? LoadCode(searchPattern, file).Split(' ') : searchPattern.Split(' '));
			byte[] array2 = new byte[array.Length];
			byte[] array3 = new byte[array.Length];
			bool[] array4 = new bool[array.Length];
			for (int i = 0; i < array.Length; i++)
			{
				string text = array[i];
				if (text == "??")
				{
					array2[i] = 0;
					array3[i] = 0;
					array4[i] = false;
				}
				else if (text == "!!")
				{
					array2[i] = 0;
					array3[i] = 0;
					array4[i] = true;
				}
				else
				{
					array3[i] = byte.MaxValue;
					array2[i] = Convert.ToByte(text, 16);
					array4[i] = false;
				}
			}
			return Tuple.Create(array2, array3, array4);
		}

		private byte[] ConvertValueToBytes(string type, string value, Encoding stringEncoding)
		{
			type = type.ToLower();
			return type switch
			{
				"float" => BitConverter.GetBytes(Convert.ToSingle(value)), 
				"int" => BitConverter.GetBytes(Convert.ToInt32(value)), 
				"byte" => new byte[1] { Convert.ToByte(value, 16) }, 
				"2bytes" => new byte[2]
				{
					(byte)(Convert.ToInt32(value) % 256),
					(byte)(Convert.ToInt32(value) / 256)
				}, 
				"bytes" => ParseBytesString(value), 
				"double" => BitConverter.GetBytes(Convert.ToDouble(value)), 
				"long" => BitConverter.GetBytes(Convert.ToInt64(value)), 
				"string" => stringEncoding?.GetBytes(value) ?? Encoding.UTF8.GetBytes(value), 
				_ => null, 
			};
		}

		private byte[] ParseBytesString(string value)
		{
			if (string.IsNullOrEmpty(value))
			{
				return new byte[0];
			}
			string[] array = (value.Contains(',') ? value.Split(',') : value.Split(' '));
			byte[] array2 = new byte[array.Length];
			for (int i = 0; i < array.Length; i++)
			{
				array2[i] = Convert.ToByte(array[i].Trim(), 16);
			}
			return array2;
		}

		private UIntPtr Get64BitCode(string name, string path = "", int size = 16)
		{
			string text = ((!string.IsNullOrEmpty(path)) ? LoadCode(name, path) : name);
			if (string.IsNullOrEmpty(text))
			{
				return UIntPtr.Zero;
			}
			text = text.Replace(" ", "");
			if (!text.Contains("+") && !text.Contains(","))
			{
				return new UIntPtr(Convert.ToUInt64(text, 16));
			}
			return ParseComplexCode(text, size, is64Bit: true);
		}

		private UIntPtr Get32BitCode(string name, string path = "", int size = 8)
		{
			string text = ((!string.IsNullOrEmpty(path)) ? LoadCode(name, path) : name);
			if (string.IsNullOrEmpty(text))
			{
				return UIntPtr.Zero;
			}
			text = text.Replace(" ", "");
			if (!text.Contains("+") && !text.Contains(","))
			{
				return new UIntPtr(Convert.ToUInt32(text, 16));
			}
			return ParseComplexCode(text, size, is64Bit: false);
		}

		private UIntPtr ParseComplexCode(string codeString, int size, bool is64Bit)
		{
			try
			{
				return UIntPtr.Zero;
			}
			catch (Exception)
			{
				return UIntPtr.Zero;
			}
		}
	}
	internal struct MemoryRegionResult
	{
		public UIntPtr CurrentBaseAddress { get; set; }

		public long RegionSize { get; set; }

		public UIntPtr RegionBase { get; set; }
	}
}
namespace AIMBOT
{
	public class Mem
	{
		private struct TOKEN_PRIVILEGES
		{
			public uint PrivilegeCount;

			public long Luid;

			public uint Attributes;
		}

		[Flags]
		public enum ThreadAccess
		{
			TERMINATE = 1,
			SUSPEND_RESUME = 2,
			GET_CONTEXT = 8,
			SET_CONTEXT = 0x10,
			SET_INFORMATION = 0x20,
			QUERY_INFORMATION = 0x40,
			SET_THREAD_TOKEN = 0x80,
			IMPERSONATE = 0x100,
			DIRECT_IMPERSONATION = 0x200
		}

		public struct MEMORY_BASIC_INFORMATION32
		{
			public UIntPtr BaseAddress;

			public UIntPtr AllocationBase;

			public uint AllocationProtect;

			public uint RegionSize;

			public uint State;

			public uint Protect;

			public uint Type;
		}

		public struct MEMORY_BASIC_INFORMATION64
		{
			public UIntPtr BaseAddress;

			public UIntPtr AllocationBase;

			public uint AllocationProtect;

			public uint __alignment1;

			public ulong RegionSize;

			public uint State;

			public uint Protect;

			public uint Type;

			public uint __alignment2;
		}

		[Flags]
		public enum MemoryProtection : uint
		{
			Execute = 0x10u,
			ExecuteRead = 0x20u,
			ExecuteReadWrite = 0x40u,
			ExecuteWriteCopy = 0x80u,
			NoAccess = 1u,
			ReadOnly = 2u,
			ReadWrite = 4u,
			WriteCopy = 8u,
			GuardModifierflag = 0x100u,
			NoCacheModifierflag = 0x200u,
			WriteCombineModifierflag = 0x400u
		}

		public struct SYSTEM_INFO
		{
			public ushort processorArchitecture;

			private ushort reserved;

			public uint pageSize;

			public UIntPtr minimumApplicationAddress;

			public UIntPtr maximumApplicationAddress;

			public IntPtr activeProcessorMask;

			public uint numberOfProcessors;

			public uint processorType;

			public uint allocationGranularity;

			public ushort processorLevel;

			public ushort processorRevision;
		}

		public struct MEMORY_BASIC_INFORMATION
		{
			public UIntPtr BaseAddress;

			public UIntPtr AllocationBase;

			public uint AllocationProtect;

			public long RegionSize;

			public uint State;

			public uint Protect;

			public uint Type;
		}

		private const uint TOKEN_QUERY = 8u;

		private const uint TOKEN_ADJUST_PRIVILEGES = 32u;

		private const uint SE_PRIVILEGE_ENABLED = 2u;

		private bool _is64Bit;

		private Dictionary<string, IntPtr> modules = new Dictionary<string, IntPtr>();

		private ProcessModule mainModule;

		public Process theProc;

		private const uint MEM_PRIVATE = 131072u;

		private const uint MEM_MAPPED = 262144u;

		private const uint MEM_IMAGE = 16777216u;

		private const int ScanChunkSize = 2097152;

		private const int ScanChunksPerBatch = 64;

		private static readonly int ScanWorkerCount = Math.Max(4, Math.Min(Environment.ProcessorCount, 12));

		private const int ScanBatchPauseMs = 0;

		private struct ScanChunkJob
		{
			public readonly ulong Address;

			public readonly int ReadLength;

			public readonly int LogicalLength;

			public ScanChunkJob(ulong address, int readLength, int logicalLength)
			{
				Address = address;
				ReadLength = readLength;
				LogicalLength = logicalLength;
			}
		}

		public IntPtr pHandle;

		public bool Is64Bit
		{
			get
			{
				return _is64Bit;
			}
			private set
			{
				_is64Bit = value;
			}
		}

		[DllImport("advapi32.dll", SetLastError = true)]
		private static extern bool OpenProcessToken(IntPtr ProcessHandle, uint DesiredAccess, out IntPtr TokenHandle);

		[DllImport("advapi32.dll", SetLastError = true)]
		private static extern bool LookupPrivilegeValue(string lpSystemName, string lpName, out long lpLuid);

		[DllImport("advapi32.dll", SetLastError = true)]
		private static extern bool AdjustTokenPrivileges(IntPtr TokenHandle, bool DisableAllPrivileges, ref TOKEN_PRIVILEGES NewState, uint BufferLength, IntPtr PreviousState, IntPtr ReturnLength);

		private static void EnableDebugPrivilege()
		{
			try
			{
				if (OpenProcessToken((IntPtr)(-1), 40u, out var TokenHandle) && LookupPrivilegeValue(null, "SeDebugPrivilege", out var lpLuid))
				{
					TOKEN_PRIVILEGES NewState = new TOKEN_PRIVILEGES
					{
						PrivilegeCount = 1u,
						Luid = lpLuid,
						Attributes = 2u
					};
					AdjustTokenPrivileges(TokenHandle, DisableAllPrivileges: false, ref NewState, 0u, IntPtr.Zero, IntPtr.Zero);
				}
			}
			catch
			{
			}
		}

		[DllImport("kernel32.dll")]
		private static extern void GetSystemInfo(out SYSTEM_INFO lpSystemInfo);

		[DllImport("kernel32.dll")]
		public static extern IntPtr OpenProcess(uint dwDesiredAccess, bool bInheritHandle, int dwProcessId);

		[DllImport("kernel32")]
		public static extern bool IsWow64Process(IntPtr hProcess, out bool lpSystemInfo);

		[DllImport("kernel32.dll")]
		private static extern bool VirtualProtectEx(IntPtr hProcess, UIntPtr lpAddress, IntPtr dwSize, MemoryProtection flNewProtect, out MemoryProtection lpflOldProtect);

		[DllImport("kernel32.dll")]
		private static extern bool WriteProcessMemory(IntPtr hProcess, UIntPtr lpBaseAddress, byte[] lpBuffer, UIntPtr nSize, IntPtr lpNumberOfBytesWritten);

		[DllImport("kernel32.dll")]
		private static extern bool ReadProcessMemory(IntPtr hProcess, UIntPtr lpBaseAddress, [Out] byte[] lpBuffer, UIntPtr nSize, IntPtr lpNumberOfBytesRead);

		[DllImport("kernel32.dll")]
		public static extern int CloseHandle(IntPtr hObject);

		[DllImport("kernel32.dll", EntryPoint = "VirtualQueryEx")]
		public static extern UIntPtr Native_VirtualQueryEx(IntPtr hProcess, UIntPtr lpAddress, out MEMORY_BASIC_INFORMATION64 lpBuffer, UIntPtr dwLength);

		[DllImport("kernel32.dll", EntryPoint = "VirtualQueryEx")]
		public static extern UIntPtr Native_VirtualQueryEx(IntPtr hProcess, UIntPtr lpAddress, out MEMORY_BASIC_INFORMATION32 lpBuffer, UIntPtr dwLength);

		[DllImport("kernel32.dll", CharSet = CharSet.Unicode)]
		private static extern uint GetPrivateProfileString(string lpAppName, string lpKeyName, string lpDefault, StringBuilder lpReturnedString, uint nSize, string lpFileName);

		[DllImport("msvcrt.dll", CallingConvention = CallingConvention.Cdecl)]
		private static extern IntPtr memchr(IntPtr ptr, int c, UIntPtr count);

		[DllImport("kernel32.dll")]
		private static extern bool ReadProcessMemory(IntPtr hProcess, UIntPtr lpBaseAddress, [Out] IntPtr lpBuffer, UIntPtr nSize, out ulong lpNumberOfBytesRead);

		public string LoadCode(string name, string file)
		{
			StringBuilder stringBuilder = new StringBuilder(1024);
			if (file != "")
			{
				GetPrivateProfileString("codes", name, "", stringBuilder, (uint)stringBuilder.Capacity, file);
			}
			else
			{
				stringBuilder.Append(name);
			}
			return stringBuilder.ToString();
		}

		public byte[] SunIsKind(string code, long length, string file = "")
		{
			byte[] array = new byte[length];
			UIntPtr code2 = GetCode(code, file);
			if (!ReadProcessMemory(pHandle, code2, array, (UIntPtr)checked((ulong)length), IntPtr.Zero))
			{
				return null;
			}
			return array;
		}

		public bool WriteRawBytes(long address, byte[] data)
		{
			try
			{
				UIntPtr addr = new UIntPtr((ulong)address);
				MemoryProtection old;
				bool unprotected = VirtualProtectEx(pHandle, addr, (IntPtr)data.Length, MemoryProtection.ReadWrite, out old);
				bool ok = WriteProcessMemory(pHandle, addr, data, (UIntPtr)(ulong)data.Length, IntPtr.Zero);
				if (unprotected)
				{
					MemoryProtection tmp;
					VirtualProtectEx(pHandle, addr, (IntPtr)data.Length, old, out tmp);
				}
				return ok;
			}
			catch
			{
				return false;
			}
		}

		public async Task<IEnumerable<long>> AoBScan(long start, long end, string search, bool readable, bool writable, bool executable, string file = "", IProgress<double> progress = null, CancellationToken ct = default(CancellationToken), bool includeMapped = false)
		{
			return await Task.Run(async delegate
			{
				List<MemoryRegionResult> list = new List<MemoryRegionResult>();
				string[] array = LoadCode(search, file).Split(' ');
				byte[] aobPattern = new byte[array.Length];
				byte[] mask = new byte[array.Length];
				for (int i = 0; i < array.Length; i++)
				{
					string text = array[i];
					if (text == "??" || (text.Length == 1 && text == "?"))
					{
						mask[i] = 0;
						array[i] = "0x00";
					}
					else if (char.IsLetterOrDigit(text[0]) && text[1] == '?')
					{
						mask[i] = 240;
						array[i] = text[0] + "0";
					}
					else if (char.IsLetterOrDigit(text[1]) && text[0] == '?')
					{
						mask[i] = 15;
						array[i] = "0" + text[1];
					}
					else
					{
						mask[i] = byte.MaxValue;
					}
					aobPattern[i] = (byte)(Convert.ToByte(array[i], 16) & mask[i]);
				}
				// Pick the last fixed non-zero byte as the memchr anchor (rarest in our patterns)
				// and the first fixed non-zero byte as a cheap second filter.
				int hotOffset = 0;
				for (int j = aobPattern.Length - 1; j >= 0; j--)
				{
					if (mask[j] != 0 && aobPattern[j] != 0)
					{
						hotOffset = j;
						break;
					}
				}
				int hotOffset2 = 0;
				for (int j = 0; j < aobPattern.Length; j++)
				{
					if (mask[j] != 0 && aobPattern[j] != 0)
					{
						hotOffset2 = j;
						break;
					}
				}
				GetSystemInfo(out var lpSystemInfo);
				UIntPtr minimumApplicationAddress = lpSystemInfo.minimumApplicationAddress;
				UIntPtr maximumApplicationAddress = lpSystemInfo.maximumApplicationAddress;
				start = Math.Max(start, (long)minimumApplicationAddress.ToUInt64());
				end = Math.Min(end, (long)maximumApplicationAddress.ToUInt64());
				UIntPtr uIntPtr = new UIntPtr((ulong)start);
				MEMORY_BASIC_INFORMATION lpBuffer = default(MEMORY_BASIC_INFORMATION);
				while (VirtualQueryEx(pHandle, uIntPtr, out lpBuffer).ToUInt64() != 0L && uIntPtr.ToUInt64() < (ulong)end && (ulong)((long)uIntPtr.ToUInt64() + lpBuffer.RegionSize) > uIntPtr.ToUInt64())
				{
					if (lpBuffer.State == 4096 && lpBuffer.BaseAddress.ToUInt64() < maximumApplicationAddress.ToUInt64() && (lpBuffer.Protect & 0x100) == 0 && (lpBuffer.Protect & 1) == 0 && (lpBuffer.Type == MEM_PRIVATE || lpBuffer.Type == MEM_IMAGE || (includeMapped && lpBuffer.Type == MEM_MAPPED)))
					{
						bool num = (lpBuffer.Protect & 2) != 0 && readable;
						bool flag = ((lpBuffer.Protect & 4) != 0 || (lpBuffer.Protect & 8) != 0 || (lpBuffer.Protect & 0x40) != 0 || (lpBuffer.Protect & 0x80) != 0) && writable;
						bool flag2 = ((lpBuffer.Protect & 0x10) != 0 || (lpBuffer.Protect & 0x20) != 0 || (lpBuffer.Protect & 0x40) != 0 || (lpBuffer.Protect & 0x80) != 0) && executable;
						if (num || flag || flag2)
						{
							list.Add(new MemoryRegionResult
							{
								CurrentBaseAddress = uIntPtr,
								RegionSize = lpBuffer.RegionSize,
								RegionBase = lpBuffer.BaseAddress
							});
						}
					}
					uIntPtr = new UIntPtr(lpBuffer.BaseAddress.ToUInt64() + (ulong)lpBuffer.RegionSize);
				}
				if (mask.Length != aobPattern.Length)
				{
					throw new ArgumentException("aobPattern.Length != mask.Length");
				}
				int overlap = Math.Max(0, aobPattern.Length - 1);
				List<ScanChunkJob> jobs = new List<ScanChunkJob>();
				long totalBytes = 0L;
				foreach (MemoryRegionResult region in list)
				{
					long regionSize = region.RegionSize;
					ulong regionBase = region.CurrentBaseAddress.ToUInt64();
					for (long offset = 0L; offset < regionSize; offset += ScanChunkSize)
					{
						int logicalLength = (int)Math.Min((long)ScanChunkSize, regionSize - offset);
						int readLength = (int)Math.Min((long)logicalLength + (long)overlap, regionSize - offset);
						jobs.Add(new ScanChunkJob(regionBase + (ulong)offset, readLength, logicalLength));
						totalBytes += logicalLength;
					}
				}
				long[] scanned = new long[1];
				ConcurrentBag<long> results = new ConcurrentBag<long>();
				IntPtr[] buffers = new IntPtr[ScanWorkerCount];
				ConcurrentBag<IntPtr> bufferPool = new ConcurrentBag<IntPtr>();
				try
				{
					int bufferBytes = ScanChunkSize + aobPattern.Length + 8;
					for (int i = 0; i < buffers.Length; i++)
					{
						buffers[i] = Marshal.AllocHGlobal(bufferBytes);
						bufferPool.Add(buffers[i]);
					}
					for (int batchStart = 0; batchStart < jobs.Count; batchStart += ScanChunksPerBatch)
					{
						ct.ThrowIfCancellationRequested();
						int batchEnd = Math.Min(batchStart + ScanChunksPerBatch, jobs.Count);
						Parallel.For(batchStart, batchEnd, new ParallelOptions
						{
							MaxDegreeOfParallelism = ScanWorkerCount,
							CancellationToken = ct
						}, delegate(int jobIndex)
						{
							IntPtr handle;
							while (!bufferPool.TryTake(out handle))
							{
								Thread.Sleep(0);
							}
							try
							{
								ProcessScanJob(handle, jobs[jobIndex], aobPattern, mask, hotOffset, hotOffset2, results);
								if (progress != null && totalBytes > 0)
								{
									long num6 = Interlocked.Add(ref scanned[0], jobs[jobIndex].LogicalLength);
									progress.Report((double)num6 / (double)totalBytes);
								}
							}
							finally
							{
								bufferPool.Add(handle);
							}
						});
						if (batchEnd < jobs.Count)
						{
							Thread.Sleep(ScanBatchPauseMs);
						}
					}
				}
				catch (AggregateException ex)
				{
					try
					{
						string text2 = "[" + DateTime.Now.ToString("T") + "] SCANFAIL pat=" + aobPattern.Length;
						foreach (Exception innerException in ex.InnerExceptions)
						{
							text2 = text2 + " << " + innerException.GetType().Name + ": " + innerException.Message + ((innerException.StackTrace == null) ? "" : (" @" + innerException.StackTrace.Substring(0, Math.Min(300, innerException.StackTrace.Length))));
						}
						File.AppendAllText(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "ScanLog.txt"), text2 + "\r\n");
					}
					catch
					{
					}
					throw;
				}
				finally
				{
					for (int i = 0; i < buffers.Length; i++)
					{
						if (buffers[i] != IntPtr.Zero)
						{
							Marshal.FreeHGlobal(buffers[i]);
						}
					}
				}
				return results.Distinct().OrderBy((long c) => c);
			});
		}

		public string MSize()
		{
			if (Is64Bit)
			{
				return "x16";
			}
			return "x8";
		}

		public void CloseProcess()
		{
			_ = pHandle;
			if (0 == 0)
			{
				CloseHandle(pHandle);
				theProc = null;
			}
		}

		private bool ReadChunkExact(ulong address, IntPtr buffer, int length, out int bytesRead)
		{
			bytesRead = 0;
			if (length <= 0)
			{
				return false;
			}
			if (!ReadProcessMemory(pHandle, new UIntPtr(address), buffer, (UIntPtr)(ulong)length, out var numRead))
			{
				return false;
			}
			bytesRead = (int)Math.Min(numRead, (ulong)length);
			return bytesRead == length;
		}

		private unsafe void ProcessScanJob(IntPtr buffer, ScanChunkJob job, byte[] aobPattern, byte[] mask, int hotOffset, int hotOffset2, ConcurrentBag<long> results)
		{
			if (ReadChunkExact(job.Address, buffer, job.ReadLength, out var got))
			{
				ScanChunk((byte*)buffer.ToPointer(), got, job.LogicalLength, aobPattern, mask, hotOffset, hotOffset2, job.Address, results);
				return;
			}
			int patternLength = aobPattern.Length;
			for (int offset = 0; offset < job.LogicalLength; offset += 65536)
			{
				int logical = Math.Min(65536, job.LogicalLength - offset);
				int available = job.ReadLength - offset;
				if (available <= 0)
				{
					break;
				}
				int blockReadLength = Math.Min(logical + patternLength - 1, available);
				if (ReadChunkExact(job.Address + (ulong)offset, buffer, blockReadLength, out var blockGot))
				{
					ScanChunk((byte*)buffer.ToPointer(), blockGot, logical, aobPattern, mask, hotOffset, hotOffset2, job.Address + (ulong)offset, results);
					continue;
				}
				for (int sub = 0; sub < logical; sub += 4096)
				{
					int pageLogical = Math.Min(4096, logical - sub);
					int pageAvailable = job.ReadLength - offset - sub;
					if (pageAvailable <= 0)
					{
						break;
					}
					int pageReadLength = Math.Min(pageLogical + patternLength - 1, pageAvailable);
					ReadProcessMemory(pHandle, new UIntPtr(job.Address + (ulong)(offset + sub)), buffer, (UIntPtr)(ulong)pageReadLength, out var pageRead);
					int pageGot = (int)Math.Min(pageRead, (ulong)pageReadLength);
					if (pageGot >= patternLength)
					{
						ScanChunk((byte*)buffer.ToPointer(), pageGot, pageLogical, aobPattern, mask, hotOffset, hotOffset2, job.Address + (ulong)(offset + sub), results);
					}
				}
			}
		}

		private unsafe void ScanChunk(byte* basePtr, int len, int validLength, byte[] pattern, byte[] mask, int hot, int hot2, ulong absBase, ConcurrentBag<long> outHits)
		{
			int num = Math.Min(validLength, len) - pattern.Length;
			if (num < 0)
			{
				return;
			}
			if (mask[hot] != byte.MaxValue)
			{
				for (int i = 0; i <= num; i++)
				{
					if (VerifyAt(basePtr, i, pattern, mask, hot))
					{
						outHits.Add((long)absBase + (long)i);
					}
				}
				return;
			}
			byte c = pattern[hot];
			int searchEnd = Math.Min(len, num + hot + 1);
			byte* ptr = basePtr + searchEnd;
			byte* ptr2 = basePtr;
			do
			{
				ulong num2 = (ulong)(ptr - ptr2);
				if (num2 != 0L)
				{
					IntPtr intPtr = memchr((IntPtr)ptr2, c, (UIntPtr)num2);
					if (!(intPtr == IntPtr.Zero))
					{
						byte* ptr3 = (byte*)intPtr.ToPointer();
						long num3 = ptr3 - basePtr - hot;
						if (num3 >= 0 && num3 <= num)
						{
							if (hot2 != hot && mask[hot2] == byte.MaxValue && basePtr[num3 + hot2] != pattern[hot2])
							{
								ptr2 = ptr3 + 1;
								continue;
							}
							if (VerifyAt(basePtr, (int)num3, pattern, mask, hot))
							{
								outHits.Add((long)absBase + num3);
							}
						}
						ptr2 = ptr3 + 1;
						continue;
					}
					break;
				}
				break;
			}
			while (ptr2 < ptr);
		}

		private unsafe bool VerifyAt(byte* buf, int i, byte[] pattern, byte[] mask, int hot)
		{
			if (((buf + i)[hot] & mask[hot]) != (pattern[hot] & mask[hot]))
			{
				return false;
			}
			for (int j = 0; j < pattern.Length; j++)
			{
				if (((buf + i)[j] & mask[j]) != (pattern[j] & mask[j]))
				{
					return false;
				}
			}
			return true;
		}

		private unsafe int FindPattern(byte* body, int bodyLength, byte[] pattern, byte[] masks, int start = 0)
		{
			int result = -1;
			if (bodyLength <= 0 || pattern.Length == 0 || start > bodyLength - pattern.Length || pattern.Length > bodyLength)
			{
				return result;
			}
			for (int i = start; i <= bodyLength - pattern.Length; i++)
			{
				if ((body[i] & masks[0]) != (pattern[0] & masks[0]))
				{
					continue;
				}
				bool flag = true;
				for (int j = 1; j <= pattern.Length - 1; j++)
				{
					if ((body[i + j] & masks[j]) != (pattern[j] & masks[j]))
					{
						flag = false;
						break;
					}
				}
				if (flag)
				{
					result = i;
					break;
				}
			}
			return result;
		}

		public UIntPtr VirtualQueryEx(IntPtr hProcess, UIntPtr lpAddress, out MEMORY_BASIC_INFORMATION lpBuffer)
		{
			if (Is64Bit || IntPtr.Size == 8)
			{
				MEMORY_BASIC_INFORMATION64 lpBuffer2 = default(MEMORY_BASIC_INFORMATION64);
				UIntPtr result = Native_VirtualQueryEx(hProcess, lpAddress, out lpBuffer2, new UIntPtr((uint)Marshal.SizeOf(lpBuffer2)));
				lpBuffer.BaseAddress = lpBuffer2.BaseAddress;
				lpBuffer.AllocationBase = lpBuffer2.AllocationBase;
				lpBuffer.AllocationProtect = lpBuffer2.AllocationProtect;
				lpBuffer.RegionSize = (long)lpBuffer2.RegionSize;
				lpBuffer.State = lpBuffer2.State;
				lpBuffer.Protect = lpBuffer2.Protect;
				lpBuffer.Type = lpBuffer2.Type;
				return result;
			}
			MEMORY_BASIC_INFORMATION32 lpBuffer3 = default(MEMORY_BASIC_INFORMATION32);
			UIntPtr result2 = Native_VirtualQueryEx(hProcess, lpAddress, out lpBuffer3, new UIntPtr((uint)Marshal.SizeOf(lpBuffer3)));
			lpBuffer.BaseAddress = lpBuffer3.BaseAddress;
			lpBuffer.AllocationBase = lpBuffer3.AllocationBase;
			lpBuffer.AllocationProtect = lpBuffer3.AllocationProtect;
			lpBuffer.RegionSize = lpBuffer3.RegionSize;
			lpBuffer.State = lpBuffer3.State;
			lpBuffer.Protect = lpBuffer3.Protect;
			lpBuffer.Type = lpBuffer3.Type;
			return result2;
		}

		public static void notify(string message)
		{
			Process.Start(new ProcessStartInfo("cmd.exe", "/c start cmd /C \"color b && title Error && echo " + message + " && timeout /t 5\"")
			{
				CreateNoWindow = true,
				RedirectStandardOutput = true,
				RedirectStandardError = true,
				UseShellExecute = false
			});
			Environment.Exit(0);
		}

		public UIntPtr Get64BitCode(string name, string path = "", int size = 16)
		{
			string text = ((!(path != "")) ? name : LoadCode(name, path));
			if (text == "")
			{
				return UIntPtr.Zero;
			}
			if (text.Contains(" "))
			{
				text.Replace(" ", string.Empty);
			}
			string text2 = text;
			if (text.Contains("+"))
			{
				text2 = text.Substring(text.IndexOf('+') + 1);
			}
			byte[] array = new byte[size];
			if (!text.Contains("+") && !text.Contains(","))
			{
				return new UIntPtr(Convert.ToUInt64(text, 16));
			}
			if (text2.Contains(','))
			{
				List<long> list = new List<long>();
				string[] array2 = text2.Split(',');
				foreach (string text3 in array2)
				{
					string text4 = text3;
					if (text3.Contains("0x"))
					{
						text4 = text3.Replace("0x", "");
					}
					long item;
					if (!text3.Contains("-"))
					{
						item = long.Parse(text4, NumberStyles.AllowHexSpecifier);
					}
					else
					{
						text4 = text4.Replace("-", "");
						item = long.Parse(text4, NumberStyles.AllowHexSpecifier);
						item *= -1;
					}
					list.Add(item);
				}
				long[] array3 = list.ToArray();
				if (text.Contains("base") || text.Contains("main"))
				{
					ReadProcessMemory(pHandle, (UIntPtr)(ulong)((long)mainModule.BaseAddress + array3[0]), array, (UIntPtr)(ulong)size, IntPtr.Zero);
				}
				else if (!text.Contains("base") && !text.Contains("main") && text.Contains("+"))
				{
					string[] array4 = text.Split('+');
					IntPtr intPtr = IntPtr.Zero;
					if (!array4[0].ToLower().Contains(".dll") && !array4[0].ToLower().Contains(".exe") && !array4[0].ToLower().Contains(".bin"))
					{
						intPtr = (IntPtr)long.Parse(array4[0], NumberStyles.HexNumber);
					}
					else
					{
						try
						{
							intPtr = modules[array4[0]];
						}
						catch
						{
						}
					}
					ReadProcessMemory(pHandle, (UIntPtr)(ulong)((long)intPtr + array3[0]), array, (UIntPtr)(ulong)size, IntPtr.Zero);
				}
				else
				{
					ReadProcessMemory(pHandle, (UIntPtr)(ulong)array3[0], array, (UIntPtr)(ulong)size, IntPtr.Zero);
				}
				long num = BitConverter.ToInt64(array, 0);
				UIntPtr uIntPtr = (UIntPtr)0uL;
				for (int j = 1; j < array3.Length; j++)
				{
					uIntPtr = new UIntPtr(Convert.ToUInt64(num + array3[j]));
					ReadProcessMemory(pHandle, uIntPtr, array, (UIntPtr)(ulong)size, IntPtr.Zero);
					num = BitConverter.ToInt64(array, 0);
				}
				return uIntPtr;
			}
			long num2 = Convert.ToInt64(text2, 16);
			IntPtr intPtr2 = IntPtr.Zero;
			if (text.Contains("base") || text.Contains("main"))
			{
				intPtr2 = mainModule.BaseAddress;
			}
			else if (!text.Contains("base") && !text.Contains("main") && text.Contains("+"))
			{
				string[] array5 = text.Split('+');
				if (!array5[0].ToLower().Contains(".dll") && !array5[0].ToLower().Contains(".exe") && !array5[0].ToLower().Contains(".bin"))
				{
					string text5 = array5[0];
					if (text5.Contains("0x"))
					{
						text5 = text5.Replace("0x", "");
					}
					intPtr2 = (IntPtr)long.Parse(text5, NumberStyles.HexNumber);
				}
				else
				{
					try
					{
						intPtr2 = modules[array5[0]];
					}
					catch
					{
					}
				}
			}
			else
			{
				intPtr2 = modules[text.Split('+')[0]];
			}
			return (UIntPtr)(ulong)((long)intPtr2 + num2);
		}

		public UIntPtr GetCode(string name, string path = "", int size = 8)
		{
			if (Is64Bit)
			{
				if (size == 8)
				{
					size = 16;
				}
				return Get64BitCode(name, path, size);
			}
			string text = ((!(path != "")) ? name : LoadCode(name, path));
			if (text == "")
			{
				return UIntPtr.Zero;
			}
			if (text.Contains(" "))
			{
				text.Replace(" ", string.Empty);
			}
			if (!text.Contains("+") && !text.Contains(","))
			{
				return new UIntPtr(Convert.ToUInt32(text, 16));
			}
			string text2 = text;
			if (text.Contains("+"))
			{
				text2 = text.Substring(text.IndexOf('+') + 1);
			}
			byte[] array = new byte[size];
			if (text2.Contains(','))
			{
				List<int> list = new List<int>();
				string[] array2 = text2.Split(',');
				foreach (string text3 in array2)
				{
					string text4 = text3;
					if (text3.Contains("0x"))
					{
						text4 = text3.Replace("0x", "");
					}
					int item;
					if (!text3.Contains("-"))
					{
						item = int.Parse(text4, NumberStyles.AllowHexSpecifier);
					}
					else
					{
						text4 = text4.Replace("-", "");
						item = int.Parse(text4, NumberStyles.AllowHexSpecifier);
						item *= -1;
					}
					list.Add(item);
				}
				int[] array3 = list.ToArray();
				if (text.Contains("base") || text.Contains("main"))
				{
					ReadProcessMemory(pHandle, (UIntPtr)(ulong)((int)mainModule.BaseAddress + array3[0]), array, (UIntPtr)(ulong)size, IntPtr.Zero);
				}
				else if (!text.Contains("base") && !text.Contains("main") && text.Contains("+"))
				{
					string[] array4 = text.Split('+');
					IntPtr intPtr = IntPtr.Zero;
					if (!array4[0].ToLower().Contains(".dll") && !array4[0].ToLower().Contains(".exe") && !array4[0].ToLower().Contains(".bin"))
					{
						string text5 = array4[0];
						if (text5.Contains("0x"))
						{
							text5 = text5.Replace("0x", "");
						}
						intPtr = (IntPtr)int.Parse(text5, NumberStyles.HexNumber);
					}
					else
					{
						try
						{
							intPtr = modules[array4[0]];
						}
						catch
						{
						}
					}
					ReadProcessMemory(pHandle, (UIntPtr)(ulong)((int)intPtr + array3[0]), array, (UIntPtr)(ulong)size, IntPtr.Zero);
				}
				else
				{
					ReadProcessMemory(pHandle, (UIntPtr)(ulong)array3[0], array, (UIntPtr)(ulong)size, IntPtr.Zero);
				}
				uint num = BitConverter.ToUInt32(array, 0);
				UIntPtr uIntPtr = (UIntPtr)0uL;
				for (int j = 1; j < array3.Length; j++)
				{
					uIntPtr = new UIntPtr(Convert.ToUInt32(num + array3[j]));
					ReadProcessMemory(pHandle, uIntPtr, array, (UIntPtr)(ulong)size, IntPtr.Zero);
					num = BitConverter.ToUInt32(array, 0);
				}
				return uIntPtr;
			}
			int num2 = Convert.ToInt32(text2, 16);
			IntPtr intPtr2 = IntPtr.Zero;
			if (text.ToLower().Contains("base") || text.ToLower().Contains("main"))
			{
				intPtr2 = mainModule.BaseAddress;
			}
			else if (!text.ToLower().Contains("base") && !text.ToLower().Contains("main") && text.Contains("+"))
			{
				string[] array5 = text.Split('+');
				if (!array5[0].ToLower().Contains(".dll") && !array5[0].ToLower().Contains(".exe") && !array5[0].ToLower().Contains(".bin"))
				{
					string text6 = array5[0];
					if (text6.Contains("0x"))
					{
						text6 = text6.Replace("0x", "");
					}
					intPtr2 = (IntPtr)int.Parse(text6, NumberStyles.HexNumber);
				}
				else
				{
					try
					{
						intPtr2 = modules[array5[0]];
					}
					catch
					{
					}
				}
			}
			else
			{
				intPtr2 = modules[text.Split('+')[0]];
			}
			return (UIntPtr)(ulong)((int)intPtr2 + num2);
		}

		public bool WriteMemory(string code, string type, string write, string file = "", Encoding stringEncoding = null)
		{
			byte[] array = new byte[4];
			int num = 4;
			UIntPtr code2 = GetCode(code, file);
			if (type.ToLower() == "float")
			{
				array = BitConverter.GetBytes(Convert.ToSingle(write));
				num = 4;
			}
			else if (type.ToLower() == "int")
			{
				array = BitConverter.GetBytes(Convert.ToInt32(write));
				num = 4;
			}
			else if (type.ToLower() == "byte")
			{
				array = new byte[1] { Convert.ToByte(write, 16) };
				num = 1;
			}
			else if (type.ToLower() == "2bytes")
			{
				array = new byte[2]
				{
					(byte)(Convert.ToInt32(write) % 256),
					(byte)(Convert.ToInt32(write) / 256)
				};
				num = 2;
			}
			else if (type.ToLower() == "bytes")
			{
				if (write.Contains(",") || write.Contains(" "))
				{
					string[] array2 = ((!write.Contains(",")) ? write.Split(' ') : write.Split(','));
					int num2 = array2.Count();
					array = new byte[num2];
					for (int i = 0; i < num2; i++)
					{
						array[i] = Convert.ToByte(array2[i], 16);
					}
					num = array2.Count();
				}
				else
				{
					array = new byte[1] { Convert.ToByte(write, 16) };
					num = 1;
				}
			}
			else if (type.ToLower() == "double")
			{
				array = BitConverter.GetBytes(Convert.ToDouble(write));
				num = 8;
			}
			else if (type.ToLower() == "long")
			{
				array = BitConverter.GetBytes(Convert.ToInt64(write));
				num = 8;
			}
			else if (type.ToLower() == "string")
			{
				array = ((stringEncoding != null) ? stringEncoding.GetBytes(write) : Encoding.UTF8.GetBytes(write));
				num = array.Length;
			}
			return WriteProcessMemory(pHandle, code2, array, (UIntPtr)(ulong)num, IntPtr.Zero);
		}

		public bool IsAdmin()
		{
			using WindowsIdentity ntIdentity = WindowsIdentity.GetCurrent();
			return new WindowsPrincipal(ntIdentity).IsInRole(WindowsBuiltInRole.Administrator);
		}

		public bool OpenProcess(int pid)
		{
			EnableDebugPrivilege();
			if (!IsAdmin())
			{
				notify("WARNING: You are NOT running this program as admin! For More Help Visit https://discord.gg/emmWnPRrYX");
			}
			if (pid <= 0)
			{
				return false;
			}
			if (theProc != null && theProc.Id == pid)
			{
				return true;
			}
			try
			{
				theProc = Process.GetProcessById(pid);
				if (theProc != null && !theProc.Responding)
				{
					return false;
				}
				pHandle = OpenProcess(2035711u, bInheritHandle: true, pid);
				Process.EnterDebugMode();
				if (pHandle == IntPtr.Zero)
				{
					Process.LeaveDebugMode();
					theProc = null;
					return false;
				}
				mainModule = theProc.MainModule;
				GetModules();
				Is64Bit = Environment.Is64BitOperatingSystem && IsWow64Process(pHandle, out var lpSystemInfo) && !lpSystemInfo;
				_ = theProc;
				return true;
			}
			catch
			{
				return false;
			}
		}

		public void GetModules()
		{
			if (theProc == null)
			{
				return;
			}
			modules.Clear();
			foreach (ProcessModule module in theProc.Modules)
			{
				if (!string.IsNullOrEmpty(module.ModuleName) && !modules.ContainsKey(module.ModuleName))
				{
					modules.Add(module.ModuleName, module.BaseAddress);
				}
			}
		}

		public Task<IEnumerable<long>> AoBScan2(string search, bool writable = false, bool executable = false, string file = "", IProgress<double> progress = null, CancellationToken ct = default(CancellationToken), bool includeMapped = false)
		{
			return AoBScan(0L, long.MaxValue, search, writable, executable, file, progress, ct, includeMapped);
		}

		public Task<IEnumerable<long>> AoBScan(long start, long end, string search, bool writable, bool executable, string file = "", IProgress<double> progress = null, CancellationToken ct = default(CancellationToken), bool includeMapped = false)
		{
			return AoBScan(start, end, search, readable: true, writable, executable, file, progress, ct, includeMapped);
		}

		public bool ChangeProtection(string code, MemoryProtection newProtection, out MemoryProtection oldProtection, string file = "")
		{
			UIntPtr code2 = GetCode(code, file);
			if (code2 == UIntPtr.Zero || pHandle == IntPtr.Zero)
			{
				oldProtection = (MemoryProtection)0u;
				return false;
			}
			return VirtualProtectEx(pHandle, code2, (IntPtr)(Is64Bit ? 8 : 4), newProtection, out oldProtection);
		}
	}
	internal struct MemoryRegionResult
	{
		public UIntPtr CurrentBaseAddress { get; set; }

		public long RegionSize { get; set; }

		public UIntPtr RegionBase { get; set; }
	}
}
