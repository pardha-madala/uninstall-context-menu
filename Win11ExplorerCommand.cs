using System;
using System.IO;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace UninstallContextMenu
{
    public static class Win11ExplorerCommand
    {
        public static readonly Guid CommandClsid = new Guid("6B2B28B4-D882-4E56-8F74-D7B8C4F60001");

        [ComImport]
        [Guid("00000001-0000-0000-C000-000000000046")]
        [InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
        public interface IClassFactory
        {
            [PreserveSig]
            int CreateInstance(IntPtr pUnkOuter, ref Guid riid, out IntPtr ppvObject);
            [PreserveSig]
            int LockServer([MarshalAs(UnmanagedType.Bool)] bool fLock);
        }

        [ComImport]
        [Guid("a08bf809-7d43-4d26-b827-e530b600acf2")]
        [InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
        public interface IExplorerCommand
        {
            [PreserveSig]
            int GetTitle(IShellItemArray psiItemArray, [MarshalAs(UnmanagedType.LPWStr)] out string ppszName);
            [PreserveSig]
            int GetIcon(IShellItemArray psiItemArray, [MarshalAs(UnmanagedType.LPWStr)] out string ppszIcon);
            [PreserveSig]
            int GetToolTip(IShellItemArray psiItemArray, [MarshalAs(UnmanagedType.LPWStr)] out string ppszInfotip);
            [PreserveSig]
            int GetCanonicalName(out Guid pguidCommandName);
            [PreserveSig]
            int GetState(IShellItemArray psiItemArray, [MarshalAs(UnmanagedType.Bool)] bool fOkToBeSlow, out uint pCmdState);
            [PreserveSig]
            int Invoke(IShellItemArray psiItemArray, IntPtr pbc);
            [PreserveSig]
            int GetFlags(out uint pdwFlags);
            [PreserveSig]
            int EnumSubCommands(out IntPtr ppEnum);
        }

        [ComImport]
        [Guid("b63ea76d-1f85-456f-a19c-48159efa858b")]
        [InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
        public interface IShellItemArray
        {
            [PreserveSig]
            int BindToHandler(IntPtr pbc, ref Guid bhid, ref Guid riid, out IntPtr ppvOut);
            [PreserveSig]
            int GetPropertyStore(int flags, ref Guid riid, out IntPtr ppv);
            [PreserveSig]
            int GetPropertyDescriptionList(ref byte keyType, ref Guid riid, out IntPtr ppv);
            [PreserveSig]
            int GetAttributes(int AttribFlags, uint sfgaoMask, out uint psfgaoAttribs);
            [PreserveSig]
            int GetCount(out uint pdwNumItems);
            [PreserveSig]
            int GetItemAt(uint dwIndex, out IShellItem ppsi);
            [PreserveSig]
            int EnumItems(out IntPtr ppenumShellItems);
        }

        [ComImport]
        [Guid("43826d1e-e718-42ee-bc55-a1e261c37bfe")]
        [InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
        public interface IShellItem
        {
            [PreserveSig]
            int BindToHandler(IntPtr pbc, ref Guid bhid, ref Guid riid, out IntPtr ppv);
            [PreserveSig]
            int GetParent(out IShellItem ppsi);
            [PreserveSig]
            int GetDisplayName(uint sigdnName, [MarshalAs(UnmanagedType.LPWStr)] out string ppszName);
            [PreserveSig]
            int GetAttributes(uint sfgaoMask, out uint psfgaoAttribs);
            [PreserveSig]
            int Compare(IShellItem psi, uint hint, out int piOrder);
        }

        [DllImport("ole32.dll")]
        private static extern int CoRegisterClassObject(
            ref Guid rclsid,
            [MarshalAs(UnmanagedType.Interface)] object pUnk,
            uint dwClsContext,
            uint flags,
            out uint lpdwRegister);

        [DllImport("ole32.dll")]
        private static extern int CoRevokeClassObject(uint dwRegister);

        [DllImport("ole32.dll")]
        private static extern int CoResumeClassObjects();

        private const uint CLSCTX_LOCAL_SERVER = 0x4;
        private const uint REGCLS_MULTIPLEUSE = 0x1;
        private const uint SIGDN_FILESYSPATH = 0x80058000;

        public class CommandHandler : IExplorerCommand
        {
            private string _exePath;

            public CommandHandler()
            {
                _exePath = System.Reflection.Assembly.GetExecutingAssembly().Location;
            }

            public int GetTitle(IShellItemArray psiItemArray, out string ppszName)
            {
                ppszName = "Uninstall Application";
                return 0; // S_OK
            }

            public int GetIcon(IShellItemArray psiItemArray, out string ppszIcon)
            {
                ppszIcon = string.Format("\"{0}\",0", _exePath);
                return 0; // S_OK
            }

            public int GetToolTip(IShellItemArray psiItemArray, out string ppszInfotip)
            {
                ppszInfotip = "Uninstall this application";
                return 0; // S_OK
            }

            public int GetCanonicalName(out Guid pguidCommandName)
            {
                pguidCommandName = CommandClsid;
                return 0; // S_OK
            }

            public int GetState(IShellItemArray psiItemArray, bool fOkToBeSlow, out uint pCmdState)
            {
                // ECS_ENABLED = 0
                pCmdState = 0;
                return 0; // S_OK
            }

            public int Invoke(IShellItemArray psiItemArray, IntPtr pbc)
            {
                try
                {
                    if (psiItemArray != null)
                    {
                        uint count;
                        psiItemArray.GetCount(out count);
                        if (count > 0)
                        {
                            IShellItem item;
                            psiItemArray.GetItemAt(0, out item);
                            if (item != null)
                            {
                                string filePath;
                                item.GetDisplayName(SIGDN_FILESYSPATH, out filePath);

                                if (!string.IsNullOrEmpty(filePath))
                                {
                                    // Launch uninstaller window
                                    System.Diagnostics.Process.Start(_exePath, string.Format("\"{0}\"", filePath));
                                }
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine("Invoke error: " + ex.Message);
                }

                return 0; // S_OK
            }

            public int GetFlags(out uint pdwFlags)
            {
                pdwFlags = 0;
                return 0; // S_OK
            }

            public int EnumSubCommands(out IntPtr ppEnum)
            {
                ppEnum = IntPtr.Zero;
                return 1; // S_FALSE (no subcommands)
            }
        }

        public class CommandClassFactory : IClassFactory
        {
            public int CreateInstance(IntPtr pUnkOuter, ref Guid riid, out IntPtr ppvObject)
            {
                ppvObject = IntPtr.Zero;

                if (pUnkOuter != IntPtr.Zero)
                {
                    return -2147221232; // CLASS_E_NOAGGREGATION
                }

                Guid iidExplorerCommand = new Guid("a08bf809-7d43-4d26-b827-e530b600acf2");
                Guid iidIUnknown = new Guid("00000000-0000-0000-C000-000000000046");

                if (riid == iidExplorerCommand || riid == iidIUnknown)
                {
                    CommandHandler handler = new CommandHandler();
                    ppvObject = Marshal.GetComInterfaceForObject(handler, typeof(IExplorerCommand));
                    return 0; // S_OK
                }

                return -2147467262; // E_NOINTERFACE
            }

            public int LockServer(bool fLock)
            {
                return 0; // S_OK
            }
        }

        public static void RunServer()
        {
            uint cookie;
            Guid clsid = CommandClsid;
            CommandClassFactory factory = new CommandClassFactory();

            int hr = CoRegisterClassObject(
                ref clsid,
                factory,
                CLSCTX_LOCAL_SERVER,
                REGCLS_MULTIPLEUSE,
                out cookie);

            if (hr != 0)
            {
                Console.WriteLine("CoRegisterClassObject failed with hr: " + hr);
                return;
            }

            CoResumeClassObjects();

            // Run message pump with idle timeout timer (auto-terminate after 60s idle)
            Timer exitTimer = new Timer();
            exitTimer.Interval = 60000;
            exitTimer.Tick += (s, e) =>
            {
                exitTimer.Stop();
                Application.Exit();
            };
            exitTimer.Start();

            Application.Run();

            CoRevokeClassObject(cookie);
        }
    }
}
