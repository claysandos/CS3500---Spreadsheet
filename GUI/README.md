```
Author:     Clay Sandos
Partner:    Noah Senesac
Course:     CS3500, University of Utah, School of Computing
GitHub ID:  claysandos, senesac
Repo:       https://github.com/uofu-cs3500-spring24/assignment-six-gui-functioning-spreadsheet-miracle_workers
Date:       4-March-2024 1:00 AM
Project:    GUI
Copyright:  CS3500, Clay Sandos, and Noah Senesac - This work may not be copied for use in Academic Coursework.
```

# Comments to Evaluators:

Our work stands on its own.

# Assignment Specific Topics

Represents the "view" and "controller" portions of the Spreadsheet application. Keyboard Accelerators (CTRL S/O/N) to save, open, and create new spreadsheets.

# Consulted Peers:

We haven't consulted anyone.

# References:

	1. Visual states - https://learn.microsoft.com/en-us/dotnet/maui/user-interface/visual-states?view=net-maui-8.0
	2. Display pop-ups - https://learn.microsoft.com/en-us/dotnet/maui/user-interface/pop-ups?view=net-maui-8.0
	3. Keyboard accelerators - https://learn.microsoft.com/en-us/dotnet/maui/user-interface/keyboard-accelerators?view=net-maui-8.0
	4. CancellationToken Struct - https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken?view=net-8.0

# Partnership:

All code completed via pair programming.

# Design Choices and Additional Feature

	- Additional Feature: KeyboardAccelerators - CTRL S to save Spreadsheet, CTRL N for new Spreadsheet, CTRL O to open existing Spreadsheet.
												 Keyboard Accelerators use modifiers (CTRL) and key presses (S, N, O) within MenuFlyout items, which are mapped to methods.

	- Additional Feature:		   PointerOver - Change the background color of a cell upon hovering over it. VisualStates are contained within styles created for views,
												 they constantly check this condition and update the entry properties accordingly.