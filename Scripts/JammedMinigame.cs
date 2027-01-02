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
	[Export] private Timer _cooldownTimer;
	[Export] private Timer _unjammedTimer;
	private Tween _movingTween;
	private Tween _inputTween;
	private Tween _scoreTween;
	private int _inputLocation;
	private int _counter = 0;
	private string[] _inputStrings = ["Forward", "Backward", "Left", "Right"];
	private string _inputButton;
	private Key _forwardInputKey;
	private Key _backwardInputKey;
	private Key _leftInputKey;
	private Key _rightInputKey;
	private bool _minigameActive = false;
	private bool _cooldownActive = false;
	private bool _doorUnjammed = false;
	private const int _INPUTLOCATIONDEFAULT = 640;
	private const int _SLIDINGCOMPONENTDEFAULT = 600;

	public override void _Ready() {
		Instance = this;
		CallDeferred(MethodName.SubscribeToSignals);
		_cooldownTimer.Timeout += CooldownTimerTimeout;
		_unjammedTimer.Timeout += UnjammedTimerTimeout;
		_forwardInputKey = DisplayServer.KeyboardGetKeycodeFromPhysical(Key.W);
		_backwardInputKey = DisplayServer.KeyboardGetKeycodeFromPhysical(Key.S);
		_leftInputKey = DisplayServer.KeyboardGetKeycodeFromPhysical(Key.A);
		_rightInputKey = DisplayServer.KeyboardGetKeycodeFromPhysical(Key.D);
	}

	private void CooldownTimerTimeout() {
		_cooldownActive = false;
	}

	private void UnjammedTimerTimeout() {
		ChangeDoorUnjammedBool(false);
		_counter = 0;
	}

	private void SubscribeToSignals() {
		UI.Instance.GamePaused += OnGamePaused;
	}

    public override void _Process(double delta) {
		if (!_minigameActive) {return;}

		if (Input.IsActionJustPressed(_inputButton) && !_cooldownActive) {
			if (_slidingComponent.Position.X >= _inputLocation && _slidingComponent.Position.X <= _inputLocation + 80) {
				_counter++;
				ChangeScore(_counter);
				RandomizeInputLocation();
				RandomizeInputButton();
				_cooldownTimer.Start();
			} else {
				_counter = 0;
				ChangeScore(_counter);
			}
		}
    }

	private void OnGamePaused(bool isPaused) {
		if (!_minigameActive) {
			return;
		} else {
			SilentShowJammedMinigame(!isPaused);
			if (isPaused) {
				_movingTween.Pause();
			} else {
				_movingTween.Play();
				ChangeInputLocation();
			}
		}
	}


	public void ShowJammedMinigame(bool value) {
		if (value) {
			RandomizeInputLocation();
			RandomizeInputButton();
			StartSlidingComponent();
		} else {
			_movingTween?.Kill();
		}
		_minigameActive = value;
		this.Visible = value;
		GameManager.Instance.EmitMinigameSignal(value);
	}

	private void SilentShowJammedMinigame(bool value) {
		this.Visible = value;
	}

	private float GetBackgroundSizeX() {
		return _backgroundColorRect.Size.X;
	}

	private void StartSlidingComponent() {
		_movingTween?.Kill();
		_movingTween = CreateTween().SetLoops();
		_movingTween.TweenProperty(_slidingComponent, "position:x", _SLIDINGCOMPONENTDEFAULT + GetBackgroundSizeX()- 10f, 4);
		_movingTween.TweenProperty(_slidingComponent, "position:x", _SLIDINGCOMPONENTDEFAULT, 4);
	}

	private void ChangeInputLocation() {
		_inputTween?.Kill();
		_inputTween = CreateTween();
		_inputTween.TweenProperty(_inputBox, "position:x", _inputLocation, 0);
		_inputTween.TweenProperty(_inputLabel, "position:x", _inputLocation, 0);
	}

	private void RandomizeInputLocation() {
		int offset = GD.RandRange(1, 150);
		float sign = GD.Randf();
		if (sign < 0.5f) {
			offset = -offset;
		}
		_inputLocation = _INPUTLOCATIONDEFAULT + (int)(GetBackgroundSizeX()/2) + offset;
		_inputTween?.Kill();
		_inputTween = CreateTween();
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
			if (value == 4) {
				ChangeScore(0);
				ChangeDoorUnjammedBool(true);
				ShowJammedMinigame(false);
			}
		} else if (value == 0) {
			_scoreTween?.Kill();
			_scoreTween = CreateTween();
			_scoreTween.TweenProperty(_scoreIndicator, "anchor_right", 0, 0.1);
		}
	}

	private void ChangeDoorUnjammedBool(bool value) {
		_doorUnjammed = value;
	}
	public bool DoorUnjammed() {
		_unjammedTimer.Start();
		return _doorUnjammed;
	}
}