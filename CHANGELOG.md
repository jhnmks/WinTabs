# WinTabs changelog

## 1.5.0

- Give slow apps more time to come to the front when you switch tabs, retrying once if needed.
- Fix the start-with-Windows setting when it is switched on and off quickly.
- Fix internal log buffer operations that could crash or were not implemented.

## 1.1.3

- Fix tabs that became active but stayed hidden behind other windows, such as mRemoteNG with an embedded TightVNC viewer.
- Make inactive tab titles easier to read and the active tab color stronger in the light theme.

## 1.1.2

- Fix tabs that sometimes needed several clicks or shortcut presses to activate, especially apps that embed other windows such as mRemoteNG with TightVNC.
- Keep dialogs with the window that owns them instead of giving them their own tab.
- Moving a tab to another group with "Move to group" or Ctrl + Shift + number keeps focus in the current group.
- Save settings safely when several changes happen at once, and keep the log across launches.
- Fix the -v and -vv command-line switches, which did not turn on detailed logging.

## 1.1.1

- Remove custom colors from outer group tabs. The active-tab color setting is unchanged.
- Remove the unused non-tabbed layout mode and leftover drag, overlay, and window-icon code.

## 1.1.0

- Add Ctrl + Win + G to create a group from the focused window and Ctrl + Win + U to unpack all groups on the current desktop.
- Allow Ungrouped to move in the outer tab row. Use odd group numbers on the primary display and even numbers on secondary displays.
- Improve the in-app user guide, including a drop table and an example of swapping tiles.

## 1.0.0

- Add named tab groups, group shortcuts, and numbered drag badges.
- Support dragging tabs and tiles across displays, including merging and swapping tiles.
- Add the offline User guide to Settings.

## 0.1.0

- Ship a per-user Windows installer.
- Group windows into tabs, with floating rules for apps and window classes.
