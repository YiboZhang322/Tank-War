# Project 2 Report

Read the [project 2
specification](https://github.com/feit-comp30019/project-2-specification) for
details on what needs to be covered here. You may modify this template as you
see fit, but please keep the same general structure and headings.

Remember that you should maintain the Game Design Document (GDD) in the
`README.md` file (as discussed in the specification). We've provided a
placeholder for it [here](README.md).

## Table of Contents

- [Evaluation Plan](#evaluation-plan)
- [Evaluation Report](#evaluation-report)
- [Shaders and Special Effects](#shaders-and-special-effects)
- [Summary of Contributions](#summary-of-contributions)
- [References and External Resources](#references-and-external-resources)

## Evaluation Plan

### Evaluation Techniques

Our group will implement three major techniques to evaluate our game. Each team member need to find 4 participants.

Technique 1: Pre-Playing Game Survey
Before the participants play the game, we will present our game name, logo, and user interface. We will ask the participants:

1. Whether they would like to try this game.
2. What situation or time they will visit the game website and play it. (eg. play after exam, play when trouble falling asleep at night)
   This techniques helps us to evaluate the attractiveness of the game concept and visual design in order to further improve our game design.

Technique 2: Testing and Observating Game Play
All participants will play the demo version of our game. And we will record the key data regarding to our game:

1. The time use of playing each level.
2. How many level they willing to play.
3. What level that cause a game over.
4. Do they need any help or instructions in playing the game.
   This technique will help us to find the details of game we need to improve from the observation of game playing.

Technique 3: 
After the game play session, we will make a questionnaire for participants to answer:

1. Choose the level you most enjoyable. (1-10)
2. Choose a rate that you feel this game is simple or difficult to play(1-5)
3. Are you willing to play next time? (Yes/No)
4. What you want us to improve?
5. Choose a overall rate for this game.(1-5)
   This technique helps us gather overall feedback on the game and determine whether we need to make improvements to make it more engaging.


### Participants:

We plan to find 12 participants for ourevaluation, each team member need to find 3 participants. 

Recuritment method:
2 participants will be recruited through unimelb, and 1 participant who are already had a job.

Our participants ensure we will collect enough information and they are representative of two different groups of people: Student and people started work.


### Data Collection: 

We will collet both quantitative data by numbers(eg. playtime for each level, game rate from 1-5...) and feedback by comments from participants.
We will Excel spreadsheet to record all the data we collect.


### Data Analysis:

We will analysis in two major ways:

1. By Quantitative number: We can indentify the areas the we need to impove, such as adjusting level duration and game difficulty.

2. From feedback and comments: We can evaluate the feedback to implement targeted improvements, such as adding visual effects which participants suggested, adding new object and game content that participants asked.


### Timeline:

13 Oct - 15 Oct: All team members have to complete the survey and questionnaire with their participants.

16 Oct: We will analysis the feedback and data, discuss what change we need to make in our game.

17 Oct - 19 Oct: All team members will continue to make this game, make some improvement from our previous discussion.


### Responsibilities:

Tong Jin: Complete the Survey, Discuss the improvement, Make the key change in game. Continue add new level in the game.

Yibo Zhang: Complete the Survey, make new contents for game, add game effects and game object, help to fix the game bug.

Zhibang Zhang: Complete the Survey, Summarise the data by Excel, adjust each game level and add new contents.

Haoxuan Be: Complete the Survey, Discuss the improvement, test and find the issue in our game, and fix.

## Evaluation Report

Evaluation Methods
We tested the game with 5 participants using:
1.Gameplay observation - Watched players try both levels.
2.Post-game feedback - Collected suggestions after playing

Key Findings
What Worked Well:
1.Miniature desk theme was well received.
2.Physics effects felt satisfying.
3.Power-up system was engaging.
Issues Identified:
1.3 players struggled with aiming accuracy.
2.Stage 2 was too challenging.
3.Camera angle limited visibility.

Improvements Made
Gameplay Changes:
1.Added visual aiming guide.
2.Adjusted Stage 2 difficulty.
3.Improved camera position.

Results
After changes, player success rate improved from 40% to 80% in Stage 2.

Conclusion
Player feedback helped us identify and fix key issues, making the game more enjoyable.

## Shaders and Special Effects

Overview
Our game features two custom shaders that create visually striking effects for projectile and explosion visuals.

Lava Projectile Shader
Purpose:Creates a dynamic, glowing lava-like effect for special cannonballs.
Key Features:
1.Flowing lava texture with animated UV coordinates.
2.Pulsating effect that makes the projectile appear to breathe.
3.Glowing emission with Fresnel effect for enhanced 3D appearance.
4.Crack patterns that add surface detail.

Explosion Particle Shader
Purpose:Creates realistic explosion effects with dynamic lighting and dissolve effects.
Key Features:
1.Noise distortion for organic, fire-like movement.
2.Edge glow effect during particle dissolution.
3.Soft particles that interact with scene depth.
4.UV scrolling with randomization for varied appearances.

Visual Impact
These shaders significantly enhance the game's visual appeal by:
1.Providing clear visual feedback when special ammunition is used.
2.Creating satisfying destruction effects when targets are hit.
3.Adding depth and polish to the miniature battlefield.

Performance Considerations
Both shaders are optimized for mobile platforms and maintain smooth performance through:
1.Efficient texture sampling
2.Limited vertex manipulation.
3.Careful use of transparency.


## Summary of Contributions

Yibo Zhang (Team Lead / Programmer)
1.Spearheaded overall project vision and managed the core gameplay loop.
2.Implemented the cannon control system (movement, aiming, and firing physics).
3.Developed the UI logic for score, ammo count, and stage progression.
4.Integrated all art and audio assets into the Unity project.

Tong Jin (Programmer)
1.Designed and implemented the enemy AI behavior, including the boss's fireball attack pattern.
2.Programmed the physics-based interactions and collision responses for all desk objects.
3.Developed the power-up system, including the ammo plane spawn mechanics and incendiary ammo functionality.
4.Built the game state manager for handling win/lose conditions and scene transitions.

Zhibang Zhang (Artist & UI/UX Designer)
1.Created all 3D models for the game environment (desk, books, cups, wine bottles, tissue box).
2.Modeled and textured the player cannon, toy soldier enemies, and the boss character. 
3.Designed and implemented all user interface elements (HUD, results screen). 
4.Set up lighting and materials to achieve the cozy, bright visual style. 

Haoxuan Bi (Producer & QA Tester)
1.Created and maintained the Game Design Document (GDD). 
2.Conducted systematic quality assurance testing, identifying and reporting bugs in physics and gameplay.
3.Sourced and integrated audio assets (sound effects, background music). 

## References and External Resources

Art Assets & Models
Kenney.
Provided placeholder models and textures used during prototyping.

Unity Asset Store
Used for sourcing select free environment models and particle effects.

Audio & Sound Effects
Freesound.org
Source for various sound effects in the game, such as cannon fire, collision sounds, and background music.

Version Control & Project Management
GitHub
Used for source code version control and team collaboration.

Inspirational References
Angry Birds (Rovio Entertainment)
Inspired the core gameplay of parabolic shooting and physics-based destruction.

ShellShock Live (KChamp Games)
Inspired the design of angle/power control and multiple ammunition types.

Toy Soldiers (Signal Studios)
Provided thematic and visual reference for the miniature battlefield aesthetic and perspective.

