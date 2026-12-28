using Godot;
using System;

public partial class OpenableJammedDoor : Node3D {
    [Export] private AnimatableBody3D _door;
    private Tween _tween;
    private bool _isJammed = true;
    public void OpenJammedDoor() {
        if (_isJammed) {
            UI.Instance.SetJammedMessage("This door seems to be jammed. Maybe a tool can be used to break it open.");
			UI.Instance.ShowJammedMessage();
            return;
        }
        _tween = CreateTween();
        _tween.TweenProperty(_door, "rotation:y", Mathf.DegToRad(-90), 0.5).SetTrans(Tween.TransitionType.Cubic).SetEase(Tween.EaseType.Out);
    }
}