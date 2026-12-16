# Hunmorse

**A small Windows app for practising Morse code with Hungarian words, accented letters included.**

Hunmorse puts a row of letters from random Hungarian words on screen. Type the Morse code for the **first** letter and press **Enter**. If it's right, the row moves on by one letter. Keep going for as long as you like.

> 🇭🇺 *Morze-gyakorló program magyar szavakkal. A képernyőn megjelenő első betű morzekódját kell beírni (`.` és `-`), majd Entert nyomni. Helyes válasz esetén a sor egy betűvel továbblép.*

---

## Download

Get **`Hunmorse.exe`** from the [**Releases**](https://github.com/madarlevi/hunmorse/releases/latest) page and run it.

- Nothing to install, and you don't need .NET: the runtime is built into the exe.
- Windows 10/11, 64-bit.
- Windows SmartScreen may warn you the first time because the exe is not signed. Click **More info → Run anyway**.

## How to play

1. Start `Hunmorse.exe`.
2. Look at the **leftmost** of the 8 large letters. That's the one to answer.
3. Click the input box at the bottom and type its Morse code using only `.` (dot) and `-` (dash).
4. Press **Enter**.
   - **Correct:** the letters shift left and the next one comes up.
   - **Wrong:** the input clears and you try the same letter again.
   - **Any other character** (letters, spaces and so on): a warning appears and the input clears.

### Modes

| Option | Word list |
|---|---|
| *(default)* | Hungarian food words **with accents**: `körte`, `szőlő`, `gránátalma`… |
| ☑ **Csak angol betük** ("English letters only") | Hungarian everyday words **without accents**: `alma`, `haz`, `iskola`… Good for learning the basic 26 letters first. |

Changing the checkbox loads a new set of words straight away.

## Morse code reference

| Letter | Code | Letter | Code | Letter | Code |
|:-:|:-:|:-:|:-:|:-:|:-:|
| A | `.-` | J | `.---` | S | `...` |
| Á | `.--.-` | K | `-.-` | T | `-` |
| B | `-...` | L | `.-..` | U | `..-` |
| C | `-.-.` | M | `--` | Ú Ü Ű | `..--` |
| D | `-..` | N | `-.` | V | `...-` |
| E | `.` | O | `---` | W | `.--` |
| É | `..-..` | Ó Ö Ő | `---.` | X | `-..-` |
| F | `..-.` | P | `.--.` | Y | `-.--` |
| G | `--.` | Q | `--.-` | Z | `--..` |
| H | `....` | R | `.-.` | | |
| I | `..` | | | | |

## Building from source

Requirements: Windows and the [.NET 8 SDK](https://dotnet.microsoft.com/download) or newer.

```powershell
git clone https://github.com/madarlevi/hunmorse.git
cd hunmorse

# Run it
dotnet run --project Hunmorse

# Build a standalone single-file exe (like the release)
dotnet publish Hunmorse -c Release -r win-x64 --self-contained true `
  -p:PublishSingleFile=true -p:IncludeNativeLibrariesForSelfExtract=true `
  -p:EnableCompressionInSingleFile=true -p:DebugType=none -o publish
```

The exe is written to `publish/Hunmorse.exe`. You can also open `Hunmorse.sln` in Visual Studio 2022 or later.

## Project structure

```
Hunmorse.sln
Hunmorse/
├── Hunmorse.csproj       # .NET 8 WPF project
├── App.xaml(.cs)         # Application entry point
├── MainWindow.xaml       # UI: 8 letter tiles, input box, mode checkbox
└── MainWindow.xaml.cs    # Word lists, Morse table, game logic
```

Built with C# and WPF on .NET 8.

## Older versions

`hmorse.zip` (v1.0) and `hmorse2.0.zip` (v2.0) contain the earlier framework-dependent builds. They need the [.NET 8 Desktop Runtime](https://dotnet.microsoft.com/download/dotnet/8.0) installed.
