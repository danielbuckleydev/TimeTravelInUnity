# Time Travel in Unity
The code here can be used to implement a time travel mechanic or replay system in your Unity game.

# Setup
1. Attach the TimeController component to a GameObject in your scene.
2. Attach a RigidbodyTimeRecorder, TransformTimeRecorder, AudioSourceTimeRecorder, etc, to your GameObjects to have their state recorded.
3. Implement a system to pause, rewind, replay time (KeyboardTimeControls.cs can be a good start).

# Notes
There is a recorder for the Animator component in the files but it's not entirely functional.
