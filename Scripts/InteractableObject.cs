using Godot;
using System;

public partial class InteractableObject : StaticBody3D {
	private enum InteractType { Door, JammedDoor, OpenableJammedDoor,  BreakableObject, NPC, KeyItem}
	[Export] private InteractType Type;
	[Export] private Node3D _objectToBeInteracted;
	private bool _keyItemGotten = false;
    public override void _Ready() {
        CallDeferred(MethodName.SubscribeToSignals);
	}
	
	public void Interact(Node3D interactor) {
		GameManager.Instance.EmitInteractedSignal(true);
		switch (Type) {
			case InteractType.Door:
				if (_objectToBeInteracted is Door door) {
					door.ChangeDoorState();
				}
				break;
			case InteractType.JammedDoor:
				if (_objectToBeInteracted is JammedDoor jammedDoor) {
					UI.Instance.SetJammedMessage("This door seems to be jammed.");
					UI.Instance.ShowJammedMessage();
				}
				break;
			case InteractType.OpenableJammedDoor:
				if (_objectToBeInteracted is OpenableJammedDoor OpenableJammedDoor) {
					UI.Instance.SetJammedMessage("This door seems to be jammed. Maybe a tool can be used to break it open.");
					UI.Instance.ShowJammedMessage();
				}
				break;
			case InteractType.BreakableObject:
				_objectToBeInteracted.QueueFree();
				break;
			case InteractType.NPC:
				if (_objectToBeInteracted is NPC npc) {
					npc.StartInteraction();
				}
				break;
			case InteractType.KeyItem:
				if (_objectToBeInteracted is KeyItem keyItem && !_keyItemGotten) {
					_keyItemGotten = true;
					keyItem.Interact();
				}
				break;
		}
	}

	public void ShowLabel(bool value) {
		if (value && !_keyItemGotten) {
			UI.Instance.ShowInteractableMessage();
		} else {
			UI.Instance.HideInteractableMessage();
		}
	}

	private void SubscribeToSignals() {
		UI.Instance.GamePaused += OnGamePaused;
	}

	private void OnGamePaused(bool isPaused) {
		ShowLabel(!isPaused);
	}
}