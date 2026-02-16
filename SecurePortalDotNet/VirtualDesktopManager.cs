using System;
using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Threading;

namespace SecurePortalDotNet
{
    public class VirtualDesktopManager
    {
        private const string SECURE_DESKTOP_NAME = "SecureExamDesktop";
        private IntPtr _hOriginalDesktop;
        private IntPtr _hSecureDesktop;

        public VirtualDesktopManager()
        {
            // Save original desktop to return to later
            _hOriginalDesktop = NativeMethods.GetThreadDesktop(NativeMethods.GetCurrentThreadId());
        }

        public bool CreateSecureDesktop()
        {
            // Create a security descriptor that allows "Everyone" (WD) and "All AppContainers" (AC) full access.
            // Modern WebView2 processes often run as AppContainer (Low Integrity), so AC access is critical.
            string sddl = "D:P(A;;GA;;;WD)(A;;GA;;;AC)"; 
            IntPtr pSecurityDescriptor = IntPtr.Zero;
            uint securityDescriptorSize = 0;

            NativeMethods.SECURITY_ATTRIBUTES sa = new NativeMethods.SECURITY_ATTRIBUTES();
            sa.nLength = Marshal.SizeOf(sa);
            sa.bInheritHandle = 1; // True

            if (NativeMethods.ConvertStringSecurityDescriptorToSecurityDescriptor(
                sddl, 
                NativeMethods.SDDL_REVISION_1, 
                out pSecurityDescriptor, 
                out securityDescriptorSize))
            {
                sa.lpSecurityDescriptor = pSecurityDescriptor;
            }

            // Explicit rights for the desktop object itself
            uint GENERIC_ALL_DESKTOP = 
                  NativeMethods.DESKTOP_CREATEMENU |
                  NativeMethods.DESKTOP_CREATEWINDOW |
                  NativeMethods.DESKTOP_ENUMERATE |
                  NativeMethods.DESKTOP_HOOKCONTROL |
                  NativeMethods.DESKTOP_JOURNALPLAYBACK |
                  NativeMethods.DESKTOP_JOURNALRECORD |
                  NativeMethods.DESKTOP_READOBJECTS |
                  NativeMethods.DESKTOP_SWITCHDESKTOP |
                  NativeMethods.DESKTOP_WRITEOBJECTS |
                  0x000F0000; // STANDARD_RIGHTS_REQUIRED

            // Create desktop with explicit security attributes
            IntPtr pSa = Marshal.AllocHGlobal(Marshal.SizeOf(sa));
            Marshal.StructureToPtr(sa, pSa, false);

            _hSecureDesktop = NativeMethods.CreateDesktop(
                SECURE_DESKTOP_NAME,
                IntPtr.Zero,
                IntPtr.Zero,
                0,
                GENERIC_ALL_DESKTOP,
                pSa); // Pass security attributes

            // Cleanup
            NativeMethods.LocalFree(pSecurityDescriptor); // Assuming LocalFree is needed or implied. Actually standard is LocalFree.
            Marshal.FreeHGlobal(pSa);

            return _hSecureDesktop != IntPtr.Zero;
        }

        public void SwitchToSecureDesktop()
        {
            if (_hSecureDesktop != IntPtr.Zero)
            {
                NativeMethods.SwitchDesktop(_hSecureDesktop);
            }
        }

        public void SetCurrentThreadDesktop()
        {
             if (_hSecureDesktop != IntPtr.Zero)
            {
                NativeMethods.SetThreadDesktop(_hSecureDesktop);
            }
        }

        public void RunProcessOnSecureDesktop(string appPath, string arguments)
        {
            if (_hSecureDesktop == IntPtr.Zero) return;

            NativeMethods.STARTUPINFO si = new NativeMethods.STARTUPINFO();
            si.cb = Marshal.SizeOf(si);
            si.lpDesktop = @"winsta0\" + SECURE_DESKTOP_NAME; 
            si.dwFlags = 0x00000001; // STARTF_USESHOWWINDOW
            si.wShowWindow = 1; // SW_SHOWNORMAL

            NativeMethods.PROCESS_INFORMATION pi;
            
            // Critical Fix: Set CurrentDirectory to the folder containing the exe.
            // This ensures dependencies like WebView2Loader.dll are found.
            string currentDirectory = System.IO.Path.GetDirectoryName(appPath);

            // Start the process
            bool success = NativeMethods.CreateProcess(
                appPath,
                $"\"{appPath}\" {arguments}",
                IntPtr.Zero,
                IntPtr.Zero,
                false,
                0,
                IntPtr.Zero,
                currentDirectory, // Fix: Explicitly set working directory
                ref si,
                out pi);

            if (success)
            {
                // Wait for the exam process to finish
                NativeMethods.WaitForSingleObject(pi.hProcess, 0xFFFFFFFF); // Infinite wait
            }
        }

        public void SwitchToOriginalDesktop()
        {
            if (_hOriginalDesktop != IntPtr.Zero)
            {
                NativeMethods.SwitchDesktop(_hOriginalDesktop);
            }
        }

        public void Cleanup()
        {
            if (_hSecureDesktop != IntPtr.Zero)
            {
                NativeMethods.CloseDesktop(_hSecureDesktop);
                _hSecureDesktop = IntPtr.Zero;
            }
        }
    }
}
