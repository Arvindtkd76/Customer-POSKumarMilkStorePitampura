using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Management;
using System.Security.Cryptography;
using System.IO;
using System.Windows.Forms;
using PointOfSale.ServiceReference1;
using System.Net;
using PointOfSale.DataContext;

namespace PointOfSale
{
    sealed class IsolatedProcess<T> : IDisposable where T : MarshalByRefObject
    {
        private AppDomain appDomain;

        public IsolatedProcess()
        {
            appDomain = AppDomain.CreateDomain("IsolatedProcess:" + Guid.NewGuid(), null, AppDomain.CurrentDomain.SetupInformation);
            Type type = typeof(T);
            process = (T)appDomain.CreateInstanceAndUnwrap(type.Assembly.FullName, type.FullName);
        }

        public T Process
        {
            get
            {
                return process;
            }
        }private T process;

        public void Dispose()
        {
            if (appDomain != null)
            {
                AppDomain.Unload(appDomain);

                appDomain = null;
            }
        }
    }

    internal class Internet : MarshalByRefObject
    {
        public bool IsNetConnected()
        {
            try
            {
                HttpWebRequest request = WebRequest.Create("http://www.google.com/") as HttpWebRequest;
                request.Timeout = 5000;
                request.Credentials = CredentialCache.DefaultNetworkCredentials;
                HttpWebResponse response = request.GetResponse() as HttpWebResponse;
                return response.StatusCode == HttpStatusCode.OK ? true : false;
            }
            catch
            {
                return false;
            }
        }
    }

    public static partial class SystemDetail
    {

        public static void WriteLog(string process)
        {
            StreamWriter writer = new StreamWriter("ProcessLog", true);
            writer.WriteLine(string.Format("{0}----{1:dd/MM/yyyy HH:mm:ss}", process, DateTime.Now));
            writer.Close();
        }

        public static void WriteNewLog(string process)
        {
            StreamWriter writer = new StreamWriter("devReport.dll", true);
            writer.WriteLine(string.Format("{0}----{1:dd/MM/yyyy HH:mm:ss}", process, DateTime.Now));
            writer.Close();
        }

        //public static string EncryptNew(string pstrText)
        //{
        //    string pstrEncrKey = "pawanarvindmukeshnalingagan";
        //    byte[] byKey = { };
        //    byte[] IV = { 18, 52, 86, 120, 144, 171, 205, 239 };
        //    byKey = System.Text.Encoding.UTF8.GetBytes(pstrEncrKey.Substring(0, 8));
        //    DESCryptoServiceProvider des = new DESCryptoServiceProvider();
        //    byte[] inputByteArray = Encoding.UTF8.GetBytes(pstrText);
        //    MemoryStream ms = new MemoryStream();
        //    CryptoStream cs = new CryptoStream(ms, des.CreateEncryptor(byKey, IV), CryptoStreamMode.Write);
        //    cs.Write(inputByteArray, 0, inputByteArray.Length);
        //    cs.FlushFinalBlock();
        //    return Convert.ToBase64String(ms.ToArray());
        //}

        //public static string EncryptTest(string strToEncrypt, string strKey)
        //{
        //    try
        //    {
        //        TripleDESCryptoServiceProvider objDESCrypto =
        //            new TripleDESCryptoServiceProvider();
        //        MD5CryptoServiceProvider objHashMD5 = new MD5CryptoServiceProvider();
        //        byte[] byteHash, byteBuff;
        //        string strTempKey = strKey;
        //        byteHash = objHashMD5.ComputeHash(ASCIIEncoding.ASCII.GetBytes(strTempKey));
        //        objHashMD5 = null;
        //        objDESCrypto.Key = byteHash;
        //        objDESCrypto.Mode = CipherMode.ECB; //CBC, CFB
        //        byteBuff = ASCIIEncoding.ASCII.GetBytes(strToEncrypt);
        //        return Convert.ToBase64String(objDESCrypto.CreateEncryptor().
        //            TransformFinalBlock(byteBuff, 0, byteBuff.Length));
        //    }
        //    catch (Exception ex)
        //    {
        //        return "Wrong Input. " + ex.Message;
        //    }
        //}


        //public static int InitializeReport(Context context)
        //{
        //    return context.Database.ExecuteSqlCommand("UPDATE [User] SET [Address] = '500|500|10000' WHERE [Identity] = 1");
        //}

        //public static bool UpdateReport(DataContext context, int reportType = 2)
        //{
        //    var x = context.Database.SqlQuery<string>("SELECT [Address] FROM [User]  WHERE [Identity] = 1").ToList()[0].Split('|');
        //    var result = false;
        //    if (result = (x.Count() == 3 && reportType >= 0 && reportType <= 2))
        //    {
        //        x[reportType] = (Convert.ToInt32(x[reportType]) - 1).ToString();
        //        context.Database.ExecuteSqlCommand(string.Format("UPDATE [User] SET [Address] = '{0}' WHERE [Identity] = 1", string.Join("|", x)));
        //        result = (Convert.ToInt32(x[0]) > 0 && Convert.ToInt32(x[1]) > 0 && Convert.ToInt32(x[2]) > 0);
        //    }
        //    else
        //    {
        //        result = (x.Count() == 3 && Convert.ToInt32(x[0]) > 0 && Convert.ToInt32(x[1]) > 0 && Convert.ToInt32(x[2]) > 0);
        //    }
        //    return result;
        //}


        static ManagementObjectSearcher searcher;

        const int JKeyBase = 16;

        const int AKeyBase = 33;

        const int DefaultDays = 8;

        internal static DateTime DateAndTime { get; set; }

        internal static int DaysLeft { get; set; }

        internal static DateTime ExpiryDate { get; set; }

        internal static string ToJumbled(this string requestKey)
        {
            try
            {
                string licenseKey = string.Empty;

                if (requestKey.Length >= JKeyBase)
                {
                    int length = requestKey.Length / JKeyBase;
                    int checker = requestKey.Length - (length * JKeyBase);

                    if (length > 0)
                    {
                        string dateAndDays = string.Format("{0}{1:HHmm}{2:ddMMyyyy}", DaysLeft.ToString().PadLeft(4, '0'), DateAndTime, ExpiryDate);

                        while (requestKey.Length > checker)
                        {
                            licenseKey += requestKey.Substring(0, length);
                            requestKey = requestKey.Substring(length);
                            licenseKey += dateAndDays.Substring(0, 1);
                            dateAndDays = dateAndDays.Substring(1);
                        }

                        if (requestKey.Length > 0)
                            licenseKey += requestKey.Substring(0);

                        return licenseKey;
                    }
                    else
                    {
                        return string.Empty;
                    }
                }

                return string.Empty;
            }
            catch
            {
                return string.Empty;
            }
        }

        internal static string ToArranged(this string value)
        {
            try
            {
                if (value.Length >= AKeyBase)
                {
                    int length = value.Length / JKeyBase;
                    int checker = value.Length - (length * JKeyBase);

                    if (length > 1)
                    {
                        string requestKey = string.Empty;
                        string dateAndDays = string.Empty;

                        while (value.Length > checker)
                        {
                            requestKey += value.Substring(0, (length - 1));
                            value = value.Substring((length - 1));
                            dateAndDays += value.Substring(0, 1);
                            value = value.Substring(1);
                        }

                        if (value.Length > 0)
                            requestKey += value.Substring(0);

                        return string.Format("{0}{1}", dateAndDays, requestKey);
                    }
                }
                return string.Empty;
            }
            catch
            {
                return string.Empty;
            }
        }

        public static string GetMotherBoardSerialNumber()
        {
            searcher = new ManagementObjectSearcher("SELECT * FROM Win32_BaseBoard ");

            foreach (ManagementObject wmi_HD in searcher.Get())
            {
                return string.Format("{0}", wmi_HD["SerialNumber"]);
            }

            return string.Empty;
        }

        public static string GetProcessorUniqueId()
        {
            searcher = new ManagementObjectSearcher("SELECT * FROM Win32_Processor ");

            foreach (ManagementObject wmi_HD in searcher.Get())
            {
                return string.Format("{0}", wmi_HD["ProcessorID"]);
            }

            return string.Empty;
        }

        public static string GetMACAddress()
        {
            searcher = new ManagementObjectSearcher("SELECT * FROM Win32_NetworkAdapter");

            foreach (ManagementObject wmi_HD in searcher.Get())
            {
                if (wmi_HD["MACAddress"] != null && (bool)wmi_HD["PhysicalAdapter"])
                    return string.Format("{0}", wmi_HD["MACAddress"]);
            }

            return string.Empty;
        }

        public static string GetHDDSerialNumber()
        {
            #region Previous By Jameel Sir

            //Old One change  01.05/2015
            //List<string> macs = new List<string>();
            //searcher = new ManagementObjectSearcher("SELECT * FROM Win32_DiskDrive ");

            //foreach (ManagementObject wmi_HD in searcher.Get())
            //{
            //    if (wmi_HD["SerialNumber"] != null)
            //        return string.Format("{0}", wmi_HD["SerialNumber"]);
            //}

            //return string.Empty;

            #endregion

            #region By Pawan
            //           searcher = new
            //ManagementObjectSearcher("SELECT * FROM Win32_PhysicalMedia");

            //           string SerialNo = string.Empty;
            //           foreach (ManagementObject wmi_HD in searcher.Get())
            //           {

            //               if (wmi_HD["SerialNumber"] != null)
            //               {
            //                   SerialNo = wmi_HD["SerialNumber"].ToString();
            //                   break;
            //               }
            //           }
            //           return SerialNo; ;
            #endregion


            #region Latest Code 08042016

            ManagementObjectSearcher Finder = new ManagementObjectSearcher("Select * from Win32_OperatingSystem");
            string Name = "";
            string SerialNumber = "";
            foreach (ManagementObject OS in Finder.Get()) Name = OS["Name"].ToString();

            //Name = "Microsoft Windows XP Professional|C:\WINDOWS|\Device\Harddisk0\Partition1"

            int ind = Name.IndexOf("Harddisk") + 8;
            int HardIndex = Convert.ToInt16(Name.Substring(ind, 1));
            Finder = new ManagementObjectSearcher("SELECT * FROM Win32_DiskDrive WHERE Index=" + HardIndex);
            foreach (ManagementObject HardDisks in Finder.Get())
                foreach (ManagementObject HardDisk in HardDisks.GetRelated("Win32_PhysicalMedia"))
                    SerialNumber = HardDisk["SerialNumber"].ToString();
            return SerialNumber;

            #endregion
        }

        static DESCryptoServiceProvider desCryptographer = new DESCryptoServiceProvider();

        static RijndaelManaged rijndaelCryptographer = new RijndaelManaged();

        static string GRKTO = "v!g=E{*v6R2vw%`";

        static string Encrypt(SymmetricAlgorithm algorithm, string value)
        {

            string localKey;
            string localVector;
            string encryptedValue;
            MemoryStream memoryStream;
            CryptoStream cryptoStream;
            StreamWriter streamWriter;


            if (!string.IsNullOrEmpty(value))
            {
                try
                {
                    if (string.IsNullOrEmpty(GRKTO))
                    {
                        throw new ArgumentException("The value for \"key\" cannot be null or empty string.");
                    }

                    localKey = FormulateKey(GRKTO, algorithm.LegalKeySizes[0].MinSize / 8);
                    localVector = FormulateInitializationVector(GRKTO, algorithm.LegalBlockSizes[0].MinSize / 8);
                    algorithm.Key = Encoding.Default.GetBytes(localKey);
                    algorithm.IV = Encoding.Default.GetBytes(localVector);

                    using (memoryStream = new MemoryStream())
                    {
                        using (cryptoStream = new CryptoStream(memoryStream, algorithm.CreateEncryptor(), CryptoStreamMode.Write))
                        {
                            using (streamWriter = new StreamWriter(cryptoStream))
                            {
                                streamWriter.Write(value);
                            }
                        }

                        encryptedValue = Encoding.Default.GetString(memoryStream.ToArray());
                    }

                    return encryptedValue;
                }
                catch (Exception) { }
            }

            return string.Empty;
        }

        static string Decrypt(SymmetricAlgorithm algorithm, string encryptedValue)
        {
            string localKey;
            string localVector;
            byte[] encryptedBytes;
            string decryptedValue;
            MemoryStream memoryStream;
            CryptoStream cryptoStream;
            StreamReader streamReader;

            if (!string.IsNullOrEmpty(encryptedValue))
            {
                try
                {
                    if (string.IsNullOrEmpty(GRKTO))
                    {
                        throw new ArgumentException("The value for \"key\" cannot be null or empty string.");
                    }

                    localKey = FormulateKey(GRKTO, algorithm.LegalKeySizes[0].MinSize / 8);
                    localVector = FormulateInitializationVector(GRKTO, algorithm.LegalBlockSizes[0].MinSize / 8);
                    algorithm.Key = Encoding.Default.GetBytes(localKey);
                    algorithm.IV = Encoding.Default.GetBytes(localVector);

                    encryptedBytes = Encoding.Default.GetBytes(encryptedValue);

                    using (memoryStream = new MemoryStream(encryptedBytes))
                    {
                        using (cryptoStream = new CryptoStream(memoryStream, algorithm.CreateDecryptor(), CryptoStreamMode.Read))
                        {
                            using (streamReader = new StreamReader(cryptoStream))
                            {
                                decryptedValue = streamReader.ReadToEnd();
                            }
                        }
                    }

                    return decryptedValue;
                }
                catch (Exception) { }
            }

            return string.Empty;
        }

        static string FormulateKey(string originalKey, int legalKeyLength)
        {
            int keyLength;

            keyLength = originalKey.Length;

            if (originalKey.Length > legalKeyLength)
            {
                originalKey = originalKey.Substring(0, legalKeyLength);
            }
            else if (originalKey.Length < legalKeyLength)
            {
                for (int loopCounter = 0; loopCounter < (legalKeyLength - keyLength); loopCounter++)
                {
                    originalKey = ((int)(loopCounter % 10)).ToString() + originalKey;
                }
            }

            return originalKey;
        }

        static string FormulateInitializationVector(string originalKey, int legalVectorLength)
        {
            return FormulateKey(originalKey, legalVectorLength);
        }

        public static string Encrypt(this string value, bool isRKey = false)
        {
            if (isRKey)
                return Encrypt(rijndaelCryptographer, value);
            else
                return Encrypt(desCryptographer, value);
        }

        public static string Decrypt(this string encryptedValue, bool isRKey = false)
        {
            if (isRKey)
                return Decrypt(rijndaelCryptographer, encryptedValue);
            else
                return Decrypt(desCryptographer, encryptedValue);
        }
    }


    public static partial class SystemDetail
    {
        public static void Zap()
        {
            using (Context dataContext = new Context())
            {
                dataContext.Database.Delete();
                dataContext.Database.Create();
                Application.Exit();
            }
        }

        internal static bool IsNetConnected
        {
            get
            {
                using (IsolatedProcess<Internet> process = new IsolatedProcess<Internet>())
                {
                    return process.Process.IsNetConnected();
                }
            }
        }

        public const string path = @"HKEY_LOCAL_MACHINE\SOFTWARE\POSNew\VAL";
        public static bool ValidateApp()
        {
            try
            {
                mkey = Microsoft.Win32.Registry.GetValue(path, "SECMAN0", string.Empty).ToString();
            }
            catch
            {

                mkey = DeActive;
                Microsoft.Win32.Registry.SetValue(path, "SECMAN0", mkey);
                SystemDetail.WriteNewLog("Problem in R...");
            }

            if (string.IsNullOrEmpty(mkey) || mkey.Equals(DeActive) || mkey.Equals(Block))
            {
                return false;
            }
            else
            {
                mkey = mkey.Decrypt();

                if (mkey.ToRequesKey().Equals(Key))
                {
                    ExpiryDate = mkey.ToExpiryDate();
                    DateAndTime = mkey.ToLastUsedDateAndTime();

                    if (DateAndTime < DateTime.UtcNow)
                        DateAndTime = DateTime.UtcNow;
                    else if (DateAndTime > DateTime.UtcNow)
                    {
                        Microsoft.Win32.Registry.SetValue(path, "SECMAN0", DeActive);
                        SystemDetail.WriteNewLog("DateTime has been Changed");
                        return false;
                    }

                    if (IsExpired())
                    {
                        Microsoft.Win32.Registry.SetValue(path, "SECMAN0", DeActive);
                        SystemDetail.WriteNewLog("Licence Expired");
                        return false;
                    }

                    DaysLeft = Convert.ToInt32(ExpiryDate.Date.Subtract(DateAndTime.Date).TotalDays);
                    if (DaysLeft <= 0)
                    {
                        Microsoft.Win32.Registry.SetValue(path, "SECMAN0", DeActive);
                        SystemDetail.WriteNewLog("Day left is zero");
                        return false;
                    }

                    string licenseKey = string.Format("{0}{1}{2}{3}", pui, mbsn, hdsn, Application.ProductVersion).ToJumbled();

                    if (!string.IsNullOrEmpty(licenseKey))
                        Microsoft.Win32.Registry.SetValue(path, "SECMAN0", licenseKey.Encrypt());
                    else
                    {
                        Microsoft.Win32.Registry.SetValue(path, "SECMAN0", DeActive);
                        SystemDetail.WriteNewLog("Machine Information has been Changed");
                        return false;
                    }


                    return true;
                }
            }

            Microsoft.Win32.Registry.SetValue(path, "SECMAN0", DeActive);
            SystemDetail.WriteNewLog("Key MisMatch");
            return false;
        }

        private static string mkey;

        public static string AppRequest
        {
            get
            {
                return ("!*^)P#~a`$:>@").Encrypt();
            }
        }

        public static string MACAddress
        {
            get
            {
                return mac.Encrypt();
            }
        }

        public static string HDDSerialNumber
        {
            get
            {
                return hdsn.Encrypt();
            }
        }

        public static string ProcessId
        {
            get
            {
                return pui.Encrypt();
            }
        }

        public static string MBSerialNumber
        {
            get
            {
                return mbsn.Encrypt();
            }
        }

        public static string Version
        {
            get
            {
                return Application.ProductVersion.Encrypt();
            }
        }

        public static string SendRequest(string name, string contact, string logI, string Pass)
        {
            try
            {
                using (DesktopServiceClient service = new DesktopServiceClient())
                {
                    var mm = service.AddRequest(ProcessId, MBSerialNumber, HDDSerialNumber, Version, MACAddress, name.Encrypt(), contact.Encrypt(), AppRequest, logI.Encrypt(), Pass.Encrypt());

                   // var tt = mm.Decrypt();
                    return mm;
                }
            }
            catch (Exception ex)
            {
                Microsoft.Win32.Registry.SetValue(path, "SECMAN0", Block);
             //   MessageBox.Show(ex.Message + Environment.NewLine + ex.Source + Environment.NewLine + ex.StackTrace + Environment.NewLine + ex.TargetSite.Name + Environment.NewLine + ex.TargetSite.DeclaringType.Name);
                return "Request Failed. Net Problem!!";
            }
        }

        public static bool Authenticate(string loginID, string Password)
        {
            try
            {
                using (DesktopServiceClient service = new DesktopServiceClient())
                {
                    return service.AuthenticateDesktopUser(ProcessId, MBSerialNumber, HDDSerialNumber, AppRequest, loginID, Password);
                }
            }
            catch
            {
                return false;
            }

        }

        public static bool AuthenticateBetfair(string loginID, string Password)
        {
            try
            {
                using (DesktopServiceClient service = new DesktopServiceClient())
                {
                    return service.AuthenticateBetFairUser(ProcessId, MBSerialNumber, HDDSerialNumber, AppRequest, loginID, Password);
                }
            }
            catch
            {
               return false;
            }

        }

        public static bool AuthenticateBackupUser(string loginID, string Password)
        {
            try
            {
                using (DesktopServiceClient service = new DesktopServiceClient())
                {
                    return service.AuthenticateBackupUser(ProcessId, MBSerialNumber, HDDSerialNumber, AppRequest, loginID, Password);
                }
            }
            catch
            {
                return false;
            }

        }

        public static bool SilentBackupUser()
        {
            try
            {
                using (DesktopServiceClient service = new DesktopServiceClient())
                {
                    return service.SilentBackupUser(ProcessId, MBSerialNumber, HDDSerialNumber, AppRequest);
                }
            }
            catch
            {
                return false;
            }

        }
        public static bool SilentTransactionUser()
        {
            try
            {
                using (DesktopServiceClient service = new DesktopServiceClient())
                {
                    return service.SilentTransactionUser(ProcessId, MBSerialNumber, HDDSerialNumber, AppRequest);
                }
            }
            catch
            {
                return false;
            }

        }

        public static bool AuthenticateOnlineTransactionUser(string loginID, string Password)
        {
            try
            {
                using (DesktopServiceClient service = new DesktopServiceClient())
                {
                    return service.AuthenticateOnlineTransactionUser(ProcessId, MBSerialNumber, HDDSerialNumber, AppRequest, loginID, Password);
                }
            }
            catch
            {
                return false;
            }

        }


        public static string PingServer()
        {
            using (DesktopServiceClient service = new DesktopServiceClient())
            {
                try
                {
                    var result = service.ClientPing(ProcessId, MBSerialNumber, HDDSerialNumber, Version, MACAddress, AppRequest);

                    if (result.Equals(Block) || result.Equals(DeActive))
                    {
                        if (result.Equals(Block))
                        {
                            Application.Exit();

                            //using (VBet.Data.DataContext context = new VBet.Data.DataContext())
                            //{
                            //    var user = context.Users.FirstOrDefault(t => t.Identity == 1);
                            //    if (user == null)
                            //    {
                            //        Application.Exit();
                            //    }
                            //    else
                            //    {
                            //        user.Void = true;
                            //        context.SaveChanges();
                            //    }
                            //}
                        }

                        Microsoft.Win32.Registry.SetValue(path, "SECMAN0", result);
                        SystemDetail.WriteNewLog("Blocked " + DateTime.Now);
                        Application.Exit();
                        return string.Empty;

                    }
                    return result;
                }
                catch
                {
                    return string.Empty;
                    //Microsoft.Win32.Registry.SetValue(path, "SECMAN0", Block);
                    //return Block;
                }
            }
        }

        //public static string CC()
        //{
        //    using (DesktopServiceClient service = new DesktopServiceClient())
        //    {
        //        try
        //        {
        //            var result = service.ClientPing(ProcessId, MBSerialNumber, HDDSerialNumber, Version, MACAddress, AppRequest);

        //            if (result.Equals(Block) || result.Equals(DeActive))
        //            {

        //                if (result.Equals(Block))
        //                {
        //                    using (DataContext context = new DataContext())
        //                    {
        //                        var user = context.Users.FirstOrDefault(t => t.Identity == 1);
        //                        if (user == null)
        //                        {
        //                            Application.Exit();
        //                        }
        //                        else
        //                        {
        //                            user.Void = true;
        //                            context.SaveChanges();
        //                        }
        //                    }
        //                }

        //                Microsoft.Win32.Registry.SetValue(path, "SECMAN0", result);
        //                return result;
        //            }
        //            InitializeReport(new DataContext());
        //            InfoCheck.WriteInfo();
        //            InfoCheck.isPingSuccess = true;
        //            InfoCheck.stopWatch.Start();
        //            InfoCheck.isGracePeriodStarted = false;
        //            VbetApplication.Forms.VBetMainForm mainform = Application.OpenForms.OfType<VbetApplication.Forms.VBetMainForm>().FirstOrDefault();
        //            if (mainform != null)
        //            {
        //                mainform.Invoke(new Action(() =>
        //                    {
        //                        mainform.statusStrip1.Visible = false;
        //                        mainform.statusText.Text = string.Empty;

        //                    }));
        //            }
        //            return result;
        //        }
        //        catch
        //        {
        //            return string.Empty;
        //        }
        //    }
        //}

        public static bool RegisterApp()
        {
            try
            {
                using (DesktopServiceClient service = new DesktopServiceClient())
                {
                    var result = service.RegisterClient(ProcessId, MBSerialNumber, HDDSerialNumber, Version, AppRequest);

                    if (string.IsNullOrEmpty(result))
                    {
                        return false;
                    }
                    else
                    {
                        Microsoft.Win32.Registry.SetValue(path, "SECMAN0", result);
                        var webKey = result.Decrypt();

                        if (webKey.ToRequesKey().Equals(Key))
                        {

                            ExpiryDate = webKey.ToExpiryDate();
                            DateAndTime = webKey.ToLastUsedDateAndTime();
                            DaysLeft = Convert.ToInt32(ExpiryDate.Date.Subtract(DateAndTime.Date).TotalDays);
                            if (DaysLeft > 0)
                            {
                                DateAndTime = DateTime.UtcNow;
                                ExpiryDate = DateAndTime.AddDays(DaysLeft).Date;
                                string licenseKey = string.Format("{0}{1}{2}{3}", pui, mbsn, hdsn, Application.ProductVersion).ToJumbled();
                                if (!string.IsNullOrEmpty(licenseKey))
                                    Microsoft.Win32.Registry.SetValue(path, "SECMAN0", licenseKey.Encrypt());
                                else
                                {
                                    Microsoft.Win32.Registry.SetValue(path, "SECMAN0", DeActive);
                                }
                            }
                        }
                        //  MessageBox.Show("validate app started");

                        if (ValidateApp())
                        {

                            //using (DataContext context = new DataContext())
                            //{

                            //    //if (context.Database.Exists())
                            //    //{
                            //    //    if (context.Users.FirstOrDefault(t => t.Identity.Equals(1)) == null)
                            //    //    {
                            //    //        if (DMLCode.QueryUserDataset(DMLCode.ConnectVbet(), 1).Rows.Count == 0) //(u == null) // (!context.Users.Any())// aapalschange
                            //    //        {
                            //    //            LogBook.ShowDialog("Database Error", "Unrecognized database!!!", null, LogBook.LogAction.Load, LogBook.LogSection.Database);
                            //    //            return false;
                            //    //        }
                            //    //    }

                            //    //}
                            //    //else
                            //    // {
                            //    // context.Database.CreateIfNotExists();
                            //    if (context.Users.FirstOrDefault(t => t.Identity.Equals(1)) == null)
                            //    {
                            //       // Microsoft.Win32.Registry.SetValue(Registry.EntryPanel, Registry.DefaultMatch, "0");
                            //        context.Logins.Add(new Login { Identity = PasswordContext.AddPreviousValue, Password = string.Empty });
                            //        context.Logins.Add(new Login { Identity = PasswordContext.LastWeekRecords, Password = string.Empty });
                            //        context.Logins.Add(new Login { Identity = PasswordContext.MondayFinal, Password = string.Empty });
                            //        context.Logins.Add(new Login { Identity = PasswordContext.StartUp, Password = string.Empty });
                            //        context.Areas.Add(new Area { State = "Others" });
                            //        context.Users.Add(new User
                            //        {
                            //            Name = string.Empty,
                            //            State = "Others",
                            //            Address = string.Empty,
                            //            LoginIdentity = string.Empty,
                            //            Date = DateTime.Now.AddMinutes(14400),
                            //            Phone = 14400,
                            //            Tally = string.Empty,
                            //            CommissionAccountName = string.Empty,
                            //            CRUserName = string.Empty,
                            //            DRUserName = string.Empty,
                            //            MCFirstUserName = string.Empty,
                            //            MCSecondUserName = string.Empty,
                            //            MPFirstUserName = string.Empty,
                            //            MPSecondUserName = string.Empty,
                            //            MTCFirstUserName = string.Empty,
                            //            MTCSecondUserName = string.Empty,
                            //            MTPFirstUserName = string.Empty,
                            //            MTPSecondUserName = string.Empty,
                            //            SCFirstUserName = string.Empty,
                            //            SCSecondUserName = string.Empty,
                            //            SPFirstUserName = string.Empty,
                            //            SPSecondUserName = string.Empty,
                            //        });
                            //        context.SaveChanges();
                            //        VBet.Data.Extension.PreferenceContext.AddDefaultPreferences();
                            //        //  SystemDetail.InitializeReport(context);
                            //    }




                            //    GlobalData.StartAndMonday = new KeyValuePair<string, string>(context.Logins.FirstOrDefault(t => t.Identity == PasswordContext.StartUp).Password, context.Logins.FirstOrDefault(t => t.Identity == PasswordContext.MondayFinal).Password);
                            //    GlobalData.PreviousAndWeek = new KeyValuePair<string, string>(context.Logins.FirstOrDefault(t => t.Identity == PasswordContext.AddPreviousValue).Password, context.Logins.FirstOrDefault(t => t.Identity == PasswordContext.LastWeekRecords).Password);

                            //    if (context.Logins.Count() == 4)
                            //    {
                            //        GlobalData.UserToken = new KeyValuePair<string, string>("Default", string.Empty);
                            //    }
                            //}




                            //using (VBet.Data.DataContext context = new VBet.Data.DataContext())
                            //{
                            //    if (context.Database.Exists())
                            //    {
                            //        var user = context.Users.FirstOrDefault(t => t.Identity == 1);
                            //        if (user == null)
                            //        {
                            //            Application.Exit();
                            //        }
                            //        else
                            //        {
                            //            user.Void = false;
                            //            context.SaveChanges();
                            //        }
                            //    }
                            //    else
                            //    {
                            //        context.Database.CreateIfNotExists();

                            //        Microsoft.Win32.Registry.SetValue(Registry.EntryPanel, Registry.DefaultMatch, "0");
                            //        context.Logins.Add(new Login { Identity = PasswordContext.AddPreviousValue, Password = string.Empty });
                            //        context.Logins.Add(new Login { Identity = PasswordContext.LastWeekRecords, Password = string.Empty });
                            //        context.Logins.Add(new Login { Identity = PasswordContext.MondayFinal, Password = string.Empty });
                            //        context.Logins.Add(new Login { Identity = PasswordContext.StartUp, Password = string.Empty });
                            //        context.Areas.Add(new Area { State = "Others" });
                            //        context.Users.Add(new User { Name = string.Empty, State = "Others", Address = string.Empty, LoginIdentity = string.Empty, Date = DateTime.Now.AddMinutes(14400), Phone = 14400, Tally = string.Empty });
                            //        context.SaveChanges();

                            //        VBet.Data.Extension.PreferenceContext.AddDefaultPreferences();

                            //       // VBet.Security.RunCheck.LoadRunCheck(true);
                            //    }
                            //}

                            return true;
                        }
                        else
                        {
                            return false;
                        }
                    }
                }
            }
            catch
            {
                Microsoft.Win32.Registry.SetValue(path, "SECMAN0", Block);
                return false;
            }
        }

        internal static string Block { get { return "BlockFuntionality".Encrypt(); } }

        internal static string DeActive { get { return "Block".Encrypt(); } }

        internal const int Interval = 900000;

        private static string pui;

        private static string mbsn;

        private static string hdsn;

        private static string mac;

        static string PKey { get; set; }

        static SystemDetail()
        {
            mbsn = GetMotherBoardSerialNumber();
            pui = GetProcessorUniqueId();
            hdsn = GetHDDSerialNumber();
            mac = GetMACAddress();

            DateAndTime = DateTime.Now;
            ExpiryDate = DateTime.Now.Date;
            DaysLeft = 0;
        }

        public static string Key
        {
            get { return string.Format("{0}{1}{2}{3}", pui, mbsn, hdsn, Application.ProductVersion); }
        }

        public static string RKey
        {
            get
            {
                if (Microsoft.Win32.Registry.GetValue(path, "SECMAN0", string.Empty).ToString() == string.Empty)
                    return string.Empty;
                else
                    return Microsoft.Win32.Registry.GetValue(path, "SECMAN0", string.Empty).ToString().Decrypt().ToRequesKey();
            }
        }

        internal static string ToRequesKey(this string value)
        {
            try
            {
                return value.ToArranged().Substring(16);
            }
            catch
            {
                return string.Empty;
            }
        }

        //Don't touch
        internal static DateTime ToExpiryDate(this string value)
        {
            return DateTime.ParseExact(value.ToArranged().Substring(8, 8), "ddMMyyyy", System.Globalization.CultureInfo.InvariantCulture);
        }

        //Don't touch
        internal static DateTime ToLastUsedDateAndTime(this string value)
        {
           // var x = DateTime.ParseExact(value.ToArranged().Substring(4, 12), "HHmmddMMyyyy", System.Globalization.CultureInfo.InvariantCulture);
            return DateTime.ParseExact(value.ToArranged().Substring(4, 12), "HHmmddMMyyyy", System.Globalization.CultureInfo.InvariantCulture).AddDays(-1 * Convert.ToInt32(value.ToArranged().Substring(0, 4)));
        }

        //Don't touch
        internal static bool IsExpired()
        {
            return (ExpiryDate < DateAndTime.Date);
        }

        //Don't touch
        internal static void UpdateDateTime(bool useInterval = true)
        {
            try
            {
                if (useInterval)
                {
                    DateAndTime = DateAndTime.AddMinutes(15);
                }

                if (DateAndTime < DateTime.Now)
                    DateAndTime = DateTime.Now;

                DaysLeft = Convert.ToInt32(ExpiryDate.Date.Subtract(DateAndTime.Date).TotalDays);
            }
            catch
            {
                DaysLeft = 0;
            }
        }

        //Don't touch
        internal static void BlockApplication()
        {
            Microsoft.Win32.Registry.SetValue(path, "SECMAN0", Block);
        }

    }
}
