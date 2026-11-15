Reflective Development Journal – Pixel Sprint (CA2, Weeks 5–9)

Weekly bullets
Week 5: I made the four scenes (Boot, Menu, Game, Result) and a GameManager that keeps track of the game state. The road pieces are reused from a pool instead of being created and destroyed. Scene loading uses Awaitable so the loading screen does not get stuck.
Week 6: I added coins. You get 3 coins for every obstacle you pass and 25 for reaching 600 m. You can spend coins on an upgrade that makes switching lanes faster. I also added telemetry events that are saved on the phone.
Week 7: I added a frame-time logger, a performance overlay and Adaptive Performance.
Week 8: I built a release-signed APK and installed it on my Samsung Galaxy S22.
Week 9: I added quality levels, jump and slide, and changed the cubes into real 3D models. I also made the road wider.
Description

My idea was that the game is only swipe right and swipe left. Then I changed my mind and made my character jump and slide over and under obstacles. I did this because only moving left and right got boring quickly, and I wanted the player to have more things to do. Now there are three obstacles and each one has one answer: change lane for the dumpster, jump over the low barrier and slide under the beam.

I know this went against my scope lock in the MDA. I still did it because the new moves use the same swipe code and the same road pieces, so it did not take long. I updated my MDA and README so they match the game.

To help new players, the first run always shows the three obstacles in order, one at a time, and a hint on the screen tells you what to do. The game gets harder because the speed goes up from 9 to 16 m/s.

At the end I changed the cubes into free 3D models. The player is a robot from Quaternius and the obstacles and street lamps are from Kenney. I kept the cubes as hitboxes and stretched the models to fit them, so what you see is what you hit.

Evaluation

What worked

Pooling. Road pieces are reused, so the game does not keep making new objects while you play.
Pause and back button. The game pauses when I press Home or get a notification, and the back button opens the pause menu.
Telemetry. Once it looked like I died in the wrong lane. I added my position and the obstacle's position to the crash log, and both said 1.60. So the game was right and I had just misread the screen. The data stopped me from "fixing" code that was already working.

What did not work the first time

After about 150 m no more obstacles appeared. I explain this below.
The robot was much too big at first and then much too small. This was because its size was measured with its arms stretched out.
The railing model looked stretched and strange, so I changed it to a concrete barrier.
On the deadline day I got locked out of my GitHub account because of two-factor authentication. I copied my repo with all its history and put it on a new account.

Performance

What I measured	My budget	Result
Frame time (Editor)	16.7 ms	about 16.9 ms average, 18 ms 99th percentile
Time until the menu works (Editor)	under 3 s	about 0.4–0.5 s
APK size	under 80 MB	35.9 MB

The APK is well under my budget, and in the Editor the game runs close to 60 fps. I did not have enough time to do the full measurements on my phone (memory, garbage per frame, cold start and the 10-minute heat test). This is the biggest gap in my evidence and it is the first thing I will fix for CA3.

Analysis

The biggest problem was that the road went empty after about 150 m.

The game is supposed to add one empty "rest" piece after every six obstacle pieces. My code checked if the number of obstacle pieces divided by 6 had no remainder. The problem is that this number only goes up when an obstacle piece is added. So when it reached 6, the game added an empty piece, the number stayed at 6, and the game kept adding empty pieces again and again. That is why the road was empty after about 150 m.

First I made the bug happen again in Unity so I knew it was real. Then I tested the spawn order in a small script outside Unity to see exactly what was happening, instead of guessing. I fixed it by using a second counter that goes back to zero after every empty piece. Now obstacles keep coming all the way to 600 m, with a rest piece about every seventh piece.

What I learned is that when a rule depends on a counter, I need to check that the counter can still change after the rule happens. I also learned to test my ideas with data before changing code.

I also learned something from the 3D models. A character's size in its default pose is not the size it looks in the game. Measuring the robot by its height instead of its widest part fixed it.

Action (plan for CA3)
Measure on my phone: do a full Profiler test and the 10-minute heat test, and show numbers before and after one improvement.
Test more situations: pausing, no internet, battery saver, low memory and starting the app, on my phone and a friend's phone. I will write any problems in KnownIssues.md.
Use telemetry to balance the game: look at where players die most and change the road pieces and speed based on that.
Get more testers: share the APK and get at least ten people to fill in a survey.
References

Anthropic (2026) Claude [AI assistant].

Android Developers (2026) App startup time. Available at: https://developer.android.com/topic/performance/vitals/launch-time (Accessed: 9 November 2026).

Hunicke, R., LeBlanc, M. and Zubek, R. (2004) 'MDA: A formal approach to game design and game research', Proceedings of the AAAI Workshop on Challenges in Game AI.

Kenney (2026) City Kit (Roads) [3D assets, CC0]. Available at: https://www.kenney.nl/assets/city-kit-roads (Accessed: 12 November 2026).

Nystrom, R. (2014) Game Programming Patterns. Genever Benning.

Quaternius (n.d.) LowPoly Robot [3D asset, CC0]. Available at: https://quaternius.itch.io/lowpoly-robot (Accessed: 12 November 2026).

Unity Technologies (2026) Unity 6.6 Manual: Awaitable. Available at: https://docs.unity3d.com/6000.6/Documentation/ScriptReference/Awaitable.html (Accessed: 15 November 2026).

AI assistance: I used Claude to help write a draft of this journal. I edited it myself.