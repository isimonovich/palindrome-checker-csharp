# Palindrome Checker (C# / .NET Framework)

Console app that checks whether a user-provided string is a palindrome (reads the same forward and backward),
ignoring case.

## Features
- Prompts for user input
- Builds forward and reversed strings and compares them (case-insensitive)
- Simple, beginner-friendly console UX

## Tech Stack
- C#
- .NET Framework 4.7.2
- Visual Studio solution (`.sln`)

## Run
### Visual Studio (Windows)
1. Open the `.sln`
2. Build + run (Ctrl+F5)

### Command line (Windows)
If you have MSBuild installed:

```bat
msbuild isimonovich_mod6Lab_081225.sln /p:Configuration=Debug
```

## Notes
Easy upgrades if you want to level it up:
- Ignore spaces/punctuation
- Add unit tests (xUnit/NUnit)
- Add a CI build workflow

## License
MIT
