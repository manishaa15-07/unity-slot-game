# Slot Machine

Three-reel Unity slot game. Win when all three payline symbols match.

## Run
Run `bash setup.command` (macOS) or double-click `setup.bat` (Windows) to install the tools and open the project. Manual steps:
1. Unity Hub > Add project from disk > this folder (Unity 6 LTS).
2. The scene `Assets/Scenes/Game.unity` is generated on first open (or use **Slot Game > Rebuild Scene**). Open it and press Play.
3. WebGL: **Slot Game > Build WebGL**, then `cd Build/WebGL && python -m http.server` and open http://localhost:8000.

Controls: SPIN button, lever or Space. Arrows change the bet (10 / 50 / 100).

## Payouts (x bet)
Cherry 6, Bell 10, BAR 25, Seven 100. Return to player is 95.4% before the bonus; hit rate 10%.

## Bonus
Three sevens award 5 free spins at the same bet. Suspense delay on the last reel, lever animation, sound, paytable and restart popups.

## Approach
Rules (Wallet, PayoutCalculator, SlotMachine) are separate from animation (Reel) and display (SlotUI).
The result is drawn with System.Random before the reels move. This is fair for a demo, not a certified RNG.
An editor script assembles the scene so layout is reproducible from code.
