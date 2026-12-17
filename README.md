# VMIXAPP

A Windows desktop application that provides a basic vMix-style video production interface built with WPF. It includes preview and program video surfaces powered by LibVLCSharp.

> This project is currently a functional UI prototype. Most production controls are visual mockups and are not yet connected to video-switching behavior.

## Features

- WPF-based dark production-console interface
- Preview and program video views
- Local video file playback through LibVLC
- Add Input dialog with:
  - File browser
  - Recent-file list
  - Video path entry
  - Input number selection
- Support for common video formats: MP4, AVI, MKV, MOV, and WMV
- Bundled Windows LibVLC runtime

## Requirements

- Windows 10 or later
- [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0)
- Visual Studio 2022 or a newer WPF-compatible IDE

## Getting Started

### Run from Visual Studio

1. Open `VMIXAPP.slnx`.
2. Restore the NuGet packages if prompted.
3. Select `VMIXAPP` as the startup project.
4. Start the application with `F5` or **Start Debugging**.

### Build from the Command Line

```powershell
dotnet restore src/VMIXAPP.csproj
dotnet build src/VMIXAPP.csproj
dotnet run --project src/VMIXAPP.csproj
```

To build a Release package:

```powershell
dotnet build src/VMIXAPP.csproj -c Release
```

## Using the Application

### Open a Preview Video

1. Select **Open Video** in the preview section.
2. Choose a supported local video file.
3. The selected file is loaded and starts in the preview player.

### Add an Input

1. Select **Add Input** in the bottom toolbar.
2. Choose **Browse** to open a file dialog, or enter a file path manually.
3. Select the file from the recent-files list if it appears.
4. Select an input number if needed.
5. Select **OK** to accept a valid video path.

The Add Input dialog validates that the selected path exists before closing successfully.

## Technology

- C# and XAML
- WPF on .NET 10
- [LibVLCSharp.WPF](https://github.com/videolan/libvlcsharp) 3.10.2
- [VideoLAN.LibVLC.Windows](https://www.nuget.org/packages/VideoLAN.LibVLC.Windows) 3.0.24

## Project Structure

```text
VMIXAPP/
|-- assets/
|   `-- Image1.png
|-- src/
|   |-- App.xaml
|   |-- App.xaml.cs
|   |-- AssemblyInfo.cs
|   |-- VMIXAPP.csproj
|   `-- Views/
|       |-- MainWindow.xaml
|       |-- MainWindow.xaml.cs
|       |-- Windowaddinput.xaml
|       `-- Windowaddinput.xaml.cs
|-- VMIXAPP.slnx
`-- README.md
```

## Current Limitations

- Add Input only validates and records a selected file path; it does not yet add it to the main input list.
- Preview and program players are separate and are not yet controlled by a Cut or Fade operation.
- Recording, streaming, audio mixing, overlays, playlists, multiview, and other toolbar controls are not yet implemented.
- The application is a design prototype rather than a complete vMix replacement.

## License

No license has been specified for this project. All rights remain with the project owner unless a license is added.

