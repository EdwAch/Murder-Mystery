using Godot;
using System;

public partial class PlayerController : CharacterBody3D {
	public static PlayerController Instance { get; private set; }
	[Export] private float _speed;
	[Export] private float _jumpVelocity;
	[Export] private float _gravity;
	[Export] private float _mouseSensitivity;
	[Export] private float _defaultCameraFOV;
	[Export] private float _zoomedCameraFOV;
	[Export] private Camera3D _camera;
	[Export] private RayCast3D _interactionRay;
	private bool _disableMovementInput = false;
	private bool _disableCameraZooming = false;
	private bool _inMinigame = false;
	private bool _inInteraction = false;
	private InteractableObject _previousInteractable;
	public override void _Ready() {
		LevelManager.Instance.RegisterPlayer(this);
		CallDeferred(MethodName.SubscribeToSignals);
		Instance = this;
		KeyItemChecklist.Instance.AddKeyItem(KeyItemChecklist.KeyItems.Lockpick);
	}

	private void SubscribeToSignals() {
		GameManager.Instance.Minigame += InMinigame;
		UI.Instance.GamePaused += OnGamePaused;
		NPCInteraction.Instance.InNPCInteraction += PlayerInNPCInteraction;
	}


	public override void _PhysicsProcess(double delta)	{
		Vector3 velocity = Velocity;

		if (!_disableMovementInput) {
			if (!IsOnFloor()) {
				velocity.Y -= _gravity * (float)delta;
			}

			if (Input.IsActionJustPressed("Jump") && IsOnFloor()) {
				velocity.Y += _jumpVelocity;
			}
		
			Vector2 inputDir = Input.GetVector("Left", "Right", "Forward", "Backward");
			Vector3 direction = (Transform.Basis * new Vector3(inputDir.X, 0, inputDir.Y)).Normalized();
		
			if (direction != Vector3.Zero) {
				velocity.X = direction.X * _speed;
				velocity.Z = direction.Z * _speed;
			} else {
				velocity.X = Mathf.Lerp(velocity.X, 0, 10f * (float)delta);
				velocity.Z = Mathf.Lerp(velocity.Z, 0, 10f * (float)delta);
			}

			Velocity = velocity;
			HandleInteraction();
			MoveAndSlide();
		}
		
		if (!_disableCameraZooming) {
			if (Input.IsActionPressed("Zoom")) {
				ZoomCamera(_zoomedCameraFOV);
			} else {
				ZoomCamera(_defaultCameraFOV);
			}
		}
	}

	private void InMinigame(bool inMinigame) {
		_inMinigame = inMinigame;
		DisableMovementInput(inMinigame);
		DisableCameraZooming(inMinigame);
		ChangeMouseCapturing(!inMinigame);
	}

	private void PlayerInNPCInteraction(bool inInteraction) {
		_inInteraction = inInteraction;
	}

	private void OnGamePaused(bool isPaused) {
		if (_inMinigame) {
			DisableMovementInput(_inMinigame);
			DisableCameraZooming(_inMinigame);
			ChangeMouseCapturing(!_inMinigame);
		} else if (_inInteraction) {
			ChangeMouseCapturing(!_inInteraction);
		} else {
			ChangeMouseCapturing(!isPaused);
		}
	}

	private void HandleInteraction() {
		if (_interactionRay.IsColliding()) {
			var collider = _interactionRay.GetCollider();
			if (collider is InteractableObject interactable) {
				_previousInteractable = interactable;
				interactable.ShowLabel(true);
				if (Input.IsActionJustPressed("Interact")) {
					interactable.Interact(this);
					interactable.ShowLabel(false);
				}
			} else if (_previousInteractable != null) {
				_previousInteractable.ShowLabel(false);
				_previousInteractable = null;
			}
		} else if (_previousInteractable != null){
			_previousInteractable.ShowLabel(false);
			_previousInteractable = null;
		}
	}
    
	public override void _UnhandledInput(InputEvent @event) {
        if (@event is InputEventMouseMotion mouseMotion && Input.MouseMode == Input.MouseModeEnum.Captured) {
			RotateY(-mouseMotion.Relative.X * _mouseSensitivity);

			Vector3 cameraRotation = _camera.Rotation;
			cameraRotation.X = Mathf.Clamp(cameraRotation.X - mouseMotion.Relative.Y * _mouseSensitivity, Mathf.DegToRad(-89f), Mathf.DegToRad(89f));
			_camera.Rotation = cameraRotation;
		}
    }

	public void ChangeMouseCapturing(bool value) {
		if (value) {
			Input.MouseMode = Input.MouseModeEnum.Captured;
		} else {
			Input.MouseMode = Input.MouseModeEnum.Visible;
		}
	}

	private void ZoomCamera(float fov) {
		if (_camera.Fov != fov) {
			_camera.Fov = Mathf.Lerp(_camera.Fov, fov, 0.2f);
		}
	}


	public void DetachCamera(bool value) {
		if (value) {
			_camera.Current = false;
		} else {
			_camera.Current = true;
		}
	}

	public void DisableMovementInput(bool value) {
		_disableMovementInput = value;
	}

	public void DisableCameraZooming(bool value) {
		_disableCameraZooming = value;
	}


	public void ChangeSensitivity(float newSensitivity) {
		_mouseSensitivity = newSensitivity;
	}
}