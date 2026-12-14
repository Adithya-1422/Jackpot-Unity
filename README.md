\# Jackpot Unity — Slot Game



A 2D slot machine simulation developed using Unity and C# as part of the Unity Developer Intern assessment for Underpin Technology.



\## Game Overview



Jackpot Unity is an interactive three-reel slot machine game featuring randomized outcomes, smooth reel animations, an interactive lever and a virtual credit reward system.



The game is designed for entertainment and technical demonstration purposes only. No real money is involved.



\## Features



\- Three independently animated reels

\- Randomized symbol generation using Unity RNG

\- Smooth acceleration and deceleration

\- Staggered reel stopping

\- Matching-symbol winning logic

\- Virtual credit balance and payout system

\- Interactive animated lever

\- Winning text celebration

\- Game sound effects

\- Reset functionality

\- Simultaneous input prevention

\- Scalable user interface

\- WebGL browser support



\## Game Rules



\- Starting balance: 1,000 virtual credits

\- Cost per spin: 10 credits

\- All three center symbols must match to receive a payout.

\- Players can spin using either the SPIN button or the lever.



\### Payout Table



| Winning Combination | Reward |

|---|---:|

| Seven × 3 | 500 credits |

| BAR × 3 | 250 credits |

| Bell × 3 | 150 credits |

| Cherry × 3 | 100 credits |

| No match | 0 credits |



\## Technologies Used



\- Unity 6.7 LTS (6000.7.0f1)

\- C#

\- Universal Render Pipeline (2D)

\- TextMeshPro

\- Unity UI

\- WebGL

\- Git and GitHub



\## Code Architecture



| Script | Responsibility |

|---|---|

| GameManager.cs | Game state, RNG, payouts, credits and input management |

| ReelController.cs | Reel animation, symbol display and stopping logic |

| LeverController.cs | Lever movement and animation |

| WinCelebration.cs | Winning message animation |

| AudioManager.cs | Sound effect management |



\## Project Structure



\- Assets/Scripts/ — Gameplay scripts

\- Assets/Prefabs/ — Reusable game objects

\- Assets/Animations/ — Reserved for animation assets

\- Assets/UI/ — Reserved for UI assets

\- Assets/Sounds/ — Sound effects

\- Assets/Sprites/ — Provided game graphics

\- Assets/Scenes/ — Main game scene

\- Packages/ — Unity package configuration

\- ProjectSettings/ — Unity project configuration

\- Build/WebGL/ — Browser-compatible release build



\## Running the WebGL Build



Clone the repository and navigate to the Build/WebGL directory.



With Python installed, start a local HTTP server:



```bash

cd Build/WebGL

python -m http.server 8000

```



Open the following address in a supported desktop browser:



http://localhost:8000



If the build requires compression-specific HTTP headers, use Unity's Build And Run option or a correctly configured WebGL hosting server.



Do not open index.html directly from the file system.



\## Running in Unity



1\. Clone or download the repository.

2\. Open Unity Hub.

3\. Add the project folder.

4\. Open using Unity 6000.7.0f1.

5\. Open Assets/Scenes/SampleScene.unity.

6\. Enter Play Mode.



Web Build Support is required to regenerate the browser build.



\## Development Approach



The project uses object-oriented programming principles and separates gameplay management, reel animations, audio and visual feedback into dedicated components.



Random outcomes are determined before the reel animations begin, ensuring that the visual animation does not determine the winning result.



Coroutine-based animations provide smooth reel movement and staggered stopping without requiring external animation libraries.



Input locking prevents overlapping spins and inconsistent credit transactions. Defensive reference validation and explicit creation of UI symbol objects prevent recursive GameObject cloning.



\## Bonus Features



\- Interactive lever with pull-and-return animation

\- Animated winning messages

\- Original sound effects

\- Resettable virtual credit balance

\- On-screen payout information

\- Reusable slot machine prefab



\## Asset Credits



Slot machine graphics were supplied by Underpin Technology for the internship assignment.



\## Developer



\*\*Adithya Nandan\*\*



GitHub: https://github.com/Adithya-1422



\## Disclaimer



This project is a technical game development demonstration using virtual credits only. It does not support real-money betting, deposits or withdrawals.





