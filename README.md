# Profile Desk

English · [Русский](README.ru.md)

Profile Desk is a .NET 10 desktop app built with Avalonia. It demonstrates REST sign-in, registration, and session management in an MVVM UI. English and Russian are available in both light and dark themes.

## Run

Install the .NET 10 SDK, then run these commands from the repository root:

```sh
dotnet run --project ProfileDesk
dotnet test ProfileDesk.slnx
```

The desktop UI was verified on Windows. The project targets `net10.0` and uses Avalonia's cross-platform desktop entry point.

### Self-contained build for Windows x64

Run this command from the repository root on a computer with the .NET 10 SDK.

```powershell
dotnet publish .\ProfileDesk\ProfileDesk.csproj -c Release -r win-x64 --self-contained true
```

Copy the entire `ProfileDesk/bin/Release/net10.0/win-x64/publish` folder to the target computer and launch `ProfileDesk.exe`. The build includes the .NET runtime.

## Screenshots

| Guest view · Light | Signed-in demo profile · Dark |
| --- | --- |
| ![Guest screen with the sign-in form in the light theme](docs/screenshots/profile-light-en.jpg) | ![Signed-in screen with a sample demo profile in the dark theme](docs/screenshots/profile-dark-ru.jpg) |

![Registration dialog in the dark theme](docs/screenshots/registration-dark-en.jpg)

## Architecture

- **Views** are XAML windows and data templates with compiled bindings. Section navigation uses the view model's selected item. The registration dialog service owns window creation and modality.
- **ViewModels** expose CommunityToolkit properties and asynchronous commands. They validate forms, expose progress and localized errors, and use the shared session to update the sign-in panel and profile page.
- **Models** contains the user profile and session token types shared by the authentication code.
- **Contracts** contains the interfaces for the main window, navigation sections, authentication API, and registration dialog.
- **Authentication** separates the typed HTTP client from the sign-in and sign-out workflow. Sign-in loads `/me` before publishing the session. Registration invokes the same sign-in flow, and a retry after a sign-in failure skips the completed registration. Local sign-out clears the in-memory state immediately and reports a remote revocation failure separately.
- **Localization** stores English and Russian strings in separate `.resx` files. `UiText` exposes them to the bindings for the selected language.
- **Themes** uses separate resource dictionaries for the light and dark palettes. **Styles** contains rules shared by the views.
- **Modules.cs** registers application dependencies and builds the service provider.
- **App.cs** creates the main window, assigns its view model and disposes the service provider on exit. No view has a code-behind file.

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

## Tests

The suite covers navigation, localization, HTTP requests and errors, and session transitions. Tests use a stub HTTP transport and run without a sandbox key or a live API.

Two headless UI scenarios exercise the compiled Avalonia views.

- Register, sign in automatically, verify the profile, and sign out to the guest screen.
- Recover from a failed automatic sign-in after registration. Verify the error and retry action in the dialog, then sign in successfully without submitting registration again.
