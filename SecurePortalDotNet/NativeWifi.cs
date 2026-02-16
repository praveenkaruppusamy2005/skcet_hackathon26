using System;
using System.Runtime.InteropServices;
using System.ComponentModel;
using System.Threading;

namespace SecurePortalDotNet
{
    public static class NativeWifi
    {
        [DllImport("wlanapi.dll", SetLastError = true)]
        public static extern uint WlanOpenHandle(
            uint dwClientVersion,
            IntPtr pReserved,
            out uint pdwNegotiatedVersion,
            out IntPtr phClientHandle);

        [DllImport("wlanapi.dll", SetLastError = true)]
        public static extern uint WlanCloseHandle(
            IntPtr hClientHandle, 
            IntPtr pReserved);

        [DllImport("wlanapi.dll", SetLastError = true)]
        public static extern uint WlanEnumInterfaces(
            IntPtr hClientHandle, 
            IntPtr pReserved, 
            out IntPtr ppInterfaceList);

        [DllImport("wlanapi.dll", SetLastError = true)]
        public static extern uint WlanScan(
            IntPtr hClientHandle, 
            ref Guid pInterfaceGuid, 
            IntPtr pDot11Ssid, 
            IntPtr pIeData, 
            IntPtr pReserved);

        [DllImport("wlanapi.dll", SetLastError = true)]
        public static extern void WlanFreeMemory(IntPtr pMemory);

        [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
        public struct WLAN_INTERFACE_INFO
        {
            public Guid InterfaceGuid;
            [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 256)]
            public string strInterfaceDescription;
            public WLAN_INTERFACE_STATE isState;
        }

        [StructLayout(LayoutKind.Sequential)]
        public struct WLAN_INTERFACE_INFO_LIST
        {
            public uint dwNumberOfItems;
            public uint dwIndex;
            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 1)]
            public WLAN_INTERFACE_INFO[] InterfaceInfo;
        }

        public enum WLAN_INTERFACE_STATE
        {
            wlan_interface_state_not_ready = 0,
            wlan_interface_state_connected = 1,
            wlan_interface_state_ad_hoc_network_formed = 2,
            wlan_interface_state_disconnecting = 3,
            wlan_interface_state_disconnected = 4,
            wlan_interface_state_associating = 5,
            wlan_interface_state_discovering = 6,
            wlan_interface_state_authenticating = 7
        }

        public static void Scan()
        {
            uint negotiatedVersion;
            IntPtr clientHandle = IntPtr.Zero;
            IntPtr interfaceList = IntPtr.Zero;

            try
            {
                if (WlanOpenHandle(2, IntPtr.Zero, out negotiatedVersion, out clientHandle) != 0)
                    return;

                if (WlanEnumInterfaces(clientHandle, IntPtr.Zero, out interfaceList) != 0)
                {
                    WlanCloseHandle(clientHandle, IntPtr.Zero);
                    return;
                }

                // Read List Header
                var listHeader = (WLAN_INTERFACE_INFO_LIST)Marshal.PtrToStructure(interfaceList, typeof(WLAN_INTERFACE_INFO_LIST));
                
                if (listHeader.dwNumberOfItems > 0)
                {
                    // Calculate start of array (8 bytes offset: 4 for Count, 4 for Index)
                    IntPtr currentItem = new IntPtr(interfaceList.ToInt64() + 8); 
                    int structSize = Marshal.SizeOf(typeof(WLAN_INTERFACE_INFO));

                    for (int i = 0; i < listHeader.dwNumberOfItems; i++)
                    {
                        var info = (WLAN_INTERFACE_INFO)Marshal.PtrToStructure(currentItem, typeof(WLAN_INTERFACE_INFO));
                        
                        // Trigger Scan
                        WlanScan(clientHandle, ref info.InterfaceGuid, IntPtr.Zero, IntPtr.Zero, IntPtr.Zero);
                        
                        // Move pointer to next item
                        currentItem = new IntPtr(currentItem.ToInt64() + structSize);
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"WlanScan Error: {ex.Message}");
            }
            finally
            {
                if (interfaceList != IntPtr.Zero)
                    WlanFreeMemory(interfaceList);
                if (clientHandle != IntPtr.Zero)
                    WlanCloseHandle(clientHandle, IntPtr.Zero);
            }
        }
    }
}
