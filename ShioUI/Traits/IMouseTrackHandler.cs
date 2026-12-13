namespace ShioUI.Traits;

public interface IMouseTrackHandler
{
    void OnMouseMove(in MouseEventArgs args);

    void OnMouseLeave(in MouseEventArgs args);
}
