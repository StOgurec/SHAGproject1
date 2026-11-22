============================================================
  CONFIGURE NEW INPUT SYSTEM FOR CHARACTER MOVEMENT
============================================================

------------------------------------------------
  1. ENABLE THE INPUT SYSTEM
------------------------------------------------
  1.1  Open Window -> Package Manager
  1.2  Confirm that "Input System" is installed
  1.3  Open Edit -> Project Settings -> Player -> Other Settings
  1.4  Set "Active Input Handling" = "Input System Package (New)" or "Both"
  1.5  Restart the Editor if Unity requests it

------------------------------------------------
  2. CONFIGURE THE MOVE INPUT ACTION
------------------------------------------------
  2.1  Open Assets/InputSystem_Actions.inputactions (or create an Input Actions asset from the Project window)
  2.2  Open the Player action map and select the Move action (or create an action map named "Player" and an action named "Move")
  2.3  Set "Action Type" = Value
  2.4  Set "Control Type" = Vector2
  2.5  Add a "2D Vector Composite" binding for keyboard movement: Up = W, Down = S, Left = A, Right = D
  2.6  Optionally add another 2D Vector Composite for the arrow keys
  2.7  Add a <Gamepad>/leftStick binding if gamepad movement is needed
  2.8  Confirm the Player/Jump action is a Button with a Space binding (the provided asset already has this)
  2.9  Confirm the Player/Salute action is a Button with a Q binding
  2.10 Save the Input Actions asset

------------------------------------------------
  3. CONFIGURE THE CHARACTER PREFAB
------------------------------------------------
  3.1  Open Assets/Lectures/HumanoidAnimation/Prefabs/Character in Prefab Mode
  3.2  Confirm the root object has a Character Controller component
  3.3  Select the Player Controller component
  3.4  Assign Player/Move, Player/Jump, and Player/Salute to their action reference fields
  3.5  Set "Move Speed" and "Jump Height" as desired
  3.6  Apply the prefab changes

------------------------------------------------
  4. TEST MOVEMENT
------------------------------------------------
  4.1  Add the Character prefab to a scene with a floor (or open NewInputSystemDemo scene)
  4.2  Enter Play mode
  4.3  Use W/A/S/D or the configured bindings to move along world X/Z; the character faces the movement direction
  4.4  The walking animation plays while moving; press Q to salute (movement interrupts the salute and starts walking)
  4.5  Press Space (or the configured gamepad button) to jump while grounded
  4.6  Adjust "Move Speed" and "Jump Height" in the prefab if needed