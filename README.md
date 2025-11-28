# Fireworks Simulation

## How to Run
1. Download game.tar from the repo
2. Unzip folder
3. Run Fireworks application (.exe)

## Controls
- Space Bar: Launch basic firework
- R: Launch rectangle shaped firework
- C: Launch circle shaped firework
- H: Launch triangle shaped firework
- L: Launch fireworks display
- Esc: Quit game
- Q: Enter queue mode (see further controls in Queue Mode section)

## Features
- Resizable screen
- Infinite firework spawning
- Randomly generated firework colours, launch location, and explosion
- Four different fireworks to choose from!
- Fireworks display featuring diagonally launched fireworks
- Newly implemented queue mode!

### Queue Mode
- Press Q to enter queue mode
- Press Q again to exit queue mode without launching fireworks
- Click Space Bar, R, C, or H to add that corresponding firework to the queue
- *NOTE: L to launch fireworks display is disabled in queue mode*
- *NOTE: The queue is limited to 5 fireworks. Any further key presses will not be added.*
- Press Right Click to remove last firework from queue
- Press Enter to launch all fireworks in the queue and exit queue mode

## Analyzing Performance Prep Lab
1. 
| Number of Fireworks | Debug Time (ms) | Release Time (ms) |
| ------------------- | --------------- | ----------------- |
| 50                  | 10              | 6                 |
| 100                 | 20              | 5                 |
| 500                 | 103             | 17                |

2. How are the times different between debug and release?
    The release times are lower since it doesn't include all of the code. Release is what would be shipped to clients, which leaves out things like Debug statements.

3. Explain the trend you see with the time and the change in the number of fireworks.
    For the debug times, the trend is linear, where the number of fireworks and time proportionally increase. I would assume the release times would follow the same trend but the data from the three runs isn't telling enough.

4. Describe how you would benchmark other types of fireworks.
    I would just change the firework that is being created.