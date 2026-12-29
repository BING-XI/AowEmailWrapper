# Changelog

Each versioned release is described here. The section for a version is also the text of its GitHub
release; CI publishes it when a `v<version>` tag is pushed (see "Releasing a version" in the README).

## Unreleased

- The tray icon keeps the normal sun or waiting-turn envelope in view while checking for mail or sending a turn:
  the green downward or upward arrow now sits in the bottom-right corner over it, instead of replacing the icon.
  The generated tray icons are also written with full alpha transparency, which removes the black square and
  bottom-edge artefacts seen under Wine.
- The checking arrow no longer lingers on the tray icon:
  - Re-opening the inbox after checking the Sent folder, removing wrapper notices, and deleting or archiving mail
    no longer trigger another mail check right away (or loop when the Sent folder has to be opened on each scan).
  - Syncing read mail with the Activity Log, connecting or reconnecting, and loading Turn history still finish
    before shutdown, but no longer hold the tray icon on Checking or leave it stuck there.
- Under Wine in KDE Plasma's Wayland session:
  - The tray menu opens at the tray icon with Plasma 6.8 and with a panel thicker than 200 pixels too. There
    2.1.18 opened it on another monitor.
  - The menu opens 5 pixels above and to the left of the click where there is room, so it no longer covers the
    icon.
  - The menu closes when you click the desktop or another window, and when you press Escape. Until now it often
    stayed open. A click on Plasma's panel still leaves it open.
  - The menu stays a menu. Once the pointer had rested on one of its items, Wine handed it to KWin as an
    ordinary window, listed in the window switcher.
  - The tray icon's tooltip opens at the icon. It opened where Plasma wrongly reported the click, often on
    another monitor.

## 2.1.18

- Under Wine on Linux, in KDE Plasma's Wayland session with more than one monitor, the tray menu opens at the
  tray icon. It opened where Plasma wrongly reported the click, often on another monitor.

Run `AowEmailWrapper-2.1.18-setup.exe` on Windows 10 or later, or let an installed Wrapper fetch it through
*Check for updates* on the Settings tab. Accounts and settings carry over.

## 2.1.17

- Playing from two computers, a desktop and a laptop say, with a Wrapper on each and one mailbox. Until now the
  Wrapper that checked first downloaded a turn and marked its email as read, and the other never saw it; a turn
  answered on one computer stayed waiting on the other. After each mail check the Wrapper now compares the read
  turns in the inbox and the turns in the Sent folder with its Activity Log. A turn you have not answered that the
  other computer downloaded is filed here as well, and a turn you answered there shows as *Sent* here. With IMAP
  accounts whose sent mail is kept in the mailbox's Sent folder, as Gmail and Outlook do.
- *Turn history* on the Activity Log's right-click menu lists a game's emails as your mailbox holds them, newest
  first: when each turn came and from whom, when you sent yours and to whom, and the turn's number, under the
  order the players take their turns in. It shows at a glance whose turn it is and where a game went wrong.
- Going back a turn: in *Turn history*, pick the email an earlier turn came in and choose *Load this turn*. Its
  save replaces the game's and the game shows as *Received* again, whatever happened since. Until now an earlier
  turn could only be had by marking its email as unread, and a resent one was ignored once you had played on.

Run `AowEmailWrapper-2.1.17-setup.exe` on Windows 10 or later, or let an installed Wrapper fetch it through
*Check for updates* on the Settings tab. Accounts and settings carry over.

## 2.1.16

- A copy of a game that can be reached by two paths is listed once on the Games tab. It was listed once per
  path, and *Move to* on the Activity Log, from the one entry to the other, deleted the game's turn files. A
  folder has two paths through a junction, for example, and under Wine on Linux, where a game kept in the
  Documents folder is reached both as `C:\users\<name>\Documents` and under the drive letter of the Linux
  file system.
- The Wrapper runs on Linux under Wine, installed with the Windows setup into the Wine prefix the games run
  in; the README's *Linux* section has the commands.

Run `AowEmailWrapper-2.1.16-setup.exe` on Windows 10 or later, or let an installed Wrapper fetch it through
*Check for updates* on the Settings tab. Accounts and settings carry over.

## 2.1.15

- *Restart turn* takes the occasion a little more seriously.

Run `AowEmailWrapper-2.1.15-setup.exe` on Windows 10 or later, or let an installed Wrapper fetch it through
*Check for updates* on the Settings tab. Accounts and settings carry over.

## 2.1.14

- *Restart turn* on the Activity Log's right-click menu puts a waiting turn back as it arrived, downloading it again
  from its email, so you can play the turn again from the start. It takes the newest email in the Inbox from the
  player who sent the turn whose save game has the turn's name, changes nothing in the mailbox, and is offered for one
  Received line at a time, needs an IMAP account and waits until the game is closed.

Run `AowEmailWrapper-2.1.14-setup.exe` on Windows 10 or later, or let an installed Wrapper fetch it through
*Check for updates* on the Settings tab. Accounts and settings carry over.

## 2.1.13

Thanks to BING-XI for this release.

- More turns lost to an update that closed the Wrapper in the middle of a mail check are recovered. 2.1.12 filed
  such a turn only when its game still had the copy of your last turn kept for *Resend*, but up to 2.1.11 a turn
  that arrived while the update was still downloading deleted that copy. A game without the copy now counts too
  when its turn file was written more than 26 hours after your turn went, which no change of time zone can account
  for.
- *Resend* sends the turn as a new email. It used to go out as the very email of the first send, and a mailbox that
  already held that email, as Gmail's do, dropped the second, so a player whose first copy had gone astray never got
  it. Version 1's resends did arrive. A resend says when the turn was first sent, and a Wrapper whose player has
  sent their own turn in that game since leaves it out, so a resend to a player who did get the turn cannot put an
  old turn back as waiting.
- Emails from the Wrapper no longer carry your computer's name. The Wrapper's own mail server put a *Received* line
  naming it on every turn, and each email's Message-ID was made on it. Message-IDs are now made on the domain of
  your email address.

Run `AowEmailWrapper-2.1.13-setup.exe` on Windows 10 or later, or let an installed Wrapper fetch it through
*Check for updates* on the Settings tab. Accounts and settings carry over.

## 2.1.12

Thanks to BING-XI for this release.

- A turn no longer goes unannounced when the Wrapper closes in the middle of a mail check, as an automatic update
  at start-up could. The turn was put in the game's folder and its email marked as read, but the Activity Log never
  recorded it, so the game stayed *Sent* with no envelope or notification. Before it closes, to install an update,
  on *Exit* or to restart in another language, the Wrapper now lets a mail check under way finish and starts no new
  one, and an email is marked as read only once its turn is in the Activity Log. A turn whose save could not be
  written, to a locked file say, is left unread too and tried again; it used to be marked as read.
- A turn already lost this way is filed and announced when the Wrapper next connects to an IMAP mailbox. Its game
  shows as *Sent*, but the game's folder holds a save written after your turn went, and a read email from one of the
  game's players carries that very save.
- With several accounts, a turn that arrived while another account was still being checked could go without its
  notification. It is now shown once the checks are done.

Run `AowEmailWrapper-2.1.12-setup.exe` on Windows 10 or later, or let an installed Wrapper fetch it through
*Check for updates* on the Settings tab. Accounts and settings carry over.

## 2.1.11

- Notices between Wrappers ("AoW Wrapper: ...") are picked up and removed from the inbox even when they
  were already opened, by a phone's mail app or webmail, before the Wrapper checked. Until now such a notice
  stayed in the inbox for good. With IMAP accounts; POP3 accounts already handled them.

Run `AowEmailWrapper-2.1.11-setup.exe` on Windows 10 or later, or let an installed Wrapper fetch it through
*Check for updates* on the Settings tab. Accounts and settings carry over.

## 2.1.10

- A copy of a game the Wrapper finds after it started, through Rescan, Add folder, a change on the Games tab
  or the first background scan, now has its email settings pointed at the Wrapper straight away. Before,
  that waited for the next start of the Wrapper, so a copy installed later (Ziggurat, say) could not send
  its turns through the Wrapper in the meantime.
- Starting a game from the tray or the Activity Log first puts its email settings right if something else,
  such as the game's own setup program, has changed them since. The log says when settings were corrected.

Run `AowEmailWrapper-2.1.10-setup.exe` on Windows 10 or later, or let an installed Wrapper fetch it through
*Check for updates* on the Settings tab. Accounts and settings carry over.

## 2.1.9

Thanks to BING-XI for both changes in this release.

- A double-click on the tray icon opens the waiting turn at the top of the Activity Log, and each further
  double-click the next one down; with no turn waiting it opens the main window. A single click opens the main
  window.
- Opening a turn while its game is already running brings the game to the front with a notification naming the
  turn to load in it, as a running game cannot be told to load one. A copy of the game started outside the
  Wrapper is brought to the front too, rather than started a second time.
- Changes on the Settings tab are applied and saved at once, as those on the Games and Aliases tabs already
  were: a box or a choice as you make it, the name sent with your turns and the data port when you leave the
  field. Only the Accounts tab still waits for *Save Settings*, as saving it reconnects every account. A new
  data port takes effect straight away, and choosing a language offers the restart it needs.

Run `AowEmailWrapper-2.1.9-setup.exe` on Windows 10 or later, or let an installed Wrapper fetch it through
*Check for updates* on the Settings tab. Accounts and settings carry over.

## 2.1.8

Thanks to BING-XI for this release.

- A game can be paused: *Mark as Paused* on the Activity Log puts aside a turn you hold, for instance while
  another player replays theirs. A paused game shows no envelope on the tray, but its file stays in EmailIn
  and a double-click still opens it; other players asking *Who has the turn?* are told you have it. *Resume*
  makes it Received again, and a new turn of the game ends the pause. Pausing a game marked as ended by mistake
  brings its files back out of the Ended folders. A paused game is kept in the activity log as the received
  game it is, with the pause beside it, so going back to an older Wrapper costs nothing more than the envelope
  coming back.

Run `AowEmailWrapper-2.1.8-setup.exe` on Windows 10 or later, or let an installed Wrapper fetch it through
*Check for updates* on the Settings tab. Accounts and settings carry over.

## 2.1.7

Thanks to BING-XI, who contributed everything in this release.

- *Who has the turn?* no longer drops its *probably with* guess when that player's Wrapper answers about an
  earlier turn. Such an answer only means the turn has not reached their Wrapper yet, so it is most probably
  in their inbox: the *Who has it* column keeps naming them, and the notification says their Wrapper has not
  received it. Before, with several games asked about, the guesses vanished one by one as those answers came
  in, leaving a name only on games whose holder's Wrapper had claimed the turn. Games asked about before show
  the guess again from the answers already stored, without asking anyone again.
- The Activity Log has a *Who has it* column for what *Who has the turn?* found out, instead of a note in the
  Status column, so games asked about together each keep their own answer in plain sight.
- A sent turn's line is dated and numbered from when it went out, not from when it arrived. *Age*, the amber
  and pink lines and the dates other players' *Who has the turn?* receive now count from the send, and the
  *Turn* column shows the turn you sent.
- The *Who has it* column names the player you sent a turn to as soon as you send it, without asking anyone.
  Before, it stayed empty until someone's Wrapper answered, so in a game where nobody else runs the Wrapper it
  never said anything, though the Wrapper already knew where the turn had gone.
- When you send a turn, the Wrapper tells the game's other players' Wrappers whom it went to, so every Activity
  Log in the game follows the turn without anyone asking *Who has the turn?*. Nobody is told unless their own
  Wrapper has asked to be, which it does quietly on every turn and message it sends while the setting is on, so
  a player without the Wrapper, on an older version, or who has switched it off is never sent anything, and a
  player who stops using the Wrapper stops being told within 90 days. *Share where turns go with other Wrappers* on the Settings
  tab switches both halves off.
- The Aliases tab's list has a right-click menu: *Copy email address* copies the selected lines' addresses
  (Ctrl+C does too), next to *Edit...* and *Remove*.

Run `AowEmailWrapper-2.1.7-setup.exe` on Windows 10 or later, or let an installed Wrapper fetch it through
*Check for updates* on the Settings tab. Accounts and settings carry over.

## 2.1.6

Thanks to BING-XI for both changes in this release.

- Age of Wonders 1 started from the Wrapper opens with the waiting turn loaded instead of at the main menu:
  from its entry on the tray menu, from the notification, or with a double-click on a received turn in the
  Activity Log. When several turns wait in one copy, the tray menu loads the one that has waited longest. A
  turn you have sent is not loaded again. Shadow Magic and MP Evolution read nothing from the command line, so
  they still open at their main menu.
- The Aliases and Games tabs no longer carry a paragraph of explanation under the list, so each list runs to
  the bottom of its tab. The Games tab keeps one line saying where a turn goes, and the Manual still covers
  both tabs in full.

Run `AowEmailWrapper-2.1.6-setup.exe` on Windows 10 or later, or let an installed Wrapper fetch it through
*Check for updates* on the Settings tab. Accounts and settings carry over.

## 2.1.5

### Fixed

- The tray menu lists the copy a label's turns go to first and under the plain name, so one click on *Age of
  Wonders (Ziggurat)* starts the copy that counts. Another copy with the same label is named by its folder as
  well, as *Age of Wonders (Ziggurat, Age of Wonders zig)*. In 2.1.4 the copies were listed by folder, so an
  older Ziggurat copy could come first under the same name as the real one. The *Move to* menu on the Activity
  Log names copies the same way.

Run `AowEmailWrapper-2.1.5-setup.exe` on Windows 10 or later, or let an installed Wrapper fetch it through
*Check for updates* on the Settings tab. Accounts and settings carry over.

## 2.1.4

- Every copy of a game now carries a label, filled in from what its folder holds, and several copies may share
  one. Where a turn goes no longer depends on which copy was found first: a game stays in the copy it was last
  played in, whatever label the turn carries; a new game goes to the default copy of its label, which is the
  game's default copy when it carries the label, else the copy started through the mod's own executable
  (Ziggurat's `AoWz.exe` over an older copy that only has its text tables); and only then to the game's default.
  The Games tab marks that copy in the *Default* column. Before, an older Ziggurat copy found before the
  real install took its label and every Ziggurat turn with it, while the real copy showed a greyed-out label
  that routed nothing.

Run `AowEmailWrapper-2.1.4-setup.exe` on Windows 10 or later, or let an installed Wrapper fetch it through
*Check for updates* on the Settings tab. Accounts and settings carry over.

## 2.1.3

Most of this release came from BING-XI: the Aliases tab, the resizable window and column fitting, the white-text
look, the tray menu envelope and the first-turn fix. Thank you.

- New *Aliases* tab: your own list of the people you play with, each email address with the name you know
  them by. The Activity Log and the Wrapper's messages show the name instead of the address. A turn from an
  address on the list is not marked as coming from a new sender.
- Names travel with turns, so only one player in a game has to fill in the Aliases tab. Set your own under
  *Name sent with your turns* on the Settings tab (setting up an account asks for it too). Your turns carry it
  and the names your list has for that game's other players; names on a turn from a player you know are added
  to your list, marked with who shared them. A stranger's turn adds nothing, a name you already have is never
  replaced, and a shared name does not count as having met that address.
- The main window can be resized and maximised, opens half as wide again as before, and remembers its
  size. The settings forms keep to their usual width; the lists take the whole window.
- AoWx copies and their turns show AoWx's own grey dragon on the tray menu and in the Activity Log, as
  Ziggurat's do with its purple one.
- A third look on the Settings tab, *Age of Wonders (white text)*: the Age of Wonders look with its text on dark
  brown in white instead of gold (buttons, tabs, list headings, the title bar and the tray menu), and disabled
  buttons and menu items in a muted grey. In both Age of Wonders looks the arrow to a submenu now takes the
  colour of its text; it was black and hardly showed.

### Fixed

- Dragging column edges in the lists behaves. Widening a column no longer leaves the list scrolled sideways
  and narrowing one no longer leaves a gap: when you let go, the last column gives or takes the room. Dragging
  the File Name column no longer stops it filling the list, and a width dragged on it is no longer lost at the
  next start. A long Status no longer squeezes File Name down to a sliver or pushes the last columns off the
  side: at any window size every column stays on screen, with long text shortened and shown whole in the
  row's tooltip. Double-click a column's edge to hand it back to automatic sizing.
- In the Age of Wonders look, column headings are no longer cut short ("T…" for Turn): the columns were sized
  for the list's own font, not the wider serif the headings are drawn in.
- The tray menu shows an envelope next to a game again when a turn for it has arrived. Since version 2.0
  the envelope was drawn just past the menu's right edge, out of sight.
- The first turn sent in a new game shows its copy at once (Ziggurat's purple dragon and its label, for
  instance). Before, the Activity Log showed it as the plain game until the list was next redrawn, though
  the turn had gone out from, and was recorded under, the right copy.

Run `AowEmailWrapper-2.1.3-setup.exe` on Windows 10 or later, or let an installed Wrapper fetch it through
*Check for updates* on the Settings tab. Accounts and settings carry over.

## 2.1.2

- Column widths you drag on the Activity Log and the account list are remembered, and come back the next
  time the Wrapper starts.
- Ziggurat copies and their turns show Ziggurat's own purple dragon on the tray menu and in the Activity
  Log. Thanks to BING-XI for the contribution.

### Fixed

- Dragging a column edge or resizing the window no longer makes the text in the lists flash.

Run `AowEmailWrapper-2.1.2-setup.exe` on Windows 10 or later, or let an installed Wrapper fetch it through
*Check for updates* on the Settings tab. Accounts and settings carry over.

## 2.1.1

- Choosing a game on the tray menu while it is already running brings it to the front, restoring it
  if it was minimized. Before, the click did nothing.
- Starting the Wrapper while it is already running, from the Start menu or a desktop shortcut, shows
  the running Wrapper. Before, the second start quietly did nothing.
- "Where is the turn?" on the Activity Log's right-click menu is now called "Who has the turn?", in every
  language.
- When nobody's Wrapper claims a turn, "Who has the turn?" works out who most probably has it: the
  newest send any answer reports (yours included) went to a player who has not answered, typically one
  without the Wrapper. The Status column then says "probably with" that player, and the answer's
  notification says why. The question email now asks who has the turn, too.

### Fixed

- *Show* on the tray icon brings the window back where you left it, at its full size. On some versions of
  Windows it could stay minimized so that nothing appeared, come back as a thin bar, or reappear in the
  middle of the screen.
- The Wrapper no longer closes at start without a word when the port the games hand their turns to is
  already taken, for example by another Windows user's Wrapper. It says which port is busy and which
  setting to change, and keeps running.
- Fixed a rare crash at start when the first mail check began before the window had finished loading.

Run `AowEmailWrapper-2.1.1-setup.exe` on Windows 10 or later, or let an installed Wrapper fetch it through
*Check for updates* on the Settings tab. Accounts and settings carry over.

## 2.1.0

- Clicking the "games waiting" notification starts the game when all the waiting turns belong to one
  copy of it; otherwise it opens the Activity Log.
- The Wrapper looks for a new version once a day while it runs, not only when it starts, so one that
  started offline or runs for days still finds updates. An automatic install waits while a game started
  from the tray is running, a turn is being sent, or settings are unsaved.
- Exit on the tray menu and installing an update offer to save unsaved changes on the Accounts and
  Settings tabs instead of dropping them.
- Every language now has every text. Until now 10 to 24 texts per language quietly appeared in English;
  among them the Where is the turn? feature, new-sender warnings and the Details button of error messages.
- The splash screen no longer stays on screen when the Wrapper loads faster than the splash appears.
- Started from the Start menu, the Wrapper goes straight to the tray instead of leaving an invisible
  minimized window behind that showed up in Alt+Tab.
- A turn that arrives while the Activity Log is being drawn or saved can no longer upset it.
- Switching autostart off removes only this installation's own autostart entry.

Run `AowEmailWrapper-2.1.0-setup.exe` on Windows 10 or later, or let an installed Wrapper fetch it through
*Check for updates* on the Settings tab. Accounts and settings carry over.

## 2.0.9

- A game whose executable came out of a downloaded zip, as a mod's does, starts from the tray menu without
  Windows asking "The publisher could not be verified". In 2.0.8 that question opened behind other windows
  while the Wrapper sat in the tray, so the game seemed not to start. The game is now started directly;
  only when Windows insists on elevation does the usual permission prompt appear.

Run `AowEmailWrapper-2.0.9-setup.exe` on Windows 10 or later, or let an installed Wrapper fetch it through
*Check for updates* on the Settings tab. Accounts and settings carry over.

## 2.0.8

- The games on the tray menu start again. Since version 2.0 the click failed with "The system cannot
  find the file specified", silently, every later click was ignored, and the tray menu itself could
  stop opening until the Wrapper was restarted. A start that fails now says so and the next click
  tries again, and no failure of a tray menu action can leave the menu in that state.
- A turn that arrives is announced with a notification saying how many games are waiting, not only by
  the tray icon turning into an envelope. Windows hides the icon of a newly installed program behind
  the taskbar's arrow, and version 2.0 counts as new even where version 1 ran, so the envelope was often
  out of sight; the manual and quick start say how to keep the icon in view.

Run `AowEmailWrapper-2.0.8-setup.exe` on Windows 10 or later, or let an installed Wrapper fetch it through
*Check for updates* on the Settings tab. Accounts and settings carry over.

## 2.0.7

- *Show* on the tray menu, and a double-click on the tray icon, bring the window back on Windows 11.
  Before, the window was recreated at the off-screen spot where Windows parks minimized windows, at the
  size of a minimized window, so nothing appeared and the Wrapper seemed stuck in the tray. A window that
  lies outside every screen is now moved to the middle of the primary screen.
- Games tab: several copies can be selected at once with Shift or Ctrl and removed together, with one
  question covering every copy the scan found. Ctrl+A selects them all and the Delete key removes the
  selection.
- Changes on the Games tab take effect at once, as *Rescan* already did, instead of waiting for *Save
  Settings*. Before, *Move to* on the Activity Log, the tray menu and the routing of turns kept offering
  a copy that had just been removed until the settings were saved.
- The *Report a bug*, *Set label*, update download, error and rename windows are laid out for the
  screen's scaling and the theme's font, so on a display set to 125% or more their text is no longer
  cut off. *Report a bug* can also be made larger for a long description.

Run `AowEmailWrapper-2.0.7-setup.exe` on Windows 10 or later, or let an installed Wrapper fetch it through
*Check for updates* on the Settings tab. Accounts and settings carry over.

## 2.0.6

- Ziggurat installed by its 2026 installer is recognised: the `Ziggurat` subfolder of the game is listed as
  its own copy, labelled Ziggurat, and the game folder it sits in stays Vanilla even when it carries
  Ziggurat's text tables. The copy is found from the mod's own registry key, and *Add folder...* on the
  game folder picks up both.
- The Wrapper writes its email settings under Ziggurat's own registry name (`Age of Wonders Z`), which
  `AoWz.exe` reads; before, a Ziggurat copy never saw them and could not send turns through the Wrapper.
- The columns of the Activity Log, Accounts and Games lists can be dragged to any width. A width you set
  is kept while the Wrapper runs; the other columns keep sizing themselves.

Run `AowEmailWrapper-2.0.6-setup.exe` on Windows 10 or later, or let an installed Wrapper fetch it through
*Check for updates* on the Settings tab. Accounts and settings carry over.

## 2.0.5

- Corrected the alternate Age of Wonders 1 executable name to `AoWz.exe`. Automatic scans and
  *Add folder...* now recognize copies containing that file; the erroneous `AoWz.com` name from
  version 2.0.4 is no longer accepted. `AoW.exe` remains preferred when both executables are present.
- Corrected the manual and all folder-picker messages to show `AoWz.exe`.

Run `AowEmailWrapper-2.0.5-setup.exe` on Windows 10 or later, or let an installed Wrapper fetch it through
*Check for updates* on the Settings tab. Accounts and settings carry over.

## 2.0.4

- Game detection and *Add folder...* now accept Age of Wonders 1 copies containing `AoWz.com`.
  These copies remain available after restarting the Wrapper. When both `AoW.exe` and `AoWz.com`
  are present, `AoW.exe` remains the preferred executable.
- Updated the manual and all folder-picker messages to include `AoWz.com`.

Run `AowEmailWrapper-2.0.4-setup.exe` on Windows 10 or later, or let an installed Wrapper fetch it through
*Check for updates* on the Settings tab. Accounts and settings carry over.

## 2.0.3

- Games tab: *Remove* works on every copy. A copy the scan found is ignored from then on instead of
  coming back on the next start; *Add folder...* on that folder brings it back.
- Games tab: the Default column sits next to Mod, and the Folder column is last and wide enough for its
  longest path, so the list scrolls sideways instead of cutting paths short.

Run `AowEmailWrapper-2.0.3-setup.exe` on Windows 10 or later, or let an installed Wrapper fetch it through
*Check for updates* on the Settings tab. Accounts and settings carry over.

## 2.0.2

- Classic Windows is the default theme; the Age of Wonders theme is a choice on the Settings tab. A theme
  you already chose is kept.
- Age of Wonders theme: no flicker when hovering over tabs, pages paint in one go instead of control by
  control, and the window is composited so switching tabs shows the finished page.
- Account and activity lists no longer cut off bold rows; columns are measured with the row font.

Run `AowEmailWrapper-2.0.2-setup.exe` on Windows 10 or later, or let an installed Wrapper fetch it through
*Check for updates* on the Settings tab. Accounts and settings carry over.

## 2.0.1

### New

- **Age of Wonders theme.** The window now dresses itself in parchment and dark leather with gold trim
  and a serif for headings. The *Theme* setting on the Settings tab switches between it and *Classic
  Windows*; the change applies at once and is saved with the other preferences.
- **Who sent it.** Every received turn records its sender and every sent turn its recipients. A turn
  from an address that has never taken part in your games is marked *new sender* in the Activity Log
  and announced once in a balloon. On the first connection after upgrading, each IMAP account's inbox
  and Sent folder are read by structure only to learn your existing opponents, so nobody you already
  play with is flagged.
- **Picking up on a new PC.** On a fresh install the same scan works out which games you still owe a
  turn on and downloads just those turns.
- **Where is the turn?** Right-click a sent turn to ask every other player's Wrapper who holds the game
  now. Answers appear on the activity row and in a balloon; the queries never reach a mail client.
- **Mods are recognised.** The Games tab labels each copy from what its folder contains: Ziggurat,
  AoWx, Dark Lord, Evolved, or Vanilla 1.36 for the stock game. Turns land in the right copy. The
  label dialog offers every mod label and moves one that another copy holds. Double-click a copy to
  open its folder; the actions are on the right-click menu as well.
- **Account wizard.** Shorter, plainer text on every page ("Look up the mail provider for this
  domain" instead of "Try Mx Lookup"), and the Chief Librarian looks up your settings by communing
  with the Thunderbird.

### Security

- Attachment file names from email are reduced to a plain name and every write is checked to stay
  inside its target folder. Previously a crafted name could choose its own destination.
- Account discovery only trusts encrypted sources and encrypted mail servers: no certificate bypass,
  no plain `http://` lookups, no fallback to an unencrypted probe.
- Decoded attachments and inflated saves are capped in size, so a small crafted file can no longer
  exhaust memory.

### Fixed

- A Games-tab rescan is applied and saved immediately.
- The build pipeline publishes a pre-release for every commit on master again.
- Dead code removed throughout, including an unused WMI helper and its package.

### Installing

Run `AowEmailWrapper-2.0.1-setup.exe` on Windows 10 or later. It installs for the current user only
and downloads the .NET 8 Desktop Runtime from Microsoft if it is missing. Existing accounts and
settings carry over. A Wrapper that is already installed offers this release through *Check for
updates* on the Settings tab, or installs it by itself when *Install updates automatically* is on.

## 2.0.0

Version 2.0 is a full rebuild of the 2013 Wrapper on .NET 8 so play-by-email works again with today's
email providers.

- Works with Gmail (App Passwords) and Outlook.com, Hotmail, Live and Microsoft 365 through Sign in
  with Microsoft.
- Test connection buttons on the Incoming and Outgoing tabs report exactly why a sign-in failed.
- Turns arrive immediately on IMAP accounts (IMAP IDLE) instead of every ten minutes, and only emails
  that carry a save game are downloaded.
- Mod support: label your Vanilla, AoWx and Ziggurat copies on the Games tab and turns land in the
  right copy automatically. The label travels with each turn you send.
- The Games tab finds every copy of AoW 1, AoW 2, Shadow Magic and MP Evolution on the PC, including
  Steam and GOG installs.
- Automatic updates from GitHub releases, a per-user installer with no administrator prompt, and an
  uninstaller that cleans up after itself.
- Settings tab with a Support section: Quick start guide, Manual, Check for updates, Open log folder
  and Report a bug.
- Passwords are stored encrypted with Windows (DPAPI). Existing settings are migrated on first start.
- New Quick Start Guide and manual, installed with the program and linked from the Start Menu.
- About tab with Discord servers for the PBEM community and a dedication to the fallen.

Original concept, development and testing by Bryan S. Carter and David N.T. Honess. Version 2.0 by
Eugene Wolff.
