using System.Runtime.InteropServices;
using System.Runtime.Versioning;
using CounterStrikeSharp.API.Core;
using CounterStrikeSharp.API.Modules.Memory;

namespace HammerIdFix;

public static class MemoryPatcher
{
    private const string VTableSymbolName = "CBaseEntity";
    private static readonly byte[] PatchBytes = [0xB0, 0x01]; // mov al, 1 (return true)

    public static bool TryApplyPatch(int offsetLinux, int offsetWindows, out string? error)
    {
        error = null;

        string? serverPath = null;
        try
        {
            serverPath = Addresses.ServerPath;
        }
        catch (Exception ex)
        {
            error = $"Addresses.ServerPath is not available: {ex.Message}";
            return false;
        }

        if (string.IsNullOrEmpty(serverPath))
        {
            error = "Addresses.ServerPath is empty. The server binary is not resolved by CS#.";
            return false;
        }

        nint vtableAddress = NativeAPI.FindVirtualTable(serverPath, VTableSymbolName);
        if (vtableAddress == IntPtr.Zero)
        {
            error = $"VTable '{VTableSymbolName}' not found (NativeAPI.FindVirtualTable). Used path: {serverPath}";
            return false;
        }

        bool isWindows = OperatingSystem.IsWindows();
        int slotIndex = isWindows ? offsetWindows : offsetLinux;

        nint functionPtr = (nint)Marshal.ReadInt64(vtableAddress + (slotIndex * 8));
        if (functionPtr == IntPtr.Zero)
        {
            error = $"Function pointer at index vtable {slotIndex} is null.";
            return false;
        }

        if (!WriteMemory(functionPtr, PatchBytes))
        {
            error = "Failed to write patch (VirtualProtect/mprotect).";
            return false;
        }

        return true;
    }

    private static bool WriteMemory(nint address, byte[] data)
    {
        if (OperatingSystem.IsWindows())
            return WriteMemoryWindows(address, data);
        
        if (OperatingSystem.IsLinux())
            return WriteMemoryLinux(address, data);
        
        return false;
    }

    [SupportedOSPlatform("windows")]
    private static bool WriteMemoryWindows(nint address, byte[] data)
    {
        if (!VirtualProtect(address, (UIntPtr)data.Length, 0x40, out _)) // PAGE_EXECUTE_READWRITE
            return false;
        try
        {
            Marshal.Copy(data, 0, address, data.Length);
            return true;
        }
        finally
        {
            VirtualProtect(address, (UIntPtr)data.Length, 0x20, out _); // PAGE_EXECUTE_READ
        }
    }

    [SupportedOSPlatform("linux")]
    private static bool WriteMemoryLinux(nint address, byte[] data)
    {
        long pageSize = 4096;
        nint alignAddr = (nint)((ulong)address & ~((ulong)pageSize - 1));
        nint endAddr = address + data.Length;
        int alignSize = (int)((ulong)endAddr - (ulong)alignAddr);
    
        if (mprotect(alignAddr, (UIntPtr)alignSize, 3) != 0) // PROT_READ | PROT_WRITE
            return false;
        
        try
        {
            Marshal.Copy(data, 0, address, data.Length);
            return true;
        }
        finally
        {
            mprotect(alignAddr, (UIntPtr)alignSize, 5); // PROT_READ | PROT_EXEC
        }
    }

    [DllImport("kernel32", SetLastError = true)]
    private static extern bool VirtualProtect(IntPtr lpAddress, UIntPtr dwSize, uint flNewProtect, out uint lpflOldProtect);

    [DllImport("libc", SetLastError = true)]
    private static extern int mprotect(IntPtr addr, UIntPtr len, int prot);
}
