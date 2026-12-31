using Godot;
using System;
using System.Threading.Tasks.Dataflow;

public partial class UI : CanvasLayer {
	public static UI Instance { get; private set; }
	[Signal] 
	public delegate void GamePausedEventHandler(bool isPaused);
	[Export] private Button _continueButton;
	[Export] private Button _settingsButton;
	[Export] private Button _mainMenuButton;
	[Export] private Button _quitButton;
	[Export] private MarginContainer _mainMenu;
	[Export] private MarginContainer _pauseMenu;
	[Export] private MarginContainer _loadingScreen;
	[Export] private MarginContainer _interactableMessage;
	[Export] private MarginContainer _NPCInteraction;
	[Export] private MarginContainer _settingsMenu;
	[Export] private MarginContainer _jammedMessageContainer;
	[Export] private RichTextLabel _jammedMessage;
	private Tween _tween;
	private bool _wasAwaitingInteraction = false;
	private bool _inNPCInteraction = false;
	private bool _jammedMessageWasShown = false;
	private bool _pauseMenuShown = false;
	private bool _inMainMenu = true;
	private bool _inSettingsMenu = false;
	public override void _Ready() {
		Instance = this;
		_continueButton.Pressed += ContinueButtonPressed;
		_settingsButton.Pressed += SettingsButtonPressed;
		_mainMenuButton.Pressed += MainMenuButtonPressed;
		_quitButton.Pressed += QuitButtonPressed;
		HidePauseMenu();
		HideLoadingScreen();
		CallDeferred(MethodName.SubscribeToSignals);
	}

    public override void _Process(double delta) {
		if (Input.IsActionJustPressed("Escape")) {
			if (_inSettingsMenu) {
				SettingsMenu.Instance.EmulateBackButtonPressed();
			} else if (_pauseMenuShown) {
				HidePauseMenu();
				ContinueButtonPressed();
			} else if (!_inMainMenu) {
				ShowPauseMenu();
				PlayerController.Instance.ChangeMouseCapturing(false);
			}
		}
    }

	private void SubscribeToSignals() {
		NPCInteraction.Instance.InNPCInteraction += PlayerInNPCInteraction;
	}

	private void PlayerInNPCInteraction(bool inInteraction) {
		_inNPCInteraction = inInteraction;
	}

	public void SetJammedMessage(string str) {
		_jammedMessage.Text = str;
	}

	public void ShowJammedMessage() {
		_jammedMessageWasShown = true;
		_tween?.Kill();
		_tween = CreateTween();
		_tween.TweenProperty(_jammedMessageContainer, "modulate:a", 1, 0);
		_tween.TweenProperty(_jammedMessageContainer, "visible", true, 0);
		_tween.TweenProperty(_jammedMessageContainer, "modulate:a", 0, 3);
		_tween.TweenProperty(_jammedMessageContainer, "visible", false, 0);
		_tween.TweenCallback(Callable.From(() => {
			_jammedMessageWasShown = false;
		}));
	}

	private void JammedMessageOnPause(bool isPaused) {
		if (_jammedMessageWasShown && isPaused) {
			_tween?.Pause();
			_jammedMessageContainer.Hide();
		} else if (_jammedMessageWasShown && !isPaused && !_inMainMenu) {
			_jammedMessageContainer.Show();
			_tween?.Play();
		}
	}

	public void ShowPauseMenu() {
		_pauseMenu.Show();
		if (_interactableMessage.Visible) {
			_wasAwaitingInteraction = true;
		} else {
			_wasAwaitingInteraction = false;
		}
		_pauseMenuShown = true;
		JammedMessageOnPause(_pauseMenuShown);
		EmitSignal(SignalName.GamePaused, true);
		GetTree().Paused = true;
	}

	public void SecretShowPauseMenu() {
		_pauseMenu.Show();
	}

	public void HidePauseMenu() {
		_pauseMenu.Hide();
		_pauseMenuShown = false;
		JammedMessageOnPause(_pauseMenuShown);
		EmitSignal(SignalName.GamePaused, false);
	}

	public void ShowLoadingScreen() {
		_loadingScreen.Show();
	}

	public void HideLoadingScreen() {
		_loadingScreen.Hide();
	}

	public void ShowMainMenu(bool value) {
		_mainMenu.Visible = value;
	}

	public void ChangeMainMenuBool(bool value) {
		_inMainMenu = value;
	}

	public void ShowInteractableMessage() {
		_interactableMessage.Visible = true;
	}

	public void HideInteractableMessage() {
		_interactableMessage.Visible = false;
	}

	public void ShowSettingsMenu(bool value, string str) {
		_settingsMenu.Visible = value;
		_inSettingsMenu = value;
		if (str == "") {
			return;
		} else if (str == "Main_Menu") {
			SettingsMenu.Instance.SetSettingsMenuPredecessorInt(0);
		} else if (str == "Pause_Menu") {
			SettingsMenu.Instance.SetSettingsMenuPredecessorInt(1);
		}
	}
	
	private void ContinueButtonPressed() {
		HidePauseMenu();
		GetTree().Paused = false;
		//PlayerController.Instance.ChangeMouseCapturing(true);
		if (_wasAwaitingInteraction) {
			ShowInteractableMessage();
		} else if(!_wasAwaitingInteraction && !_inNPCInteraction) {
			HideInteractableMessage();
		} else if(!_wasAwaitingInteraction && _inNPCInteraction) {
			HideInteractableMessage();
			//PlayerController.Instance.ChangeMouseCapturing(false);
		}
	}

	private void SettingsButtonPressed() {
		_pauseMenu.Hide();
		ShowSettingsMenu(true, "Pause_Menu");
	}

	private void MainMenuButtonPressed() {
		_wasAwaitingInteraction = false;
		_inMainMenu = true;
		HidePauseMenu();
		GetTree().Paused = false;
		HideInteractableMessage();
		_NPCInteraction.Hide();
		GameManager.Instance.GoToLevel(0);
	}

	private void QuitButtonPressed() {
		GetTree().Quit();
	}
}