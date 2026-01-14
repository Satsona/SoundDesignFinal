🎯 Gameplay

Move left and right

Jump to overcome obstacles

Walk on different surfaces with unique sound feedback

Interact with environmental elements such as water

🕹 Controls

A / D or Left / Right Arrow – Move

Space / W – Jump

🔊 Sound Design

Sound plays an important role in this project and is used to give feedback to both gameplay and UI interactions.

🎵 Background Music

Plays automatically when the scene starts

Loops continuously

Uses 2D audio

👣 Footstep Sounds

Wood Surface: Looping wood walking sound

Sand Surface: Looping sand walking sound

Footstep sounds:

Play only while the player is moving

Stop when the player stops or jumps

Change dynamically based on surface type

🦘 Jump Sound

Plays once each time the player jumps

Does not loop

Stops footstep sounds when triggered

🌊 Water Sound

Plays once when the player enters a water trigger

Implemented using OnTriggerEnter2D

🖱 UI Sounds

UI buttons play a single click sound when pressed

Sounds trigger once per button press

Used for menus and UI interactions

Implemented using Unity UI Button events and AudioSource components
