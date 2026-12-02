---
applyTo: "**/*Form*.cs"
---

# Windows Forms guidance

## General rules

- Keep designer-generated layout code in `*.Designer.cs`; make UI and behavior changes in the corresponding form code file where practical.
- Keep event handlers responsive. Use asynchronous APIs for operations that may take significant time, and avoid blocking the UI thread.
- Follow the repository’s existing project boundaries for shared logic. Keep logic independent of Windows Forms outside the presentation layer where the current architecture allows; don’t introduce new layers or abstractions solely for hypothetical future needs.
- Apply the repository’s general coding guidelines.

## Exception handling

- ALWAYS embed all GUI event handler code in try block.
- Per default, catch `Exception` and log it using ScheduleSync.Presentation.WinForms.Misc.AppHelper.HandleException.
	- This can be overridden after confirming with the developer, when specific exception handling would be beneficial (e.g. when exceptions could be logged to memo output).