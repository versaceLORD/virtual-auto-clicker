namespace VirtualAutoClicker.Interop;

/// <inheritdoc />
/// <remarks>
/// A <c>WM_MOUSEMOVE</c> to the click position is sent before the button messages. Many engines
/// (Unity in particular) ignore the coordinates in <c>WM_LBUTTONDOWN</c>/<c>WM_LBUTTONUP</c> and
/// click wherever they last saw the pointer, which would otherwise be the real cursor position.
/// </remarks>
internal sealed class Win32MouseInput : IMouseInput
{
    private const uint SendTimeoutMs = 1000;

    public bool LeftClick(nint window, ClientPoint position, ClickMode mode)
    {
        var lParam = position.ToLParam();

        return mode switch
        {
            ClickMode.Post =>
                NativeMethods.PostMessage(window, NativeMethods.WmMouseMove, 0, lParam) &&
                NativeMethods.PostMessage(window, NativeMethods.WmLButtonDown, NativeMethods.MkLButton, lParam) &&
                NativeMethods.PostMessage(window, NativeMethods.WmLButtonUp, 0, lParam),

            ClickMode.Send =>
                Send(window, NativeMethods.WmMouseMove, 0, lParam) &&
                Send(window, NativeMethods.WmLButtonDown, NativeMethods.MkLButton, lParam) &&
                Send(window, NativeMethods.WmLButtonUp, 0, lParam),

            _ => throw new ArgumentOutOfRangeException(nameof(mode), mode, "Unknown click mode."),
        };
    }

    private static bool Send(nint window, uint message, nuint wParam, nint lParam) =>
        NativeMethods.SendMessageTimeout(
            window, message, wParam, lParam, NativeMethods.SmtoAbortIfHung, SendTimeoutMs, out _) != 0;
}
