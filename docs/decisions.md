# Decisions for the owner

Questions the plan needs answered before building starts. Each has a few choices and a recommendation, in plain words. Nothing here is decided until the owner says so; the roadmap is written on the recommendations. The reasons behind them are in the [design note](design-note.md). Written 1 December 2026.

## 1. What is the app built with?

- **A. Keep C# and Avalonia, as the empty skeleton already is. (Recommended)** Best for playing video and discs, and it's the language you know. The cost: the suite's shared themes need a small converter, and the app doesn't share JavaScript code with the others.
- **B. Switch to Electron, like the other apps.** Shares everything directly, but can't play DVDs, DTS or old video formats without a native player bolted on, which brings the same work back.
- **C. Something else (Qt, Rust).** A new language for no clear gain.

## 2. Read aloud from the shared code (`recon-core`): does Media Player take it?

- **A. No. (Recommended)** A player has nothing to read aloud, and it would mean carrying a second programming system inside the app. The "every app works alone, shares what it needs" rule still holds: it doesn't need it.
- **B. Yes, as a feature** (for example reading out track names). Costs a lot for very little.

## 3. Copy-protected discs and commercial DVDs

Playing a store-bought DVD or Blu-ray means opening its copy protection. The tool for that is GPL, which can't go in a proprietary app, and the law about it differs by country.

- **A. Don't support them. Play and copy only your own discs and unprotected ones. (Recommended)** Safe to ship everywhere. Matches the roadmap.
- **B. Support them later, after legal advice for each country.** Possible, costs a lawyer and a lot of work.
- **C. Support them now.** Not recommended.

Note: step zero also checks whether even *unprotected* DVD menus can ship in the licence-safe player. If not, v1.8 shrinks to playing the main movie, or goes.

## 4. Can a skin contain code?

- **A. No. A skin is pictures plus a simple layout list. (Recommended)** A skin downloaded from anywhere can't do harm. It does everything a skin needs to do.
- **B. Yes, full layout language as in the specification.** More power, and a skin from outside could run things on the person's computer.

## 5. Rare formats

The specification lists dozens: DivX menus, Bink, RealMedia, Flash, tracker music and more.

- **A. Promise only what we have tried. Keep a published list of "works" and "fails". Add tracker and game music in v1.10. Drop Flash `.swf`. (Recommended)** Honest, and nothing is promised that the player can't do.
- **B. Promise the whole list.** We can't keep it: some formats have no licence-safe player, and some are dead.

## 6. What does the first alpha hold?

- **A. A plain, solid player: play, queue, subtitles, tags, themes, installer. No skins, no library, no discs. (Recommended)** Useful the day it's installed, and quick to test.
- **B. Include skins.** The skins are the whole point of the app's name, but they're the riskiest part, and a late alpha is a worse test.

## 7. Add-ons from outside (visualisers, effects, tag lookups made by other people)

- **A. Not for now. (Recommended)** Add-on code runs inside the app with the same access, so letting strangers write them needs a plan first. The roadmap parks it.
- **B. Yes, from the start.** Faster to a plug-in system, slower to a safe one.

## 8. Which systems does the alpha run on?

- **A. Windows only for the alpha, built and tested by the automated tests on all three; Mac and Linux are fully supported from 1.0. (Recommended)** You test on the machine you have; the other two are covered by the tests until 1.0.
- **B. All three from the first alpha.** Matches the suite's promise earlier, and costs a Mac and Linux build to hand around.

## 9. Codec patents

Playing H.264, HEVC, AAC, AC-3 and DTS can carry patent costs that depend on the country and on whether the codec comes with the system. RT Audio Studio chose to leave out the `.m4b` maker on Linux for this reason.

- **A. Ship the player's own decoders everywhere, and ask for legal advice before 1.0. (Recommended)** Same as VLC. The alpha is for you and a friend, so the risk now is small.
- **B. Use each system's own decoders.** Patents are then the system maker's problem, but you lose many formats and write three versions.
- **C. Fewer formats on Linux, like Audio Studio.** A middle road.

## 10. What comes after the alpha?

The roadmap order is: v1.0 finished player, library and playlists, audiobooks, Audio CDs, sound, skins, visualisers, suite links, video discs, CD copying, tracker music.

- **A. Keep that order. (Recommended)** Audiobooks come early because RT Audio Studio will be making them and it needs a place to listen. Skins come after the player is solid.
- **B. Skins earlier**, straight after the library, because they're what makes it Recon's. They then ride on a less-tested player.
- **C. Another order you prefer.**

## 11. Can you test discs?

Audio CDs and DVDs need a working drive and a few discs to try, including a scratched one.

- **A. Yes, there's a CD/DVD drive on the Windows PC and a few discs. (Recommended answer if true.)** v1.3 can be tested for real. Mac and Linux need a drive on those machines too, or those parts stay "built but untested" in the notes.
- **B. No drive.** v1.3, v1.8 and v1.9 can't be tested and wait until you have one.
