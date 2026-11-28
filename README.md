# Profile Desk

English · [Русский](README.ru.md)

Profile Desk is a .NET 10 desktop app built with Avalonia. It demonstrates REST sign-in, registration, and session management in an MVVM UI. English and Russian are available in both light and dark themes.

## Run

Install the .NET 10 SDK, then run these commands from the repository root:

```sh
dotnet run --project src/ProfileDesk
dotnet test ProfileDesk.slnx
```

The desktop UI was verified on Windows. The project targets `net10.0` and uses Avalonia's cross-platform desktop entry point.

## Screenshots

| Light · English | Dark · Russian |
| --- | --- |
| ![English sign-in screen in the light theme](docs/screenshots/profile-light-en.jpg) | ![Russian sign-in screen in the dark theme](docs/screenshots/profile-dark-ru.jpg) |

![Registration dialog in the dark theme](docs/screenshots/registration-dark-ru.jpg)

## Architecture

- **Views** are XAML windows and data templates with compiled bindings. Section navigation uses the view model's selected item. The registration dialog service owns window creation and modality.
- **ViewModels** expose CommunityToolkit properties and asynchronous commands. They validate forms, expose progress and localized errors, and use the shared session to update the sign-in panel and profile page.
- **Authentication** separates the typed HTTP client from the sign-in and sign-out workflow. Sign-in loads `/me` before publishing the session. Registration invokes the same sign-in flow, and a retry after a sign-in failure skips the completed registration. Local sign-out clears the in-memory state immediately and reports a remote revocation failure separately.
- **App.cs** is the composition root. It wires dependencies once and disposes them when the desktop app exits. No view has a code-behind file.

## Mock API behavior

The app uses [Fake API for Devs](https://fakeapifordevs.vercel.app/docs/auth). When using the public API, registration can return a new record while sign-in and `/me` still resolve to a shared demo profile. Profile Desk labels that profile and shows the data returned by `/me`. Use invented credentials when reviewing the app.

If you have a valid sandbox key, you can pass it through `PROFILE_DESK_DEMO_KEY`. The app sends it only to the auth API. Tokens and credentials are never persisted by Profile Desk.

## NuGet packages

| Dependency | Purpose |
| --- | --- |
| Avalonia.Desktop | Cross-platform desktop host and XAML controls |
| Avalonia.Themes.Fluent | Fluent control styles, light and dark palettes |
| CommunityToolkit.Mvvm | Observable properties and relay commands |
| Microsoft.Extensions.DependencyInjection | Constructor injection and lifetime management |
| Microsoft.NET.Test.Sdk, xunit, xunit.runner.visualstudio | Test discovery, assertions, and execution via `dotnet test` |
| Avalonia.Headless.XUnit | Runs the compiled views and simulates user input without a desktop session |

The tests cover navigation and translation, HTTP request shapes and error handling, session transitions, and the registration retry. The suite uses a stub HTTP transport and does not require a sandbox key or network service.

A headless UI test clicks through registration, checks the profile after automatic sign-in, and signs out to the guest screen.
