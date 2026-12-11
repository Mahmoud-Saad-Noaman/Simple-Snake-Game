Simple Snake Game
=================

A small Snake game for Windows, written in C# with Windows Forms on .NET 8.
The whole game is one form: a snake that grows by eating food on a 38 x 34
grid, where hitting a wall or your own body ends the run and the best score is
kept between sessions.

The game starts moving as soon as the window opens, with the snake heading
down from the middle of the board.

Controls
--------
Arrow keys      Change direction (up, down, left, right)
Enter           Start a new game after "Game over"

Direction is polled once per game tick, and the snake cannot reverse straight
into itself: while it is moving right, Left is ignored, and the same for the
other three pairs.

How to run
----------
Prerequisites:

  - Windows. The project targets net8.0-windows and uses Windows Forms, so it
    does not build or run on macOS or Linux.
  - The .NET 8 SDK, or Visual Studio 2022 with the ".NET desktop development"
    workload installed.

From a terminal, in the repository root:

  dotnet run --project SimpleSnakeGame

In Visual Studio: open SimpleSnakeGame.sln and press F5.

<!-- Screenshots
-----------
[TODO: add a screenshot of the game window]

[TODO: add a short GIF of a run, from the first food to game over] -->

How it plays
------------
- The board is a 613 x 550 picture box divided into 16 x 16 cells, which gives
  38 columns and 34 rows of playable cells.
- A timer drives the game. Its interval is 1500 / 16 = 93 ms, so the snake
  moves about 11 cells per second.
- The snake starts as a single segment at cell (10, 5), moving down.
- Each food item is worth 100 points, and each one eaten adds a segment to the
  snake.
- Hitting a wall or the snake's own body ends the run. The final score is shown
  on screen, and Enter starts a new game.
- The high score is read from and written to highscore.txt in the working
  directory.

Project structure
-----------------
SimpleSnakeGame.sln            Solution file
SimpleSnakeGame/
  Program.cs                   Entry point; creates and runs the SnakeGame form
  Form1.cs                     The game: state, loop, input polling, movement,
                               collision, scoring and high score
  Form1.Designer.cs            Form layout: picture box, score labels, timer,
                               and the KeyDown/KeyUp wiring
  Form1.resx                   Default form resources
  Core/
    Settings.cs                Game constants and current state
    Directions.cs              Up / Down / Left / Right enum
    Input.cs                   Keyboard state: set on key events, read by the loop
    Circle.cs                  An X/Y cell coordinate, for segments and food

How it works
------------
Game loop. A Windows Forms Timer, started in the form constructor, calls
UpdateScreen on every tick. Each tick either handles the game-over state or
reads the current direction, moves the snake, and invalidates the picture box
so it repaints. The board itself is painted in pbCavcas_Paint.

Input. KeyDown and KeyUp on the form write each key's state into a static
Hashtable in Input, true while the key is held and false when it is released.
The tick polls that table through Input.KeyPressed rather than reacting to key
events directly, so a direction change takes effect on the next tick.

Movement. MovePlayer walks the segment list from tail to head, copying each
segment into the position of the one in front of it, then moves the head one
cell in the current direction.

Growth and scoring. When the head lands on the food cell, Eat appends a new
segment at the current tail position, adds Settings.Points (100) to the score,
updates the score label, and generates a new food position.

Collision. In the same head update the game checks three things: whether the
head left the board, whether the head now shares a cell with any body segment,
and whether the head reached the food. The first two call Die, which sets
Settings.GameOver and ends the run; a new high score is saved at that point.

Rendering. Every segment is drawn as a filled ellipse one cell in size, black
for the head and green for the body, on a light blue background, with the food
as a red ellipse. There are no image or sound assets; everything is drawn with
GDI+.

High score. LoadHighScore reads highscore.txt at the start of each game, and
SaveHighScore writes it back when a run beats the stored value.

Tech stack
----------
Language:   C#
Framework:  .NET 8 (net8.0-windows)
UI:         Windows Forms (UseWindowsForms)
Output:     WinExe desktop application
Settings:   Nullable enabled, implicit usings enabled
Packages:   none, no NuGet dependencies

Notes
-----
- There are no tests. The solution contains one project and no test project.
- Food is placed at a random cell with no check that the cell is empty, so it
  can occasionally appear underneath the snake's body.
- Game state lives in static fields on Settings. That keeps the code short, but
  it limits the game to one instance per process.
- The bin/ and obj/ build output is committed to the repository.
