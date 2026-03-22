// Copyright (C) 2020, Entropy Game Global Limited.
// All rights reserved.

#if !DISABLERAILAPI

using global::System.Runtime.InteropServices;
using global::System;
using System.Text;

public class UTF8Marshaler : ICustomMarshaler {
    static UTF8Marshaler instance_;

    public IntPtr MarshalManagedToNative(object obj) {
        if (obj == null)
            return IntPtr.Zero;
        if (!(obj is string)) {
            throw new MarshalDirectiveException("Invalid obj in UTF8Marshaler.");
        }
        byte[] data = Encoding.UTF8.GetBytes((string)obj);
        IntPtr buffer = Marshal.AllocHGlobal(data.Length + 1);
        Marshal.Copy(data, 0, buffer, data.Length);
        Marshal.WriteByte((IntPtr)((long)buffer + data.Length), 0);
        return buffer;
    }

    public object MarshalNativeToManaged(IntPtr data) {
        return MarshalNativeToString(data);
    }

    public void CleanUpNativeData(IntPtr data) {
        Marshal.FreeHGlobal(data);
    }

    public void CleanUpManagedData(object obj) {
    }

    public int GetNativeDataSize() {
        return -1;
    }

    public static ICustomMarshaler GetInstance(string cookie) {
        if (instance_ == null) {
            return instance_ = new UTF8Marshaler();
        }
        return instance_;
    }

    public static string MarshalNativeToString(IntPtr data) {
        int length = 0;
        while (Marshal.ReadByte(data, length) != 0) {
            ++length;
        }
        if (length == 0) {
            return string.Empty;
        }
        byte[] buff = new byte[length];
        Marshal.Copy(data, buff, 0, length);
        return Encoding.UTF8.GetString(buff);
    }
}
#endif // !DISABLERAILAPI
