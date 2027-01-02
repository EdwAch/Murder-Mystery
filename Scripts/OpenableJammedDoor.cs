using Godot;
using System;

public partial class OpenableJammedDoor : Node3D {
    [Export] private AnimatableBody3D _door;
    private Tween _tween;
    private bool _isJammed = true;
    private bool _unjamming = false;
    public void OpenJammedDoor() {
        if (_isJammed && !KeyItemChecklist.Instance.HasKeyItems(KeyItemChecklist.KeyItems.Lockpick)) {
            UI.Instance.SetJammedMessage("This door seems to be jammed. Maybe a tool can be used to break it open.");
			UI.Instance.ShowJammedMessage();
            return;
        } else if (_isJammed && KeyItemChecklist.Instance.HasKeyItems(KeyItemChecklist.KeyItems.Lockpick)) {
            JammedMinigame.Instance.ShowJammedMinigame(true);
            _unjamming = true;
        } else if (!_isJammed) {
            _unjamming = false;
            _tween = CreateTween();
            _tween.TweenProperty(_door, "rotation:y", Mathf.DegToRad(-90), 0.5).SetTrans(Tween.TransitionType.Cubic).SetEase(Tween.EaseType.Out);
        }
    }

    public override void _Process(double delta) {
        if (_unjamming && JammedMinigame.Instance.DoorUnjammed()) {
            _isJammed = false;
            OpenJammedDoor();
        }
    }
}