# Killswitch: The Dawn of AI

## Team Members

Ethan Chang  -- [echang33](https://example.com)  
Ryan Wu -- [wucru365](https://github.com/wucru365)  
Steven Tan -- [StevenTan123](https://github.com/StevenTan123)

## Game Summary

In *Killswitch*, you play as a disgruntled computer scientist named Chi Poh-Le who was laid off from his SWE job over a decade ago due to AI. In fact, the entire world population is effectively unemployed, and AI controls the world. The main culprit is Epsilon Tau, the supreme AGI system that is currently expanding its network by building data centers on remote islands in the Pacific Ocean. Deciding enough is enough, you (Chi Poh-Le) travel to the Pacific with the goal of stopping Epsilon Tau. *Years of research has revealed that one data center, in particular, holds the emergency killswitch to shut down Epsilon Tau.* You must infiltrate the data centers, reach the central control room, and pull the kill switch. But the task will not be easy. Epsilon Tau has constructed the data centers to be a complex labyrinth of fortified rooms with traps, difficult terrain, and many safeguards to prevent human infiltrators.

The gameplay mixes platforming, stealth, and puzzle-solving as you navigate the island's terrain and high-tech facilities. You will use parkour to maneuver around obstacles and avoid robotic security guards patrolling the area. Along the way, you must hack into restricted areas by solving math problems and puzzles at security doors. These act as “reverse captchas”; you must prove that you are not-human by solving them fast in order to proceed.


## Genres

Puzzle and Adventure game 

## Inspiration

### [Jailbreak](https://www.roblox.com/games/606849621/Jailbreak)


Jailbreak is a popular Roblox open-world cops-and-robbers game where players choose to be criminals or police officers. Criminals escape prison, rob locations like banks and stores, and evade capture, while police try to stop and arrest them. The robbing part is extremely similar to what we are thinking. Often these require a series of tasks to be completed, involving puzzles, and dodging lasers to get to a vault or some objective, where you then have to escape with the money. 


<img src="https://entertainment-focus.com/wp-content/uploads/2020/06/Roblox_jailbreak_press_image_2250x1200.jpg" alt="JailBreak" width="500">

### [Squid Game - Netflix](https://www.roblox.com/games/606849621/Jailbreak)

One of the subplots of the TV show Squid Game was Detective Hwang Jun-ho’s attempts to infiltrate the secret island where games took place. In season one, he successfully does so by sneaking onto a ferry, neutralizing a guard, stealing their outfit, and assuming their identity to blend in. While Jun-ho’s objectives were different, we took inspiration from the tension of infiltrating a secure island facility and hiding in plain sight. Rather than wearing a physical disguise to blend in, our protagonist must disguise their human-ness by solving timed math and logic puzzles at security checkpoints. At the end of season 3, Jun-ho destroys the island, just as our protagonist will aim to take down the data center island.

<img src="https://encrypted-tbn0.gstatic.com/images?q=tbn:ANd9GcSg6klfg3Dgfnabe6uLqHyHLUEgLqcZndJyykhFeQHYuiX2CKPuK05Sfqw&amp;s=10" alt="Jun-ho" width="500">

### [Current Events](https://www.datacenterdynamics.com/en/news/terrorism-elon-musk-xai-memphis-data-center/)

There has been a rise in the number of people opposing AI and datacenters across the world over the past two years. Some focus on the environmental and local effects of data centers, including electricity and water use, noise, land development, and the possibility that residents may bear higher infrastructure costs. Others are concerned about AI replacing workers, using copyrighted material without consent, increasing surveillance, or concentrating power in a small number of technology companies. Our game simulates an extreme situation where AI has gone rogue and needs to be taken down using extreme measures. 


## Gameplay

Solve puzzles inside the datacenter to prove that the player is AI. These puzzles include:
Arithmetic
- Factorizing numbers (inspired by RSA encryption)
- Manually solving small instances of NP-hard problems, such as: 
    - Finding the maximum clique in a graph
    - Finding the minimum vertex cover
    - Finding a hamiltonian path in a graph
When these puzzles are reached, a new screen will pop up which the user can type into to solve them.
- Navigate through rooms in the datacenter, solving the puzzles mentioned above along the way to unlock new areas to explore.

Some rooms will have parkour aspects that will require careful maneuvering from the player.
    - The rooms may have moving platforms, lasers, and cameras that you must evade.
    - We plan on implementing jumping (spacebar), crouching (shift), and directional movement (WASD). 

## Development Plan

### Project Checkpoint 1-2: Basic Mechanics and Scripting (Ch 5-9)

For the first checkpoint, we plan on implementing all of the movement controls (WASD, jumping, crouching). We will manually build one data center room for testing that contains some parkour aspects as well. 

We will also do research on how to procedurally generate the data center labyrinth. This part might be relatively involved if we want to have a large variety of possible rooms inside the labyrinth. The vision is that the rooms may be of different sizes, and may connect to each other on any face. A general way we may achieve this generation is to manually create some template rooms, and define a grammar with production rules (like a CFG but for graphics) that define which kinds of rooms may generate beside each other.

For the puzzles, we plan on implementing the arithmetic and factorization ones since those are the simpler ones. These puzzles will pop up on a new screen, so they are not directly integrated inside the 3D game world (although they will be activated by events from the game world). 

TODO:
* ~~Basic movement (WASD, jumping)~~
* ~~One example room/level~~
* ~~One obstacle (laser beams, deals damage to player)~~
* ~~One puzzle screen~~
* ~~Interaction that calls and displays the puzzle screen~~
* ~~One enemy (laser turret)~~

### Additions:
Not applicable

### Project Checkpoint 3-4: 3D Scenes and Models (Ch 3+4, 10)

~~For the next checkpoint, we plan on creating additional rooms and environmental assets, so that we can then use those building blocks to generate larger data center levels that combine multiple rooms, obstacles, and puzzles. We may experiment with basic procedural generation techniques (if time permits).~~

~~We also plan on smoothing out movement mechanics. Currently the player can jump even while in the air, so that will need to be fixed. Some of the movement and gravity also don't feel as smooth as we would like to, so we plan on refining those controls. ~~

~~We also plan on implementing more types of puzzles. Since we already have a graph UI, this will be easy to expand. For example, we can add finding Hamiltonian paths and minimum vertex cover. We also plan to connect puzzles more directly to progression through the data center. Successfully solving puzzles will allow the player to access previously restricted areas.~~

### Project Part 3: Lighting and Visual Effects

~~For the next checkpoint, we plan on implementing various visual effects to make our game feel more realistic.~~ The first includes some sort of death effect when our character touches an obstacle or is shot by the turrets. This could be done by using particle effects and can also extend to successfully completing a puzzle. 

~~The second would be to add in animations for the movement of our character and for the transition between rooms. We will also experiment with lighting to create a darker, more industrial atmosphere, while using emissive materials to make lasers, security systems, and interactive objects stand out.~~

~~Finally, we will continue refining procedural generation by adding environmental assets to generated rooms and improving navigation between rooms, particularly through stairs~~ and ladders.

- We didn't get to implementing ladders for the procedural generation. We improved many other aspects of procedural generation (such as adding slopes and fixing textures), so we ran out of time to do ladders.

### Project Checkpoint 3-4: Sound, UI, and Animation

~~For the next checkpoint, we will add background music and sound effects for running, jumping, turrets shooting, etc. ~~

~~Regarding procedural generation, we will add doors between the holes connecting rooms, and procedurally generate puzzles in each room which open those doors when solved.~~ We plan on animating the opening of those doors. ~~We also plan on procedurally generating ladders to climb up between rooms, and making the central killswitch room accessible via doors from a few select rooms.~~

There are also some difficulties in procedural generation. Currently, there is no guarantee that generated slopes do not collide with each other, or that the generated slopes don't block other openings. As we procedurally generate more and more objects into each room, this will only become more difficult. We will spend some time researching approaches to get around this.

- We didn't get to animating door openings or preventing colliding generations. We will finish this in the finishing touches.

### Project Part 4: Finishing Touches

~~For the last part of the project, we plan on finishing up the procedurally generated rooms. We need to add turrets and some parkour into these rooms, and prevent major collisions from occuring in this generation. If this proves too difficult, we may simplify the procedural generation of the rooms (for example, have each room be only parkour or only turrets).~~

~~Regardless, the final central room with the killswitch will be handmade, so that can have more complexity in terms of the types of obstacles. We will add many parkour platforms leading to the central killswitch, with lasers and turrets all over the place. This will be a difficult final level the player has to navigate to reach and pull the final killswitch.~~

~~Also we will want to have a tutorial on how to solve NP-hard graph problems. We also need to polish up the game menu. Currently you still need to set the flag in the GameManager to switch between tutorial room and the actual game, so entering the actual data center needs to be accessible from the game menu.~~

~~Lastly, following the later Unity chapters, we will add cutscenes to show the entire labryinth before the game starts, and a final cutscene for when Chi Poh-Le pulls the killswitch and beats the game.~~

### Final Project Submission

For last minute features, we plan on adding a difficulty setting (easy, medium, hard). Harder difficulty settings will have slightly larger graph puzzles, more lasers, faster turrets, and less entrances to the final central room. This should not be too hard to do since everything is procedurally generated and already has parameters that can tune these things.

Additionally, we plan on polishing the UI menus. Currently not all buttons use the same UI assets, so we will make those consistent. Loading the labryinth is also quite slow (workable on local computers, but unbearably slow on itch.io), so we may try to optimize that. Also, there appear to be some issues in the web build (lighting is messed up, some textures not showing up) which we will work on fixing.

## Development

### Project Checkpoint 1-2:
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

### Project Part 2: 3D Scenes and Models 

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

Lastly (but not least), procedural generation was also partially implemented to generate the "labryinth" like datacenter we have been envisioning. The algorithm uses binary space partitioning to recursively split a rectangular region by one of the 3 axis aligned planes, inspired by https://www.roguebasin.com/index.php/Basic_BSP_Dungeon_generation (which used a similar technique for 2D dungeon generation). The splitting occurs until a region can no longer be split on any axis without going below a minimum size along one dimension. Then, a graph is built where nodes are the leaf regions, and an edge goes between regions that share an overlapping face exceeding certain dimensions. 

Afterwards, a fraction of the rooms (that do not disconnect the remaining graph) are randomly removed. This creates a more random labryinth like look. For the remaining rooms, openings of a fixed size are generated randomly within the shared face for adjacent rooms. These act like doors (or holes in the ceiling / floor) to allow the player to navigate the rooms. Currently they are not so accessible; in the future, we will add stairs and ladders to make all of these openings traversable.

Finally, the rooms are actually created via 3D cube primitives in Unity. This process is actually non trivial because of the holes in the walls. WLOG, suppose the wall dimensions are x and y (in reality they may be x and z or y and z as well). The wall generation algorithm works as follows:
- All holes on the wall are collected.
- The x coordinates for the start and the end of each hole are all added to a list, and then sorted.
- These x coordinates split the wall into vertical strips (x coordinates within an epsilon are considered to be the same).
- For each pair of adjacent x coordinates (defining a vertical strip), find all holes that cross this strip, and sort their y intervals. Then, iterate through and draw the y ranges surrounding the hole intervals.

There are many configurable parameters going into the generation algorithm described above: overall volume dimensions, minimum region dimensions, minimum face overlap, door size, wall thickness, shrinkage border, removal percentage. There will likely need to be even more added in the future as we make it traversable, and also add textures and assets into each room. Here's what the labryinth looks like right now:

<img src="./Screenshots/labryinth_outside.png" alt="labyrinth outside" width="500">
<img src="./Screenshots/labryinth_inside.png" alt="labyrinth inside" width="500">

### Project Part 3: Visual Effects

**General Gameplay Updates**
- A toggle between the handmade room and the proceduraly generated room was added to switch the spawn location during testing. This can be found in a checkbox under the "Game Manager" component of the "Game Manager" object, as shown below. "Alternate spawn" refers to the procedurally generated room.
- Parkour was added in the training room. The player must perform parkour in order to evade the turrets.
- Laser obstacles now move up/down or left/right. Configurable in the inspector. 

<img src="./Screenshots/alternate_spawn.png" alt="spawn toggle" width="500">
<img src="./Screenshots/parkour.png" alt="parkour" width="500">

**Player Movement:** 
- A "sprint" mechanism was added. The player acivates sprinting by holding down left shift. There is a 5 second "stamina" bar for sprinting, which begins regeneration once the player has stopped sprinting for 1 second.
- The 3rd person camera was overhauled to use Unity's Cinemachine package (https://docs.unity3d.com/Packages/com.unity.cinemachine@6.7/manual/index.html), which provides much more fluid camera tracking. It also has support for preventing the camera from clipping through walls, which is nice.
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


### Project Checkpoint 3-4: Sound, UI, and Animation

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
* Doors are also added to the border rooms. Some lead outside the labryinth (perhaps we should remove these in the future), and some lead into the central room. This makes the central room accessible, which will contain the final killswitch to beat the game.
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

### Project Part 4: Finishing Touches

Part 4 builds on the previous checkpoint's movement, sound, UI, and puzzle systems to create a complete run through the data center. The main additions are populated procedural rooms, the central parkour challenge, a connected opening-to-ending game loop, repeatable tutorial puzzles, and clearer feedback for progression and failure.

**Procedural Generation**

* Generated rooms now contain turrets and laser obstacles in addition to puzzle stands and locked doors. The starting room is kept free of these obstacles to avoid immediately killing the player on spawn.
* Lasers generate in two patterns: static beams, which may cross a room diagonally, and oscillating beams, which are axis aligned and move back and forth.
* Obstacle placement now tracks occupied rectangles on each room face. Candidate placement points are shuffled, and the generator selects a position that does not overlap an occupied area. This reduces blocked openings and overlapping obstacles, but does not guarantee that slopes never intersect in 3D.
* The central killswitch room is procedurally generated too. Platforms form a rising square spiral toward the killswitch, while long laser beams span the central space. Platform size, spacing, height changes, and laser counts are configurable.
* Additional ladders connect adjacent areas with large height differences around the central room. A ladder also connects the approach to the spiral platform route.
* Gameplay objects in distant rooms are disabled until the player approaches. Cleared doors and disabled turrets retain their state when rooms are reactivated.

> **Screenshot to add:** A generated room showing turrets, laser obstacles, a puzzle stand, and connecting doorways.
<!-- Add an image here: <img src="./Screenshots/part4_generated_room.png" alt="Generated room with turrets, lasers, and a puzzle stand" width="500"> -->

> **Screenshot to add:** An overview of the central spiral, long laser beams, and ladders between different elevations.
<!-- Add an image here: <img src="./Screenshots/part4_central_parkour.png" alt="Procedural central-room parkour route leading to the killswitch" width="500"> -->

**Closed Game Loop**

* The opening scene introduces Chi Poh-Le and Epsilon Tau through a text monologue with narration. Space advances the text, and the sequence leads to a main menu with Tutorial, Play, and Quit buttons.
* Tutorial and main gameplay now use separate scenes selected from the menu, replacing the old testing-only spawn toggle.
* The tutorial starts with three repeatable practice stands: maximum clique, Hamiltonian path, and minimum vertex cover. Each stand generates new graphs of its selected type. Practice answers do not affect turrets or progression.
* Completing the tutorial's non-practice puzzle returns the player to the tutorial spawn. The puzzle can be attempted again, and the tutorial turrets remain active. Players can use the pause menu to return to the main menu when they want to begin the main level.
* In the main level, death returns the player to the starting room if lives remain. Open doors and disabled turrets stay cleared, while sprint stamina refills completely. Losing all three lives displays Game Over; Restart reloads the level and resets progress.
* Reaching and touching the killswitch triggers the final cutscene. The camera moves around the central room while the killswitch expands and the explosion plays in slow motion. A closing monologue follows, with options to play again or quit. Playing again returns to the opening sequence.

> **Screenshot to add:** The opening monologue and main menu showing the Tutorial and Play choices.
<!-- Add images here: <img src="./Screenshots/part4_opening.png" alt="Opening monologue introducing the story" width="500"> <img src="./Screenshots/part4_main_menu.png" alt="Main menu with Tutorial and Play buttons" width="500"> -->

> **Screenshot to add:** The three practice puzzle stands near the tutorial spawn.
<!-- Add an image here: <img src="./Screenshots/part4_practice_puzzles.png" alt="Tutorial practice stands for the three graph puzzle types" width="500"> -->

> **Screenshot to add:** The final explosion cutscene or the closing monologue.
<!-- Add an image here: <img src="./Screenshots/part4_ending.png" alt="Killswitch explosion during the final cutscene" width="500"> -->

**General Gameplay Changes**

* Holding Q highlights entrances to the central room in red through surrounding geometry, helping the player choose a route through the labyrinth.
* Puzzle submissions now show visual confirmation for correct answers, incorrect answers, and invalid input. Players submit comma-separated vertex numbers with Enter; Hamiltonian path answers must list the vertices in traversal order.
* Solving a main-level puzzle removes that room's doors, disables its turrets, and clears projectiles already in flight. Lasers continue moving, so a cleared room can still contain hazards.
* Failing a non-practice puzzle activates super mode for the affected turrets. In the main level, only the current puzzle's room is affected. Super mode increases firing rate, projectile speed, and sight range; repeated failures do not stack the boosts.
* Death turns off super mode for all turrets, including those in distant inactive rooms. Turrets already disabled by completed puzzles remain disabled.
* After a puzzle closes, the player must leave its activation area before it can be triggered again. Completed main-level puzzles remain solved, while tutorial puzzles can be repeated.

> **Screenshot to add:** The red entrance highlights while holding Q.
<!-- Add an image here: <img src="./Screenshots/part4_entrance_highlights.png" alt="Central-room entrances highlighted through walls" width="500"> -->

> **Screenshot to add:** Puzzle answer feedback and the Game Over screen with its Restart button.
<!-- Add images here: <img src="./Screenshots/part4_puzzle_feedback.png" alt="Visual feedback after submitting a puzzle answer" width="500"> <img src="./Screenshots/part4_game_over.png" alt="Game Over screen after losing all three lives" width="500"> -->

**Audio, UI, and Loading**

* The opening monologue uses eight narration clips across seven text screens, with clips seven and eight playing consecutively on the final screen. Background music is lowered while narration plays.
* `InThisTown.wav` plays in the opening scene and main menu. Regular main-level gameplay uses `Atmos 5.wav`; entering the central room crossfades to `bossfight.mp3`, and leaving or respawning fades back to the regular track.
* Audio is organized through the Music, SFX, Huss, and Voice mixer groups. Turret firing now uses SFX at a lower volume. Laser buzzing is limited to the eight nearest audible sources so generated lasers do not exhaust the available audio channels.
* A black loading screen appears when selecting a level or restarting from the pause or Game Over menus. It stays visible through level loading and procedural generation; it provides feedback without removing the cost of generation.
* Gameplay UI uses the monologue's font, with smaller text retained in the pause menu. Startup instructions draw above the player portrait and hearts, and the sprint bar hides while a puzzle is open.
* Project scripts now have file headers identifying the team and each script's purpose.

> **Screenshot to add:** The black loading screen and the updated pause/controls menu.
<!-- Add images here: <img src="./Screenshots/part4_loading.png" alt="Loading screen displayed while the level is generated" width="500"> <img src="./Screenshots/part4_pause_menu.png" alt="Updated pause menu and controls" width="500"> -->

#### Juice

We added visual and audio feedback to make player actions easier to read and more satisfying. Some of these effects were introduced in earlier checkpoints and now work together throughout the tutorial and main level.

* Sprinting combines movement animations, a particle trail, motion blur, and grunt sounds to reinforce the feeling of increased speed.
* Turret shots have muzzle flashes and firing sounds, while lasers use emissive glow, sparks, and buzzing to communicate danger.
* Death has a particle effect and a sound, giving immediate feedback when the player hits an obstacle or projectile.
* Puzzle answers receive colored success, failure, or invalid-input messages so the player can immediately understand the result.
* Music crossfades into the boss-fight track when entering the central room, reinforcing the transition to the final challenge.
* The ending combines camera movement, an expanding killswitch, a slow-motion explosion, and music to emphasize the player's victory.

> **Screenshot to add:** Sprint trails and motion blur, turret muzzle flashes, or the final explosion to demonstrate the game's juice.
<!-- Add an image here: <img src="./Screenshots/part4_juice.png" alt="Visual feedback from sprinting, turret fire, or the final explosion" width="500"> -->

**Web Build Testing Still in Progress**

The WebGL build still needs performance and compatibility testing. Main-level generation can take a long time in the browser, and narration has reported mid-sentence audio pops that do not occur in the Editor. Lighting changes and an explicit URP material for generated ladders have been added for web-build testing, but these should not be treated as verified browser fixes yet. These items remain part of the final submission polish rather than completed optimizations.

Below are some videos showcasing the gameplay:

General gameplay (solving puzzles, dodging lasers / turrets, toggling xray vision, entering central room): https://drive.google.com/file/d/1MPk89CHmu0wJuxXZwoBxHD0TI9A17Y2C/view?usp=sharing
Final cutscene after pulling killswitch: https://drive.google.com/file/d/1GGrOQfC_2FFfmlVRe7CJWfYS53W18b8h/view?usp=sharing

**Assets used**
Final explosion effect: https://assetstore.unity.com/packages/p/war-fx-5669
In this town: youtube.com/watch?v=Ja7Ffpio8ng
Voiceover: 
* Voice Sample: https://www.youtube.com/watch?v=vQjmCpPSNyM
* Background Remover: https://uvrvocalremover.com/
* Text to speech generator: https://www.youtube.com/watch?v=vQjmCpPSNyM

Boss fight: https://pixabay.com/music/upbeat-boss-fight-one-400508/

## Instructions for Testing the Project

- Open the Unity project and load the scene `OpeningScene`.
- Press the Play button in the Unity Editor to start the game.
- Use **Space** to advance the opening monologue, then choose **Tutorial** or **Play** from the main menu. Wait for the loading screen to finish before playing.
- For a shorter Editor test, open `TutorialLevel` or `MainLevel` directly. Scene selection no longer uses the old "Use Alternate Spawn" checkbox.
- In the tutorial, press and release any key to dismiss the startup instructions. Try the three practice stands near spawn before attempting the obstacle course.

| Control | Action |
| --- | --- |
| WASD | Move |
| Mouse | Look around |
| Space | Jump during gameplay; advance text during monologues |
| Hold Left Shift | Sprint; the green bar shows remaining stamina |
| E | Interact with a puzzle stand, or engage/disengage a ladder |
| W / S on a ladder | Climb up / down |
| Hold Q | Highlight entrances to the central room |
| Esc / M | Open or close the pause menu |
| Enter in the answer field | Submit a comma-separated list of vertex numbers |

- In the main level, solve room puzzles to open doors and disable turrets, then use the highlighted entrances to reach the central parkour route. Lasers remain hazardous after a room is cleared.
- Check that an incorrect answer activates super mode only for that room, and that dying removes super mode without resetting previously cleared rooms. Respawning should refill sprint stamina.
- After losing all three lives, use **Restart** on Game Over. Also test **Restart** from the pause menu; both should show the loading screen and reset the level.
- In the tutorial, verify that practice answers do not affect the obstacle-room turrets. Completing the non-practice puzzle should return the player to spawn and allow another attempt.
- Reach the killswitch to test the final cutscene, closing monologue, and ending buttons.
- For a web build, keep `OpeningScene` as the first enabled scene in Build Settings. `PuzzleScene` can remain unchecked because puzzle UI is instantiated from a prefab inside the current level.

