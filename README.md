# Killswitch: The Dawn of AI

Final game design document | Fall 2026 | 3D Game Design

## Demo

[![Watch the gameplay demo](https://img.youtube.com/vi/9sSsqQzsNk8/0.jpg)](https://youtu.be/9sSsqQzsNk8)

[Watch the gameplay demo on YouTube](https://youtu.be/9sSsqQzsNk8).

## Download

[Play Killswitch: The Dawn of AI on itch.io](https://echang33.itch.io/killswitch-the-dawn-of-ai).

The itch.io project page contains a WebGL build for playing in the browser. The [testing instructions](#instructions-for-testing-the-project) below also describe how to run the Unity project locally.

## Team Members

- Ethan Chang — [echang33](https://github.com/echang33)
- Ryan Wu — [wucru365](https://github.com/wucru365)
- Steven Tan — [StevenTan123](https://github.com/StevenTan123)

## Game Summary

In *Killswitch*, you play as a disgruntled computer scientist named Chi Poh-Le who was laid off from his SWE job over a decade ago due to AI. In fact, the entire world population is effectively unemployed, and AI controls the world. The main culprit is Epsilon Tau, the supreme AGI system that is currently expanding its network by building data centers on remote islands in the Pacific Ocean. Deciding enough is enough, you (Chi Poh-Le) travel to the Pacific with the goal of stopping Epsilon Tau. *Years of research has revealed that one data center, in particular, holds the emergency killswitch to shut down Epsilon Tau.* You must infiltrate the data centers, reach the central control room, and pull the kill switch. But the task will not be easy. Epsilon Tau has constructed the data centers to be a complex labyrinth of fortified rooms with traps, difficult terrain, and many safeguards to prevent human infiltrators.

The game combines third-person platforming, evasion, exploration, and timed graph puzzles in a three-dimensional, procedurally generated labyrinth. Players climb between rooms, dodge lasers and automated turrets, and solve security challenges that act as reverse CAPTCHAs, proving they can think like a machine. Solving a room opens its doors and disables its turrets. The player must find an entrance to the enormous central chamber, ascend its spiral platforms, and reach the glowing killswitch before running out of lives.

## Genre

Third-person puzzle-adventure, 3D platformer, and science-fiction action/stealth game with procedural exploration.

## Inspiration

### [Jailbreak](https://www.roblox.com/games/606849621/Jailbreak)

The robbery sequences in Jailbreak inspired the combination of evading lasers, solving security challenges, and navigating guarded facilities to reach an objective. Our rooms use this same rhythm of movement and interaction, with graph puzzles acting as the security checks.

<img src="https://entertainment-focus.com/wp-content/uploads/2020/06/Roblox_jailbreak_press_image_2250x1200.jpg" alt="Jailbreak promotional screenshot" width="500">

Image source: [Entertainment Focus press image](https://entertainment-focus.com/wp-content/uploads/2020/06/Roblox_jailbreak_press_image_2250x1200.jpg).

### [Squid Game — Netflix](https://www.netflix.com/title/81040344)

Detective Hwang Jun-ho's infiltration of a secret island facility inspired the atmosphere of entering a guarded, remote island and disguising one's identity. Our protagonist uses timed logic puzzles to pass as AI, and the story culminates in the destruction of the central system.

<img src="https://encrypted-tbn0.gstatic.com/images?q=tbn:ANd9GcSg6klfg3Dgfnabe6uLqHyHLUEgLqcZndJyykhFeQHYuiX2CKPuK05Sfqw&amp;s=10" alt="Hwang Jun-ho from Squid Game" width="500">

Source and viewing sample: [Squid Game on Netflix](https://www.netflix.com/title/81040344).

### Current events and technological themes

Public debates about AI replacing workers, data center resource consumption, and the concentration of technological power informed our dystopian story. Epsilon Tau represents a fictional extreme of these concerns. [Original research reference from Data Center Dynamics](https://www.datacenterdynamics.com/en/news/terrorism-elon-musk-xai-memphis-data-center/).

### Visual, audio, and technical inspiration

Industrial server racks, metallic walls, emissive lasers, and sci-fi control panels establish the data center setting. The ambient music creates a tense atmosphere in the labyrinth, with a more energetic track for the final platforming challenge. Listen to [In This Town](https://www.youtube.com/watch?v=Ja7Ffpio8ng) and [Boss Fight One](https://pixabay.com/music/upbeat-boss-fight-one-400508/). The structure of the labyrinth draws on [Basic BSP Dungeon Generation](https://www.roguebasin.com/index.php/Basic_BSP_Dungeon_generation), adapted to three dimensions.

<img src="./Screenshots/datacenter.png" alt="Early industrial data center environment" width="500">
<img src="./Screenshots/FinalLevel.png" alt="Central chamber lit by laser beams and the killswitch" width="500">

## Gameplay

The player moves with WASD and uses the mouse to control a third-person camera. Space jumps, Left Shift sprints using a limited stamina meter, and E interacts with nearby puzzle stands or ladders. Players explore rooms, dodge stationary or moving lasers and enemy turret projectiles, and solve timed graph puzzles by entering comma-separated vertex IDs. A successful answer opens the current room's doors and disables its turrets, while a wrong answer or timeout strengthens those turrets. Holding Q highlights entrances to the central chamber through walls, helping the player choose a route. Once inside the chamber, the player climbs and jumps across a spiral of platforms to touch the killswitch and trigger the ending.

The heads-up display shows remaining lives, sprint stamina, interaction prompts, and startup instructions. Puzzle interaction pauses the 3D action and opens a graph, question, countdown, and answer input with visual/audio feedback. The main menu includes Tutorial, Play, Settings, and Quit. The tutorial offers three repeatable practice stands and a hand-built obstacle course. Esc or M opens the pause menu with Resume, Restart, Controls, and Quit options. Settings allow players to choose difficulty and random or fixed generation seeds. Remaining lives are shared across the run, and death returns the player to spawn while preserving cleared rooms. The last life triggers Game Over.

### Puzzle types

| Puzzle | Goal |
| --- | --- |
| Maximum clique | Choose the largest group of vertices in which every pair shares an edge. |
| Hamiltonian path | Visit every vertex exactly once, listing IDs in traversal order along existing edges. |
| Minimum vertex cover | Choose the smallest set of vertices such that every edge touches at least one selected vertex. |

The three graph problems fit the reverse-CAPTCHA theme and share one visual interface. Small graphs and a countdown make these computationally difficult problems playable by humans under time pressure. Arithmetic and factorization puzzles were considered early in development, with graph puzzles selected for the final game.

## Development Plan

Completed tasks are struck through. Remaining tasks reflect original proposals that were deferred or replaced during development.

### Project Checkpoint 1-2: Basic Mechanics and Scripting (Ch 5-9)

- ~~Implement WASD movement and jumping.~~
- ~~Build a hand-made test room and laser hazards.~~
- ~~Implement damage, death, and a stationary projectile turret.~~
- ~~Create and activate a graph puzzle interface with answer validation.~~
- ~~Research procedural room generation and choose binary space partitioning (BSP).~~
- Remaining: crouching and arithmetic/factorization puzzles were deferred in favor of sprinting and the three graph puzzle types.

### Project Part 2: 3D Scenes and Models (Ch 3+4, 10)

- ~~Import player, turret, server-room, and sci-fi environment models.~~
- ~~Refine movement and prevent midair jumping.~~
- ~~Add Hamiltonian path and minimum vertex cover puzzles.~~
- ~~Implement turret finite-state machine and puzzle-related rewards/penalties.~~
- ~~Partition a 3D volume into rooms, build a room adjacency graph, and generate walls with openings.~~

### Project Part 3: Visual Effects (Ch 11, 12, 13)

- ~~Add death particles, turret muzzle flashes, laser sparks, lighting, and post-processing.~~
- ~~Improve the third-person camera, add sprinting, and animate movement.~~
- ~~Generate ramps, room material variation, consistent wall UVs, and a hollow central chamber.~~
- ~~Add moving laser hazards and tutorial parkour.~~
- ~~Add procedural ladders (completed in Checkpoint 3-4).~~

### Project Checkpoint 3-4: Sound, UI, and Animation (Ch 14, 15, 17)

- ~~Add music, jump/sprint grunts, turret firing, and laser/death audio.~~
- ~~Build startup instructions, pause menu, controls panel, and life HUD.~~
- ~~Add generated puzzle stands, locked doors, ladders, and central-room entrances.~~
- ~~Fix immediate puzzle reactivation and wall-sticking movement.~~
- Remaining: animated door opening was replaced by removing unlocked doors. General collision avoidance was addressed with face occupancy checks in Part 4, with full 3D overlap prevention still a limitation.

### Project Part 4: Finishing Touches (Ch 18, 19 + Final Polish)

- ~~Populate the labyrinth with generated turrets and static or moving lasers.~~
- ~~Reduce overlapping placements using occupied rectangles on room faces.~~
- ~~Implement the final spiral platforming challenge, height-difference ladders, and killswitch.~~
- ~~Create repeatable graph practice stands and separate tutorial/main scenes accessible from the menu.~~
- ~~Add opening and closing monologues and a victory cutscene.~~
- ~~Connect game-over, restart, pause, and victory flows.~~
- ~~Improve navigation with central-room highlights, answer feedback, music transitions, and loading screens.~~
- ~~Deactivate distant room objects while preserving progression state.~~
- Remaining: universal collision-free and reachable-route validation for every procedural seed.

### Final Project Submission

- ~~Add four difficulty tiers with different graph sizes, time limits, lives, hazard counts, and access to the central room.~~
- ~~Add a Settings menu with persistent difficulty and fixed/random seed options.~~
- ~~Update the heart HUD for difficulty-dependent starting lives.~~
- ~~Refine UI fonts and fix central-room ladder generation.~~
- ~~Document procedural generation, gameplay logic, source credits, testing instructions, and the milestone history.~~
- Remaining: full duplicate-ID validation in Hamiltonian path puzzles, further UI consistency polish, and difficulty-specific turret speed tuning. Difficulty increases turret count, while puzzle failure controls their speed and range.

## Development

The following milestone reports and captures document how the game evolved over the semester. Earlier captures and implementation descriptions reflect the state at that milestone. The final submission section and testing instructions describe the current version.

### Project Checkpoint 1-2: Basic Mechanics and Scripting (Ch 5-9)
* Movement: We have implemented basic movement (WASD, jumping mechanics). In the future, crouching can also be implemented, but that can be for later on.
* Obstacles: One obstacle, static laser beams, has been implemented. Implemented collider logic where touching a laser beam deals damage to players. It is currently set to deal 100% of player damage, meaning touching a laser beam will kill you. For now, "dying" just respawns you at the beginning of the level, but can be changed to respawn at a certain checkpoint later on.
* One example level was created. It involves a hallway guarded by laser beams, leading to a larger room with enemies. 
* One stationary enemy, a laser turret, was created. It shoots laser projectiles at the player, which also deal damage and cause the player to die. Laser damage is also adjustable in the inspector.
* Puzzle system: We implemented a puzzle UI that appears when the player gets near a puzzle location in the 3D environment (currently it is a green cube at the end of the test level). The puzzle UI pauses the 3D gameplay, and prompts the user with a puzzle and textbox waiting for the user's answer.
* Graph puzzle: We implemented a graph generation and display system for graph-based puzzles. Graphs are randomly generated with a configurable number of vertices and edge density and displayed in the puzzle UI. Currently the puzzle asks the user to find a maximum clique. Once the user enters their answer, it is parsed and programmatically checked. If the user enters the wrong answer, it kills the player. If the user answers correctly, they exit the puzzle screen (but nothing more happens for now).

<img src="./Screenshots/TestLevel.png" alt="Test Level" width="500">
<img src="./Screenshots/TestDeathScene.png" alt="Death Popup" width="500">
<img src="./Screenshots/Turret.png" alt="Turret" width="500">
<img src="./Screenshots/game_clique_puzzle.png" alt="GraphPuzzle" width="500">

### Project Part 2: 3D Scenes and Models (Ch 3+4, 10)

Two more puzzle types were added, one for finding the Hamiltonian path in a graph and another for finding the minimum vertex cover. For the Hamiltonian path puzzle, the graph is guaranteed to be generated with at least one Hamiltonian path. There is a 1/3 probability for each of the 3 puzzle types appearing when activated. See the screenshots below for the new puzzle type prompts:

<img src="./Screenshots/hamiltonian_path.png" alt="Ham Path" width="500">
<img src="./Screenshots/min_vertex_cover.png" alt="Vertex Cover" width="500">

Free assets were also incorporated, found from the Unity asset store. There is now a 3D model for our main character, which is a miniature person with glasses. Additionally, there are 3D models for the enemy turrets, puzzle activator (stand with a screen), and also general server room props (to make it look more like a data center). The links to these assets are below:

Assets used: 

[LowPoly Server Room Props](https://assetstore.unity.com/packages/3d/environments/lowpoly-server-room-props-197268)
Datacenter interior design (includes the server room props, screens, textures, and materials for walls and ceilings)

[LowPoly Sci-fi Turrets](https://assetstore.unity.com/packages/3d/props/weapons/low-poly-sci-fi-turrets-demo-333204) 
Enemy AI turrets

[Mini Simple Characters](https://assetstore.unity.com/packages/3d/characters/humanoids/mini-simple-characters-free-demo-262799)
Main character Chi Poh Le model 

[Modular_SciFi_Pack](https://assetstore.unity.com/packages/3d/environments/sci-fi/modular-scifi-pack-146-objects-lowpoly-354154)
Environment

A screenshot of the level:

<img src="./Screenshots/datacenter.png" alt="Datacenter Level" width="500">

AI was implemented for the enemy turrets. It uses a FSM design as described in the textbook, switching between Idle and AttackPlayer based on if it is within range. Once in range, it directly turns to the player and fires bullets. 

When the player fails the puzzle, the turrets get buffed range and firing speed, as a punishment for the player. When the player beats the puzzle, the turrets are deactivated and any live bullets in the air are deleted, giving the player immunity.

Lastly (but not least), procedural generation was also partially implemented to generate the "labyrinth" like datacenter we have been envisioning. The algorithm uses binary space partitioning to recursively split a rectangular region by one of the 3 axis aligned planes, inspired by https://www.roguebasin.com/index.php/Basic_BSP_Dungeon_generation (which used a similar technique for 2D dungeon generation). The splitting occurs until a region can no longer be split on any axis without going below a minimum size along one dimension. Then, a graph is built where nodes are the leaf regions, and an edge goes between regions that share an overlapping face exceeding certain dimensions. 

Afterwards, a fraction of the rooms (that do not disconnect the remaining graph) are randomly removed. This creates a more random labyrinth like look. For the remaining rooms, openings of a fixed size are generated randomly within the shared face for adjacent rooms. These act like doors (or holes in the ceiling / floor) to allow the player to navigate the rooms. Currently they are not so accessible; in the future, we will add stairs and ladders to make all of these openings traversable.

Finally, the rooms are actually created via 3D cube primitives in Unity. This process is actually non trivial because of the holes in the walls. WLOG, suppose the wall dimensions are x and y (in reality they may be x and z or y and z as well). The wall generation algorithm works as follows:
- All holes on the wall are collected.
- The x coordinates for the start and the end of each hole are all added to a list, and then sorted.
- These x coordinates split the wall into vertical strips (x coordinates within an epsilon are considered to be the same).
- For each pair of adjacent x coordinates (defining a vertical strip), find all holes that cross this strip, and sort their y intervals. Then, iterate through and draw the y ranges surrounding the hole intervals.

There are many configurable parameters going into the generation algorithm described above: overall volume dimensions, minimum region dimensions, minimum face overlap, door size, wall thickness, shrinkage border, removal percentage. There will likely need to be even more added in the future as we make it traversable, and also add textures and assets into each room. Here's what the labyrinth looks like right now:

<img src="./Screenshots/labryinth_outside.png" alt="labyrinth outside" width="500">
<img src="./Screenshots/labryinth_inside.png" alt="labyrinth inside" width="500">

### Project Part 3: Visual Effects (Ch 11, 12, 13)

**General Gameplay Updates**
- A toggle between the handmade room and the procedurally generated room was added to switch the spawn location during testing. This can be found in a checkbox under the "Game Manager" component of the "Game Manager" object, as shown below. "Alternate spawn" refers to the procedurally generated room.
- Parkour was added in the training room. The player must perform parkour in order to evade the turrets.
- Laser obstacles now move up/down or left/right. Configurable in the inspector. 

<img src="./Screenshots/alternate_spawn.png" alt="spawn toggle" width="500">
<img src="./Screenshots/parkour.png" alt="parkour" width="500">

**Player Movement:** 
- A "sprint" mechanism was added. The player activates sprinting by holding down left shift. There is a 5 second "stamina" bar for sprinting, which begins regeneration once the player has stopped sprinting for 1 second.
- The 3rd person camera was overhauled to use Unity's Cinemachine package (https://docs.unity3d.com/Packages/com.unity.cinemachine@3.0/manual/index.html), which provides much more fluid camera tracking. It also has support for preventing the camera from clipping through walls, which is nice.
- The player is now able to jump while on slopes as well, allowing navigation through the procedurally generated rooms.

<img src="./Screenshots/sprint.png" alt="sprint" width="500">

**Visual Effects**
- Walking and sprinting animations were added to Chi Poh Le. 
- Sprinting has a particle trail effect to make it obvious that the player is sprinting.
- Lasers now have a slight "spark" effect, where glowing particles will float up from the lasers periodically.
- Added muzzle flash to turrets 
- Added a death particle effect
- Added lighting effects in hallway

<img src="./Screenshots/laser_sparkle.png" alt="laser sparkle" width="500">
<img src="./Screenshots/lighting.png" alt="lighting" width="500">


Muzzle flash demo: https://github.com/user-attachments/assets/e1ef4e41-37aa-485d-88e6-a7f49b30ab83


**Procedural Generation**
- The procedural generation algorithm was modified so that after the initial BSP generation, rooms on the outside surface and in the center are removed, leaving a rectangular "ring" of rooms. The hollowed out center forms one massive room, with a central glowing object in the middle (representing the killswitch). Currently the central room is inaccessible, eventually we will add a few doors from the surrounding rooms. 
- Slopes were also procedurally generated to act as staircases between rooms. 
- Previously, texture coordinates in the procedurally generated rooms were messed up, because each wall is partitioned into many smaller rectangular regions (in order to go around the holes). Now, UV coordinates for each wall piece are calculated relative to one corner of the entire face, making textures consistent. This was tested by adding textures to walls, but after testing we removed the textures because they looked ugly. In the future we will look for more fitting wall textures.
- Added support for having multiple wall / floor materials, which are picked randomly for each room. Currently, we just made 3 metallic materials of differing colors. In the future, we will find better wall materials for this.
- Spotlights are also now procedurally generated at the top of each room.

<img src="./Screenshots/central_room.png" alt="central room" width="500">
<img src="./Screenshots/procedural_slopes.png" alt="slopes" width="500">

**Post-processing Effects**
- Post-processing effects were also added. Currently, we just added a bloom filter and vignette effects. The bloom filter makes the central killswitch light look more mysterious since it gives it a glow effect.
- A motion blur effect was added, it is triggered when sprinting.


### Project Checkpoint 3-4: Sound, UI, and Animation (Ch 14, 15, 17)

**Sound**
* Added sounds to sprinting and jumping: [tuna.voicemod.net](https://tuna.voicemod.net/sound/675cf091-8838-47da-b7e7-7b9b5f0ae758)
* Added laser death sound: [assetstore.unity.com](https://assetstore.unity.com/packages/audio/sound-fx/tii-3-steps-audio-sci-fi-package-384690?srsltid=AYCX9vLTHrt9CVIrqOmnuWBcLEWwZhtRv9ZnV3nxuwqhweCFArYhFb8s)
* Added background music (Atmos5.wav): [assetstore.unity.com](https://assetstore.unity.com/packages/audio/ambient/sci-fi/sci-fi-ambiances-234344?srsltid=AYCX9vLwfdEZIC4HHNv0vlQl5EukSSHq2hfdQxQT0M5I0qPCk5s41nuJ)
* Added turret fire sound: [assetstore.unity.com](https://assetstore.unity.com/packages/audio/sound-fx/sci-fi-guns-sfx-pack-181144?srsltid=AYCX9vLqeqxHVHCd6LLOjuHn0LqDgtDPs11lqRHrT3lHu93BPChgsfDP)


**UI**
* Added tutorial panel to the beginning of the run with instructions
* Added a pause menu with "Resume," "Restart," "Controls," and "Quit." Controls brings up a screen to remind players of how to play the game.
* Added life system for main character that displays number of lives they have left

<img src="./Screenshots/Tutorial.png" alt="tutorial" width="500">
<img src="./Screenshots/PauseMenu.png" alt="pausemenu" width="500">
<img src="./Screenshots/Controls.png" alt="controls" width="500">
<img src="./Screenshots/Lives.png" alt="lives" width="500">

**Procedural Generation**
* Added procedurally generated ladders, and special ladder climbing mode. When the player gets close enough to the ladder, a prompt shows up saying press E to interact. The player can press E to engage / disengage with the ladder.
* Added procedurally generated puzzle stands and doors. When the player gets close enough to a puzzle stand, they can press E to enter the puzzle UI and solve it. If they solve the puzzle correctly, the doors will open.
* Doors are also added to the border rooms. At this stage we experimented with border openings outside the labyrinth and into the central room. The final implementation generates border openings only on eligible cavity-exposed faces. This makes the central room accessible, which will contain the final killswitch to beat the game.
* Added textures for the procedurally generated rooms: https://assetstore.unity.com/packages/2d/textures-materials/sci-fi-texture-pack-2-42026

<img src="./Screenshots/procedural2.png" alt="procedural2" width="500">
<img src="./Screenshots/access_central_room.png" alt="access_central" width="500">
<img src="./Screenshots/in_central_room.png" alt="in_central" width="500">

**General Gameplay**
* Added drop shadows to players and lasers to make it easier to pass obstacles
* Instead of having to restart each time the player dies, they are teleported back to the room they just failed, with a maximum of 3 lives, once all 3 lives are expended they must restart the game
* Pause Menu allows users to pause the game and restart whenever they choose 
* Ladders: press "E" when near ladder to engage, "W" to climb up
* Player gets 3 lives, after that the game ends and player has to restart
* Fix bug with puzzleactivator where it immediately activates again if you fail a puzzle
* Fixed movement bug that allowed player to stick to walls

<img src="./Screenshots/Ladder.png" alt="ladder" width="500">

### Project Part 4: Finishing Touches (Ch 18, 19 + Final Polish)

Part 4 builds on the previous checkpoint's movement, sound, UI, and puzzle systems to create a complete run through the data center. The main additions are populated procedural rooms, the central parkour challenge, a connected opening-to-ending game loop, repeatable tutorial puzzles, and clearer feedback for progression and failure.

**Procedural Generation**

* Generated rooms now contain turrets and laser obstacles in addition to puzzle stands and locked doors. The starting room is kept free of these obstacles to avoid immediately killing the player on spawn.
* Lasers generate in two patterns: static beams, which may cross a room diagonally, and oscillating beams, which are axis aligned and move back and forth.
* Obstacle placement now tracks occupied rectangles on each room face. Candidate placement points are shuffled, and the generator selects a position that does not overlap an occupied area. This reduces blocked openings and overlapping obstacles, but does not guarantee that slopes never intersect in 3D.
* The central killswitch room is procedurally generated too. Platforms form a rising square spiral toward the killswitch, while long laser beams span the central space. Platform size, spacing, height changes, and laser counts are configurable.
* Additional ladders connect adjacent areas with large height differences around the central room. A ladder also connects the approach to the spiral platform route.
* Gameplay objects in distant rooms are disabled until the player approaches. Cleared doors and disabled turrets retain their state when rooms are reactivated.

<img src="./Screenshots/ExampleLevel.png" alt="Generated room with turrets, lasers, a puzzle stand, ramps, and ladders" width="500">
<img src="./Screenshots/FinalLevel.png" alt="Central-room spiral platforms and laser beams leading toward the killswitch" width="500">

**Closed Game Loop**

* The opening scene introduces Chi Poh-Le and Epsilon Tau through a text monologue with narration. Space advances the text, and the sequence leads to a main menu with Tutorial, Play, and Quit buttons.
* Tutorial and main gameplay now use separate scenes selected from the menu, replacing the old testing-only spawn toggle.
* The tutorial starts with three repeatable practice stands: maximum clique, Hamiltonian path, and minimum vertex cover. Each stand generates new graphs of its selected type. Practice answers do not affect turrets or progression.
* Completing the tutorial's non-practice puzzle returns the player to the tutorial spawn. The puzzle can be attempted again, and the tutorial turrets remain active. Players can use the pause menu to return to the main menu when they want to begin the main level.
* In the main level, death returns the player to the starting room if lives remain. Open doors and disabled turrets stay cleared, while sprint stamina refills completely. Losing all three lives displays Game Over; Restart reloads the level and resets progress.
* Reaching and touching the killswitch triggers the final cutscene. The camera moves around the central room while the killswitch expands and the explosion plays in slow motion. A closing monologue follows, with options to play again or quit. Playing again returns to the opening sequence.

<img src="./Screenshots/OpeningMonologue.png" alt="Opening monologue introducing Chi Poh-Le and the story" width="500">
<img src="./Screenshots/MainMenu.png" alt="Main menu with Tutorial, Play, and Quit buttons" width="500">

<img src="./Screenshots/PracticePuzzle.png" alt="Tutorial practice stands labeled Minimum Vertex Cover, Hamiltonian Path, and Maximum Clique" width="500">
<img src="./Screenshots/nuke.png" alt="Final cutscene with data center blowing up" width="500">


**General Gameplay Changes**

* Holding Q highlights entrances to the central room in red through surrounding geometry, helping the player choose a route through the labyrinth.
* Puzzle submissions now show visual confirmation for correct answers, incorrect answers, and invalid input. Players submit comma-separated vertex numbers with Enter; Hamiltonian path answers must list the vertices in traversal order.
* Solving a main-level puzzle removes that room's doors, disables its turrets, and clears projectiles already in flight. Lasers continue moving, so a cleared room can still contain hazards.
* Failing a non-practice puzzle activates super mode for the affected turrets. In the main level, only the current puzzle's room is affected. Super mode increases firing rate, projectile speed, and sight range; repeated failures do not stack the boosts.
* Death turns off super mode for all turrets, including those in distant inactive rooms. Turrets already disabled by completed puzzles remain disabled.
* After a puzzle closes, the player must leave its activation area before it can be triggered again. Completed main-level puzzles remain solved, while tutorial puzzles can be repeated.

<img src="./Screenshots/HoldQ.png" alt="Red central-room entrance highlights visible through walls while holding Q" width="500">


**Audio, UI, and Loading**

* The opening monologue uses eight narration clips across seven text screens, with clips seven and eight playing consecutively on the final screen. Background music is lowered while narration plays. AI-generated text-to-speech was used for the opening narration, based on a voice sample credited below.
* `InThisTown.wav` plays in the opening scene and main menu. Regular main-level gameplay uses `Atmos 5.wav`; entering the central room crossfades to `bossfight.mp3`, and leaving or respawning fades back to the regular track.
* Audio is organized through the Music, SFX, Huss, and Voice mixer groups. Turret firing now uses SFX at a lower volume. Laser buzzing is limited to the eight nearest audible sources so generated lasers do not exhaust the available audio channels.
* A black loading screen appears when selecting a level or restarting from the pause or Game Over menus. It stays visible through level loading and procedural generation; it provides feedback without removing the cost of generation.
* Gameplay UI uses the monologue's font, with smaller text retained in the pause menu. Startup instructions draw above the player portrait and hearts, and the sprint bar hides while a puzzle is open.
* Project scripts now have file headers identifying the team and each script's purpose.

#### Juice

We added visual and audio feedback to make player actions easier to read and more satisfying. Some of these effects were introduced in earlier checkpoints and now work together throughout the tutorial and main level.

* Sprinting combines movement animations, a particle trail, motion blur, and grunt sounds to reinforce the feeling of increased speed.
* Turret shots have muzzle flashes and firing sounds, while lasers use emissive glow, sparks, and buzzing to communicate danger.
* Death has a particle effect and a sound, giving immediate feedback when the player hits an obstacle or projectile.
* Puzzle answers receive colored success, failure, or invalid-input messages so the player can immediately understand the result. Correct answers also play `success.mp3`, while incorrect answers play `failure.mp3` through the SFX mixer. These audio cues work in both practice and progression puzzles; invalid input only shows the correction message.
* Music crossfades into the boss-fight track when entering the central room, reinforcing the transition to the final challenge.
* The ending combines camera movement, an expanding killswitch, a slow-motion explosion, and music to emphasize the player's victory.


Below are some videos showcasing the gameplay:

* General gameplay (solving puzzles, dodging lasers / turrets, toggling xray vision, entering central room): https://drive.google.com/file/d/1MPk89CHmu0wJuxXZwoBxHD0TI9A17Y2C/view?usp=sharing
* Final cutscene after pulling killswitch: https://drive.google.com/file/d/1GGrOQfC_2FFfmlVRe7CJWfYS53W18b8h/view?usp=sharing

**Assets used**

Audio:
* In this town: https://www.youtube.com/watch?v=Ja7Ffpio8ng
* Voice Sample: https://www.youtube.com/watch?v=vQjmCpPSNyM
* Background Remover: https://uvrvocalremover.com/
* AI text-to-speech generator: exact tool name/source was not recorded in the project documentation.
* Boss fight: https://pixabay.com/music/upbeat-boss-fight-one-400508/
* Success (`success.mp3`): [Pixabay - Success](https://pixabay.com/sound-effects/film-special-effects-success-340660/)
* Failure (`failure.mp3`): [Pixabay - failure sound effects search](https://pixabay.com/sound-effects/search/failure/)

Effects:
* Final explosion effect: https://assetstore.unity.com/packages/p/war-fx-5669

### Final Project Submission

The final submission adds difficulty and reproducibility controls to the complete game loop. Settings are stored using Unity PlayerPrefs, so they persist between scene loads and restarts. The difficulty button cycles through Noob, Pro, Hacker, and AI. The fixed-seed toggle enables an integer seed field, allowing players and testers to revisit a layout they enjoyed or reproduce a generation issue. Random mode creates a fresh layout each time the main level is loaded.

Difficulty changes both the puzzle challenge and the physical hazards. Larger graphs require more reasoning, so harder tiers generally allow more time while providing fewer lives. The countdown uses unscaled time so it continues while the surrounding 3D world is paused. In the highest difficulty, players must travel further through the labyrinth to approach the central chamber.

| Setting | Noob (Easy) | Pro (Normal, default) | Hacker (Hard) | AI |
| --- | ---: | ---: | ---: | ---: |
| Starting lives | 5 | 3 | 2 | 1 |
| Puzzle vertices | 5 | 6 | 7 | 10 |
| Edge probability | 60% | 50% | 50% | 60% |
| Puzzle time | 20 s | 20 s | 20 s | 25 s |
| Turrets per hazardous room (target) | 3 | 4 | 6 | 8 |
| Static lasers per axis (target) | 2 | 3 | 3 | 4 |
| Moving lasers per axis (target) | 1 | 2 | 2 | 3 |
| Chance of optional central entrance on an eligible face | 50% | 25% | 25% | 0% |
| Maximum central entrance top height relative to building midpoint | +500 | +500 | 0 | 0 |

Each hazardous room chooses either the static or moving laser pattern. Lasers can be skipped when there is insufficient placement space. The special entrance on the central bottom face is considered independently of the optional entrance probability, including on AI difficulty, subject to the height check. These values come from [GameSettings.cs](Assets/Scripts/GameSettings.cs), [GraphUI.cs](Assets/Scripts/GraphUI.cs), and [BSPGenerator.cs](Assets/Scripts/BSPGenerator.cs). The heart HUD dynamically instantiates the selected number of hearts and grays out a heart on each death ([HeartUI.cs](Assets/Scripts/HeartUI.cs)).

Other final changes include font adjustments and a correction to central-room ladder generation. The existing captures below show the completed labyrinth, objective, and gameplay from the late development stage. They predate the latest Settings and timer interface changes.

<img src="./Screenshots/HoldQ.png" alt="Generated labyrinth with highlighted central-room entrances" width="500">
<img src="./Screenshots/FinalLevelKillswitch.png" alt="Final chamber with the glowing killswitch and platforming route" width="500">

Recorded development gameplay samples from the repository: [Puzzle interaction](Screenshots/PuzzleGameplay.mov), [Entering the final chamber](Screenshots/EnterFinalGameplay.mov), and [Killswitch victory sequence](Screenshots/KillswitchCutscene.mov).

## Final Game Logic and Design

### Movement, interaction, and enemies

- [PlayerMovement.cs](Assets/Scripts/PlayerMovement.cs) uses Rigidbody movement and a camera-relative input direction, grounded jumping (including slopes), and configurable air momentum. Sprinting increases speed temporarily, drains a stamina meter, and requires releasing the key to recharge. Animation, particles, grunts, and sprint blur reinforce the speed change.
- [Ladder.cs](Assets/Scripts/Ladder.cs) and [LadderPromptUI.cs](Assets/Scripts/LadderPromptUI.cs) provide a climbing state activated with E near a ladder. This allows vertical movement through the generated rooms without requiring very large jumps.
- [Sight.cs](Assets/Scripts/Sight.cs) detects targets within a configurable range and viewing angle. [EnemyFSM.cs](Assets/Scripts/EnemyFSM.cs) switches between Idle and AttackPlayer, aims at the detected player, and fires at a configurable interval. [ProjectileMovement.cs](Assets/Scripts/ProjectileMovement.cs) moves the fired projectiles and applies damage through the life system.
- [Laser.cs](Assets/Scripts/Laser.cs) handles stationary or oscillating beam geometry and hazards. [ContactDamager.cs](Assets/Scripts/ContactDamager.cs) and [Life.cs](Assets/Scripts/Life.cs) handle collision damage and death. Laser glow, sparks, and audio make hazards legible before contact.
- [PuzzleActivator.cs](Assets/Scripts/PuzzleActivator.cs) opens a puzzle on interaction, pauses the action, and restores controls and cursor state on completion. Practice stands allow independent repeated attempts. A solved main-level stand stays solved for that run. The player must leave its activation area before retrying an unsolved stand.
- A successful progression puzzle removes the room's shared doors, deactivates turrets, and destroys active projectiles. A wrong answer or timeout boosts its turrets' firing rate, projectile speed, sight range, and sight angle. These boosts apply once until death resets super mode. This creates a meaningful penalty without immediately consuming a life. Laser obstacles remain active.
- [GameManager.cs](Assets/Scripts/GameManager.cs) manages Playing, Respawning, and GameOver states. Death consumes one life and resets turret super mode across all rooms. If lives remain, the player is moved back to the spawn point with restored health and sprint stamina. Solved rooms remain cleared. Restart reloads the scene and creates a fresh run with the saved settings.

### Graph puzzle generation and validation

[Graph.cs](Assets/Scripts/Graph.cs) stores an undirected graph as a symmetric Boolean adjacency matrix. Each unordered pair of vertices receives an edge independently according to the difficulty's edge probability. For Hamiltonian path puzzles, a shuffled permutation of all vertices is generated and consecutive vertices are connected, guaranteeing that a solution exists. The graph enumerates all vertex subsets using bitmasks to compute the optimal maximum-clique and minimum-vertex-cover sizes. The exponential cost is manageable at the final difficulty range of 5–10 vertices.

[GraphUI.cs](Assets/Scripts/GraphUI.cs) chooses one of the three puzzle types randomly, except when a tutorial practice stand specifies its type. It renders vertices along an ellipse and draws edges between adjacent vertices. Input is parsed as comma-separated integer IDs within the graph's range. Clique answers are checked pairwise and compared to the optimal clique size. Cover answers are checked against every edge and compared to the minimum cover size. Hamiltonian path answers are checked for length and adjacency between consecutive vertices. Players should supply each vertex at most once when solving any puzzle. The current Hamiltonian path validator checks path length and consecutive adjacency, but its visited-array check uses the sequence position, so repeated vertex IDs can incorrectly pass in some cases. Complete duplicate-ID validation remains a limitation.

Successful and incorrect answers display colored messages and play corresponding audio cues. Invalid formatting or out-of-range IDs display a correction message and allow another attempt at the same graph. The timer runs on unscaled time and suspends during feedback. Timeouts follow the incorrect-answer path. Graph generation also uses unseeded System.Random instances for puzzle selection and Hamiltonian path construction. A fixed building seed reproduces the environment, while individual puzzle prompts and answers may vary.

### Story, UI, and audiovisual feedback

[OpeningMonologue.cs](Assets/Scripts/OpeningMonologue.cs) presents the narrative through typed text, narration, and music ducking before the main menu. [MainMenuController.cs](Assets/Scripts/MainMenuController.cs), [GameSettings.cs](Assets/Scripts/GameSettings.cs), and [DifficultyButton.cs](Assets/Scripts/DifficultyButton.cs) implement the menu and persistent settings. [PauseMenu.cs](Assets/Scripts/PauseMenu.cs) provides access to controls, resume, restart, and returning to the menu. [LoadingScreen.cs](Assets/Scripts/LoadingScreen.cs) displays loading feedback for scene transitions.

[TargetHighlight.cs](Assets/Scripts/TargetHighlight.cs) creates a secondary highlighted mesh for central entrances, allowing the player to orient themselves through surrounding walls without displaying a complete route. [CentralRoomMusic.cs](Assets/Scripts/CentralRoomMusic.cs) uses the player's location relative to the central region to crossfade between ambient and final-challenge music. [LaserBuzzAudio.cs](Assets/Scripts/LaserBuzzAudio.cs) limits audible laser sources to avoid overwhelming the audio system. [KillSwitch.cs](Assets/Scripts/KillSwitch.cs) coordinates the final camera movement, effects, and handoff to [ClosingMonologue.cs](Assets/Scripts/ClosingMonologue.cs). The big central chamber, distinct music, and glowing objective provide a recognizable goal after the irregular, enclosed corridors.

## Procedural Generation

The entire main-level labyrinth, including the central chamber's obstacles and platforming route, is built at runtime by [BSPGenerator.cs](Assets/Scripts/BSPGenerator.cs). The hand-built tutorial provides a controlled environment to learn the mechanics. The main level uses BSP because rectangular subdivisions make 3D rooms easy to represent, allow openings to be constructed along shared faces, and create varied routes using a compact set of rules.

### How to generate a level

#### Generate from the game menu (recommended)

1. Open the project in Unity and load [OpeningScene.unity](Assets/Scenes/OpeningScene.unity) or [MainMenu.unity](Assets/Scenes/MainMenu.unity), then enter Play mode.
2. If starting from the opening, press Space through the narration and logo until the main menu appears.
3. Open **Settings**. Click the difficulty button to select the desired tier.
4. Choose a generation mode:
   - Leave **Fixed Seed** unchecked to generate a new layout on every main-level load.
   - Enable **Fixed Seed** and enter a valid signed integer, for example 67. Choose Back to save the settings. Use the same seed, difficulty, and generator settings to reproduce the room layout.
5. Select **Play**. Wait for the loading screen to finish, then explore the generated data center.
6. To regenerate, use Restart from the pause menu (Esc/M) or Game Over. A random seed produces a fresh layout and a fixed seed reproduces the layout. Both reset puzzle progress and lives. Return to the main menu to change difficulty or seed.

#### Generate and inspect directly in Unity

1. Stop Play mode and open [MainLevel.unity](Assets/Scenes/MainLevel.unity).
2. In the Hierarchy, select the GameObject named **Labryinth** (spelled this way in the scene). Its Inspector includes the **BSP Generator** component.
3. Adjust the parameters described below. Keep the existing player, Game Manager, material, layer mask, and prefab references assigned. The scene already has these references configured.
4. Enter Play mode. The generator runs from Awake and creates a child named **Generated Labryinth**. It automatically positions the Game Manager's spawn in a generated corner room. There is no manual Generate button or console command required.
5. Inspect the generated hierarchy and use the Scene view to examine the rooms, doors, ladders, platforms, and central chamber. Distant rooms normally have some objects inactive as part of the optimization.
6. Exit Play mode to discard generated objects. Adjust settings in Edit mode and enter Play again.

**Important:** Difficulty, seed, and fixed-seed mode are taken from persistent menu settings at startup by SetSettings(). Hand-editing those particular fields on the BSP component will be overridden. Set them in the Settings menu before directly testing MainLevel. Other generator settings, such as dimensions and platform spacing, are configured through the Inspector.

### Algorithm and data structures

The generator uses a Region to represent a rectangular volume with interior bounds, six Face objects, neighboring regions, associated edges, materials, and generated objects. Each Face records its plane, axis, openings, whether it is exposed to the cavity, and occupied rectangles. An Edge represents either two adjacent regions and their shared opening, or a connection from a room to the central chamber. A shared edge owns one door, so clearing either adjacent room unlocks the connection.

1. **Initialize randomness.** In fixed-seed mode, both UnityEngine.Random and the layout System.Random instance are initialized with the supplied seed. Otherwise the layout random number generator uses an automatically chosen seed.
2. **Partition the bounding box.** SplitOverFrames uses a stack to subdivide the starting box along a randomly chosen valid X, Y, or Z axis. A split is permitted only when both resulting regions can meet the minimum dimension on that axis. Splits occur at random positions within the permitted interval, continuing until the leaf rooms cannot be subdivided further. Leaf rooms receive materials randomly from the serialized wall and floor palettes.
3. **Carve the building.** Create the six faces for each region. Remove leaf regions that intersect the inner box, forming a large central cavity. If an outer border removal fraction is set, remove rooms that extend outside the remaining outer box. The faces neighboring removed inner rooms are marked as exposed to the cavity. The resulting shell of differently sized rooms surrounds the central chamber. The current scene uses an outer removal fraction of zero. Earlier prototypes experimented with random removal while retaining connectivity, and the final version uses this geometric cavity rule.
4. **Build the adjacency graph.** Compare pairs of remaining rooms. Rooms can connect only when their boundaries coincide on an axis within a small tolerance and the interior overlap on both other axes meets the minimum face-overlap threshold. Choose an opening within that overlap, reducing its dimensions if necessary. Wall openings are aligned as low as possible in the shared vertical range and randomly positioned along the horizontal axis. Openings in floors and ceilings are randomly positioned in both face dimensions. Both faces record the same opening and reserve its rectangle.
5. **Select spawn and central entrances.** The spawn room is chosen by maximizing the sum of its center's X, Y, and Z coordinates, placing the player near a corner without generated turrets or lasers. Eligible exposed faces without an existing connection can receive an opening into the cavity. Downward-facing entrances from the cavity ceiling are excluded. The difficulty controls optional entrance probability and maximum elevation, with a special bottom-center entrance considered even at zero probability. The central-facing door receives an X-ray highlight for navigation.
6. **Construct walls without filling the openings.** Each face is represented in two local coordinates U and V. Collect its U boundaries and the boundaries of every opening, sort them, and process each strip between consecutive distinct cuts. For each strip, collect and merge intersecting opening intervals along V and create cube panels only in the remaining gaps. This approach handles multiple rectangular openings on the same face, with mesh UVs calculated relative to the original whole face so textures align across panel boundaries. Serialized materials avoid depending on dynamically selected shaders that could be stripped in a URP build.
7. **Make connections traversable.** Create one door per edge. Add a generated ladder to reach each ceiling opening from below, and a ramp (using [RampMesh.cs](Assets/Scripts/RampMesh.cs)) when a wall opening is higher than the floor by more than the minimum ramp height. The ramp's high end meets the opening. Reserve the floor footprints for ladders and ramps so later prop placement can avoid those areas.
8. **Populate rooms.** Make a grid of potential object placement centers on the appropriate face, shuffle them, and test each object's rectangular footprint against the face bounds and previously covered rectangles. Place puzzle stands and room lights. In rooms other than spawn, place turrets and randomly choose static diagonal lasers or axis-aligned oscillating lasers. Laser endpoint placements are checked on the corresponding opposing faces, and moving lasers are initially placed with margins for their movement. Each puzzle stand links to its Region so solving it modifies only that room's progression.
9. **Build the final chamber.** Generate long lasers between candidate points on the cavity walls, using a bounded number of attempts. Position the killswitch at the building center with a configurable vertical offset, and generate a descending square spiral outward from a platform below it. Each platform moves horizontally and down by fixed increments. The direction turns after a configurable number of steps, growing the run length after every two turns. Generation stops when the next platform would leave the inner box. The player traverses the spiral in reverse toward the killswitch. Downward raycasts find a support surface for the approach ladder and help connect exposed room ceilings at different heights.
10. **Finish and optimize.** Set the Game Manager's spawn position using generator-local coordinates transformed into world coordinates. The generator tracks the current room and activates its neighbors. It deactivates the other rooms' tracked objects, periodically searches for the current room if necessary, and leaves exposed cavity geometry available for the final challenge. Shared doors are active if either adjacent room is active. The cleared state persists because doors are destroyed and the associated turret logic remains disabled even if the containing GameObject is reactivated.

The algorithm's implementation is in BSPGenerator.cs, with the main entry points Generate(), GenerateOverFrames(), and ClearRoom(). Generate() runs the generation iterator to completion for direct/main-menu scene loading. GenerateOverFrames() also supports frame-budgeted generation through GameplayPreloader. GameManager waits for IsGenerated before enabling gameplay. Physics transforms are synchronized after room creation so subsequent central-room raycasts can use the new wall colliders.

### Inspector parameters

These are the serialized values in MainLevel at submission, which may differ from the script's initial defaults. Difficulty-dependent fields are listed in the final submission table above.

| Inspector group / fields | Current scene values | Purpose |
| --- | --- | --- |
| Bounds — Bounds Min / Max | (0, 0, 0) / (400, 320, 400) | Building size in generator-local Unity units. |
| Hollow Building Shape — Outer / Inner Remove Border | 0 / 0.2 | Fractional insets of the outer and inner boxes. A larger inner inset produces a smaller cavity. |
| Minimum Region Dimensions — Min Width / Height / Depth | 30 / 16 / 30 | Minimum permitted leaf sizes along X, Y, Z; smaller values generally create more rooms. |
| Adjacency — Min Face Overlap | 5 | Minimum shared interior extent in both face dimensions for a connection. |
| Walls and Openings — Wall Thickness / Opening Size / Place Granularity | 0.2 / (3, 3) / 10 | Structural wall thickness, desired doorway size, and density of candidate placement grid. |
| Walls and Openings — Wall Layer Mask | GeneratedWalls layer (bit 1024) | Restricts raycasts for identifying surfaces beneath central ladders. |
| Ramps / Ladders — Ramp Length / Min Ramp Height / Ladder Extra Height / Min Ladder Height | 8 / 0.5 / 1 / 3 | Geometry and height thresholds for room and central traversal. |
| Lasers — Laser Radius / Oscillate Len / Laser Height / Max Laser Height | 0.1 / 6 / 1 / 4 | Beam radius, movement amplitude, and near-ground placement ranges. |
| Lasers — Central Lasers / Central Laser Radius | 30 / 0.5 | Target number of long central beams and their radius. |
| Platforms — Platform Size / Platform Height Difference / Platform Gap | (15, 0.5, 15) / 2 / 7 | Platform dimensions, vertical change, and horizontal gap along the square spiral. |
| Platforms — Killswitch Y Offset / Turn Increase | 10 / 2 | Objective height above the building midpoint and increase in spiral run length. |
| Obstacles — Turret Len / Stand Len | 2 / 2 | Footprint sizes used to reserve floor space. |
| Randomness — Seed / Fixed Seed | controlled by Settings | Reproducibility of the generated layout. |
| Region Activation — Update Interval | 0.5 s | Interval for the full room lookup when the player is outside the tracked room. |
| Background Loading — Generation Frame Budget Ms | 4 ms | Approximate per-frame work budget on the coroutine generation path. |
| Materials / Surface Physics / Texture Tiling | existing material palettes, wall/ramp physics materials, texture scale 10 | Surface styles, friction, and visually consistent texture repetition. |
| Lights / Prefabs | existing scene references | Room light, killswitch, puzzle, turret, laser, and ladder assets. |

### Design tradeoffs and generation limitations

BSP produces orthogonal rooms with simple geometry and allows vertical as well as horizontal exploration. The central cavity gives the player a consistent final landmark while keeping the approach different on each run. Restricted entrances make exploration and solving puzzles meaningful. The protected spawn allows players to orient themselves at the start of a run.

The occupied-rectangle algorithm reduces collisions at surfaces but is a two-dimensional footprint check. It does not perform a full collision test for the swept path of every moving laser or the full volume of ramps and ladders. Some generated layouts can still have awkward or obstructed traversal, or fail to find an ideal placement. The room adjacency graph is constructed from geometric contact after removing regions; there is no final graph-connectivity or complete navigability proof for all parameter combinations. Prop placement may report a generation problem or fall back to a default placement when no candidate fits; lasers can be skipped. The central platform and ladder layout also depends on finding suitable supporting geometry.

When experimenting, start from the included MainLevel values. Use positive room dimensions, opening dimensions and texture scale, maintain nonempty material palettes, and keep room dimensions large enough to accommodate doors, ramp footprints, and laser oscillation. Preserve a sufficiently large inner cavity for the spiral and central lasers. Vary one setting at a time under a fixed seed, test stairs/ladder approaches and the route to the killswitch, then try several random seeds. If a seed produces a blocked route in a normal run, record the seed and difficulty for debugging and regenerate with another seed.

## Additional Asset and Tool Credits

Asset sources are also listed in the development milestone where they were introduced. This list acknowledges additional imported packages found in the final project and the tools used by the game.

| Source | Use or imported content |
| --- | --- |
| [Pixel UI Sci-Fi Free – HUD Kit Sampler (heyheythere)](https://assetstore.unity.com/packages/p/pixel-ui-sci-fi-free-hud-kit-sampler-412096) | Sci-fi interface kit and pixel font, stored in Assets/PixelUISciFiFree. |
| [GUI Parts (PONETI)](https://assetstore.unity.com/packages/2d/gui/icons/gui-parts-159068) | Imported GUI icon and graphic assets. |
| [AllSky Free – 10 Sky / Skybox Set (rpgwhitelock)](https://assetstore.unity.com/packages/2d/textures-materials/sky/allsky-free-10-sky-skybox-set-146014) | Imported skybox assets. |
| [War FX (Jean Moreno)](https://assetstore.unity.com/packages/p/war-fx-5669) | Particle effects, including the final explosion. |
| [Unity Cinemachine 3.0](https://docs.unity3d.com/Packages/com.unity.cinemachine@3.0/manual/index.html) | Third-person camera tracking and camera collision handling. |
| [Universal Render Pipeline](https://docs.unity3d.com/Packages/com.unity.render-pipelines.universal@16.0/manual/index.html) | Materials, lighting, bloom, vignette, and motion blur. |
| [Unity Input System](https://docs.unity3d.com/Packages/com.unity.inputsystem@1.7/manual/index.html) | Keyboard and mouse action bindings. |
| [Unity TextMesh Pro](https://docs.unity3d.com/Packages/com.unity.textmeshpro@3.0/manual/index.html) | Menu, monologue, puzzle input, and HUD text. |

The narration uses an AI text-to-speech model with the voice sample credited in Part 4. The exact generator and exact individual failure sound source still need to be identified from the team's original download records. The failure sound is credited to the Pixabay search link in Part 4.

## Instructions for Testing the Project

### Open the repository

1. Clone or download [the ET_Island repository](https://github.com/echang33/ET_Island) and extract it if needed.
2. In Unity Hub, add the repository's root folder (the folder containing Assets, Packages, and ProjectSettings). Open it with **Unity 2023.2.4f1**, as specified in [ProjectVersion.txt](ProjectSettings/ProjectVersion.txt).
3. Allow Unity to finish importing assets and restoring packages from [manifest.json](Packages/manifest.json). This project uses URP 16.0.5, Cinemachine 3.0.1, and Input System 1.7.0.
4. Open Window > General > Console to check for errors after loading. Open [OpeningScene.unity](Assets/Scenes/OpeningScene.unity) from the Project window and press Play.

### Scenes and expected behavior

| Scene | Purpose and what to test |
| --- | --- |
| [OpeningScene](Assets/Scenes/OpeningScene.unity) | Start here for the intended experience. Advance narration with Space, observe the opening logo, and continue to the main menu. |
| [MainMenu](Assets/Scenes/MainMenu.unity) | Open directly for quick testing of settings, difficulty, fixed seed, and transitions to Tutorial/Play. |
| [TutorialLevel](Assets/Scenes/TutorialLevel.unity) | Learn and test movement, ladders, laser avoidance, turret attacks, and all three repeatable practice puzzles. |
| [MainLevel](Assets/Scenes/MainLevel.unity) | Generate a complete labyrinth, test doors, puzzle outcomes, navigation, difficulty, procedural obstacles, central chamber, and killswitch cutscene. |
| [EndScene](Assets/Scenes/EndScene.unity) | Inspect the final monologue and replay/quit controls independently. |
| [SampleScene](Assets/Scenes/SampleScene.unity) | Earlier scene included in the repository for development reference. |

For a standalone build, use File > Build Settings and keep OpeningScene first, with MainMenu, TutorialLevel, MainLevel, and EndScene enabled. Choose the intended desktop platform and Build and Run. The repository includes [EditorBuildSettings.asset](ProjectSettings/EditorBuildSettings.asset) with the gameplay scenes configured.

### Controls

| Control | Action |
| --- | --- |
| WASD | Move |
| Mouse | Look around |
| Space | Jump during gameplay; advance text during monologues |
| Hold Left Shift | Sprint; the green bar shows remaining stamina |
| E | Interact with a puzzle stand, or engage/disengage a ladder |
| W / S on a ladder | Climb up / down |
| Hold Q | Highlight entrances to the central chamber |
| Enter in a puzzle | Submit comma-separated vertex numbers |
| Esc / M | Open or close the pause menu |

### Suggested testing sequence

| Test | Steps and expected behavior |
| --- | --- |
| Tutorial and controls | Choose Tutorial, turn around at spawn, and try the three labeled practice stands. Solve each type and try an incorrect answer; practice can be repeated without affecting doors or turret strength. Climb the nearby ladder to the obstacle course and practice jumping and sprinting. |
| Puzzle input and time limit | At a stand, submit a malformed value such as abc to verify correction feedback. Use valid comma-separated IDs for a solution, then test a wrong answer and a timeout on unsolved puzzles. The 3D world pauses while the countdown continues during the puzzle. |
| Room progression | Start Play. Solve the spawn room puzzle to unlock its doors, then enter guarded rooms. Verify that room turrets are disabled on success, projectiles disappear, and lasers remain dangerous. On failure, verify faster/stronger turret behavior in that room. |
| Reproducible generation | Set Pro, fixed seed 67, and start Play. Note the geometry and nearby hazards. Restart under the same settings and compare the layout. Switch to random generation and restart to see variation. Test additional fixed seeds and report any problematic ones alongside their difficulty. |
| Difficulty and lives | Cycle Noob, Pro, Hacker, and AI in Settings, starting a new level each time. Verify the lives, graph sizes, countdowns, and hazard/entrance settings against the difficulty table. |
| Death and restart | Touch a laser, get hit by a turret, or fall below the kill height. If lives remain, verify respawn at the initial spawn with health and stamina restored. Solved rooms stay cleared, and turret super mode resets. Lose the last life and verify Game Over and Restart. |
| Navigation and victory | Hold Q to identify a central entrance. Solve puzzles and navigate through rooms using ramps and ladders. Enter the cavity, use its exposed surfaces/approach ladders and spiral platforms to reach the glowing orb, and touch the killswitch. Verify the camera sequence, explosion, closing monologue, and replay/quit options. |
| Pause and audio | Open the pause menu during normal play, check Controls, Resume and Restart. Listen for sprint/jump sounds, laser buzz, firing, puzzle feedback, and the change to boss music in the central chamber. |

For Inspector-based procedural-generation testing, refer to the [How to generate a level](#how-to-generate-a-level) guide above. The built-in Settings menu, Restart action, and direct scene Play mode provide the development entry points. The generator is invoked automatically on level load.

## Future Work

- Improve procedural generation by validating that the room graph remains connected, checking full 3D obstacle volumes, and ensuring that a traversable route to the killswitch exists for each seed. Expand testing across seeds and difficulty settings.
- Add room archetypes with different parkour layouts, server-room props, and security challenges to increase the variety of exploration.
- Introduce additional reverse-CAPTCHA puzzle types, including arithmetic and factorization challenges, and extend the graph puzzle tutorial. Strengthen answer validation to reject repeated vertex IDs in path puzzles.
- Expand player movement with crouching and additional stealth options, and animate the opening of security doors to reinforce successful puzzle completion.
- Continue balancing turret speed, laser patterns, puzzle timers, and difficulty tiers. Further optimize procedural generation and rendering for lower-performance computers and WebGL.

## Member Contributions

### Ethan Chang ([echang33](https://github.com/echang33))

- Implemented the initial third-person player movement, jumping, test level, laser damage and turret mechanics, followed by sprint stamina, air momentum, moving lasers, and the tutorial obstacle course.
- Developed visual effects, lighting, post-processing, death effects, and gameplay feedback, and integrated the opening narration, music, puzzle sounds, and loading screen.
- Implemented and refined respawning, turret super mode, tutorial puzzle interactions, difficulty HUD, and build compatibility fixes. Contributed to the game concept, documentation, and final testing and polish.

### Ryan Wu ([wucru365](https://github.com/wucru365))

- Integrated character, turret, and data center assets, and implemented the character's walking, jumping, and sprint animations and their transitions.
- Added turret muzzle flashes and sound effects, laser and death audio, the lives HUD, and the pause and controls menus.
- Developed the opening and closing monologue interfaces, adjusted fonts and UI scaling, improved menu buttons, and implemented difficulty-dependent dynamic heart counts. Contributed to asset sourcing and documentation.

### Steven Tan ([StevenTan123](https://github.com/StevenTan123))

- Designed and implemented the 3D BSP labyrinth algorithm, room adjacency graph, generated openings and doors, ramps, ladders, wall texture coordinates, placement checks, procedural turrets and lasers, and room activation optimization.
- Implemented graph puzzles, generation and answer validation for maximum clique, Hamiltonian path, and minimum vertex cover, and connected puzzle outcomes to room progression.
- Improved the Cinemachine camera and slope traversal, developed the central chamber and spiral platforms, added entrance highlights, and created the killswitch victory sequence and final explosion cutscene.
- Implemented difficulty settings, timed puzzles, fixed/random seed configuration, and final ladder fixes. Contributed development screenshots, gameplay clips, and procedural-generation documentation.

### Collaborative development

We developed the game around a shared design document and incremental course milestones. We divided the implementation across player mechanics and effects, asset and interface integration, and procedural generation and puzzles, then integrated those systems into the same GitHub Unity project. We used feature branches, pull requests, and merges to combine our work, including the enemy AI, visual effects, and procedural generation. All three members contributed to the README, integrated and refined gameplay systems as the project evolved, and helped bring the tutorial, main level, menus, and ending together into a complete game loop.
