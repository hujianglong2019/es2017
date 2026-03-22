// Copyright (C) 2020, Entropy Game Global Limited.
// All rights reserved.

#if !DISABLERAILAPI
namespace rail {
public delegate void RailObjectDelete(global::System.IntPtr ptr);

public class RailObject {
    protected global::System.IntPtr swigCPtr_ = global::System.IntPtr.Zero;
    internal RailObject() {
    }

    internal static global::System.IntPtr getCPtr(RailObject obj) {
        return (obj == null) ? global::System.IntPtr.Zero : obj.swigCPtr_;
    }

    ~RailObject() {
    }
}

public interface IRailComponent {
    ulong GetComponentVersion();
    void Release();
}
} // namespace rail
#endif // !DISABLERAILAPI
