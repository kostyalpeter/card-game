# Card It!

## A tactical card-battler where every choice matters—and dying deletes your save.

<img width="1687" height="947" alt="Képernyőkép 2026-10-31 151257" src="https://github.com/user-attachments/assets/23fd27b4-38a5-4377-97be-cfa85d3f4c01" />


------------------------------------------------------------------------------

## Description

This is a Card game, if you couldnt tell.
You need to play out your card to damage and finially defeat your enemy.
Different enemies have different types of attacks, some even have a ability or something unique.
But don't worry you can see all of the informations about your enemy on their card.
If you die, you lose one of your hearts and Will be sent back to the previous enemy level.
You can even customize what music you play.
If you really wanna get into tactics you can sell your cards. Sell cause you can buy more in the shop,
You can even buy upgrade your cards till level 9! It's only good to buy damage cards though, cause the other cards dont get buffs from level ups,
so if you get those in the shop... well, unlucky.
You can get card upgrades from the shop BEFORE buying them, thats how it works in this game.
So build a good deck (max 10, min 3 cards) and defeat all your enemys.
Oh and what if you lose all your hearts and die? Well, then you lose your save and your game closes.
There is a console in the game, you can find the commands for it in the game files.
Oh and if your game is buggy a little bit (cards arent on place or i cant play out a card) type in the console "game fix" and it will be fixed.

## Ai use

- Bug fixes
- Card animation

## How to open the game

First step is to download the right folder from the game's [itch.io](https://just-paprika.itch.io/card-it) site!

Extract it!

### Windows

- Open the extracted folder
- Open the "card.exe" file

### Mac

- Open the "Card It! - Mac.app"
- If MacOs blokks it (Unidentified Developer / Gatekeeper) :
  - Go to System settings > Privacy & Security
  - Scroll down and click "Open Anyway"
- If it says that the file is damaged :
  - Open terminal and run this command : xattr -cr /path/to/Card It! - Mac.app

 ### Linux

- Right click on the "Linux.x86_64" file
  - Properties > Permissions > Allow executing file as program
  - Or open terminal
  - Run this command : chmod +x Linux.x86_64
- Start by double clicking it or from terminal : ./Linux.x86_64

## How to open it in Unity

Unity version 6.2

1. download the game from GitHub and unzip it
2. open unity hub
3. click add
4. click add from disk
5. select the game you downloaded
6. if it shows a yellow error right beside the name, click on it and click install version
7. open the project

## In game commands

| Command | Description |
| :--- | :--- |
| `heal` | Heals `healamount`. |
| `heal X` | Heals `X` amount. |
| `heal set X` | Sets `healamount` to `X`. |
| `heal player X` | Heals player `X` amount. |
| `heal enemy X` | Heals enemy `X` amount. |
| `gold` | Adds `goldamount`. |
| `gold X` | Sets gold to `X`. |
| `gold set X` | Sets `goldamount` to `X`. |
| `gold add X` | Adds `X` gold. |
| `gold remove X` | Removes `X` gold. |
| `hp set X` | Sets player HP to `X`. |
| `hp remove X` | Removes `X` from player HP. |
| `hp add X` | Adds `X` amount to player HP. |
| `hp set Y X` | Sets `Y` HP to `X`. |
| `hp remove Y X` | Removes `X` HP from `Y`. |
| `game fix` | Fixes the game if it's stuck. |
| `time stop` | Stops the timer. |
| `time unstop` | Unstops the timer. |
| `time set X` | Sets timer to `X`. |
| `time add X` | Adds `X` to timer. |
| `time remove X` | Removes `X` from timer. |
| `time speed X` | Speeds up the timer (only works with whole numbers and numbers >= 1). |
