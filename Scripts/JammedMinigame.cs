using Godot;
using System;
using System.ComponentModel;

public partial class JammedMinigame : MarginContainer {
	public static JammedMinigame Instance { get; private set; }
	[Export] private ColorRect _slidingComponent;
	[Export] private ColorRect _backgroundColorRect;
	[Export] private ColorRect _inputBox;
	[Export] private RichTextLabel _inputLabel;
	[Export] private ColorRect _scoreIndicator;
	private Tween _movingTween;
	private Tween _inputTween;
	private Tween _scoreTween;
	private int _inputLocationDefault = 640;
	private int _inputLocation;
	private int _counter = 0;
	private string[] _inputStrings = ["Forward", "Backward", "Left", "Right"];
	private string _inputButton;
	private Key _forwardInputKey;
	private Key _backwardInputKey;
	private Key _leftInputKey;
	private Key _rightInputKey;
	[Export] private Timer _temp;

	public override void _Ready() {
		Instance = this;
		_temp.Timeout += OnTimerTimeout;
		_forwardInputKey = DisplayServer.KeyboardGetKeycodeFromPhysical(Key.W);
		_backwardInputKey = DisplayServer.KeyboardGetKeycodeFromPhysical(Key.S);
		_leftInputKey = DisplayServer.KeyboardGetKeycodeFromPhysical(Key.A);
		_rightInputKey = DisplayServer.KeyboardGetKeycodeFromPhysical(Key.D);
		RandomizeInputLocation();
		RandomizeInputButton();
	}

	private void OnTimerTimeout() {
		StartSlidingComponent();
		RandomizeInputLocation();
		RandomizeInputButton();
	}

    public override void _Process(double delta) {
		if (Input.IsActionJustPressed(_inputButton)) {
			if (_slidingComponent.Position.X >= _inputLocation && _slidingComponent.Position.X <= _inputLocation + 80) {
				_counter++;
				ChangeScore(_counter);
				RandomizeInputLocation();
				RandomizeInputButton();
			} else {
				_counter = 0;
				ChangeScore(_counter);
			}
		}
    }

	private float GetBackgroundSizeX() {
		return _backgroundColorRect.Size.X;
	}

	private void StartSlidingComponent() {
		_movingTween?.Kill();
		_movingTween = CreateTween().SetLoops();
		_movingTween.TweenProperty(_slidingComponent, "position:x", _slidingComponent.Position.X + GetBackgroundSizeX()- 10f, 5);
		_movingTween.TweenProperty(_slidingComponent, "position:x", _slidingComponent.Position.X, 5);
	}

	private void RandomizeInputLocation() {
		int offset = GD.RandRange(1, 150);
		float sign = GD.Randf();
		if (sign < 0.5f) {
			offset = -offset;
		}
		_inputLocation = _inputLocationDefault + (int)(GetBackgroundSizeX()/2) + offset;
		_inputTween?.Kill();
		_inputTween = CreateTween();
		_inputTween.TweenProperty(_inputBox, "position:x", _inputLocationDefault, 0);
		_inputTween.TweenProperty(_inputLabel, "position:x", _inputLocationDefault, 0);
		_inputTween.TweenProperty(_inputBox, "position:x", _inputLocation, 0);
		_inputTween.TweenProperty(_inputLabel, "position:x", _inputLocation, 0);
	}

	private void RandomizeInputButton() {
		int number = GD.RandRange(0, _inputStrings.Length - 1);
		_inputButton = _inputStrings[number];
		switch (_inputButton) {
			case "Forward":
				_inputLabel.Text = OS.GetKeycodeString(_forwardInputKey);
			break;
			case "Backward":
				_inputLabel.Text = OS.GetKeycodeString(_backwardInputKey);
			break;
			case "Left":
				_inputLabel.Text = OS.GetKeycodeString(_leftInputKey);
			break;
			case "Right":
				_inputLabel.Text = OS.GetKeycodeString(_rightInputKey);
			break;
		}
	}

	private void ChangeScore(int value) {
		if (value >= 1 && value <= 4) {
			_scoreTween?.Kill();
			_scoreTween = CreateTween();
			_scoreTween.TweenProperty(_scoreIndicator, "anchor_right", value * 0.25, 0.1);
		} else if (value == 0) {
			_scoreTween?.Kill();
			_scoreTween = CreateTween();
			_scoreTween.TweenProperty(_scoreIndicator, "anchor_right", 0, 0.1);
		}
	}
}