using UnityEngine;
using UnityEngine.Events;
using UnityEngine.InputSystem;

public class InputManager : PersistantSingleton<InputManager> {
	// References
	public InputActionAsset InputActions;

	// Actions
	// FPS
	private InputAction _restartAction;
	private InputAction _leftAction;
	private InputAction _rightAction;
	private InputAction _collectAction;
	// Visual Novel
	private InputAction _escapeAction;

	// Events
	// Player
	[HideInInspector] public UnityEvent OnRestartPerformed;
	[HideInInspector] public UnityEvent OnLeftMovePerformed;
	[HideInInspector] public UnityEvent OnRightMovePerformed;
	[HideInInspector] public UnityEvent OnCollectPerformed;
	// UI
	[HideInInspector] public UnityEvent OnEscapePerformed;

	private const string PLAYER_ACTION_MAP = "Player";
	private const string UI_ACTION_MAP = "UI";


	/** Start Methods **/


	protected override void Awake() {
		base.Awake();
		SetupInputActions();
		EnablePlayerInput();
		EnableUIInput();
	}

	private void OnEnable() {
		EnablePlayerInput();
		EnableUIInput();
	}

	private void OnDisable() {
		DisablePlayerInput();
		DisableUIInput();
	}

	private void SetupInputActions() {
		// FPS
		_restartAction = InputSystem.actions.FindAction("Restart");
		_leftAction =  InputSystem.actions.FindAction("Left");
		_rightAction =  InputSystem.actions.FindAction("Right");
		_collectAction =  InputSystem.actions.FindAction("Collect");

		// Visual Novel
		_escapeAction =  InputSystem.actions.FindAction("Escape");
	}


	/** Update Methods **/


	private void Update() {
		UpdateInputs();
	}

	private void UpdateInputs() {
		AddEventToAction(_restartAction, ref OnRestartPerformed);
		AddEventToAction(_leftAction, ref OnLeftMovePerformed);
		AddEventToAction(_rightAction, ref OnRightMovePerformed);
		AddEventToAction(_collectAction, ref OnCollectPerformed);
		AddEventToAction(_escapeAction, ref OnEscapePerformed);
	}

	/** Updates a Vector3 variable depending on a movement input action **/
	private void UpdateVector3Movement(ref Vector3 movementInput, InputAction inputAction) {
		movementInput = inputAction.ReadValue<Vector3>();
	}

	/** Updates a bool depending on if a button is held down **/
	private void IsHoldingDownButton(InputAction inputAction, ref bool keyIsHeld) {
		keyIsHeld = inputAction.IsPressed();
	}

	/** Checks if an input action was performed **/
	private void AddEventToAction(InputAction inputAction, ref UnityEvent unityEvent) {
		if (inputAction.WasPressedThisFrame()) {
			unityEvent?.Invoke();
		}
	}


	/** Helper Methods **/

	public void EnablePlayerInput() {
		InputActions.FindActionMap(PLAYER_ACTION_MAP).Enable();
	}

	public void DisablePlayerInput() {
		InputActions.FindActionMap(PLAYER_ACTION_MAP).Disable();
	}

	public void EnableUIInput() {
		InputActions.FindActionMap(UI_ACTION_MAP).Enable();
	}

	public void DisableUIInput() {
		InputActions.FindActionMap(UI_ACTION_MAP).Disable();
	}
}