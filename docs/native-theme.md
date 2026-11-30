# Native portal theme

The application uses real WinForms controls, no generated images, no web browser, and no external picture dependencies. `src/AcademicIntegrity/UI/theme.css` contains CSS custom properties; `PortalTheme.cs` loads those values from an embedded resource. Change the tokens, rebuild, and run to update the palette. This is a limited token reader, not a full CSS layout engine.

Windows 10/11 high-DPI support is enabled through App.config and an application manifest. See [Microsoft's guidance](https://learn.microsoft.com/en-us/dotnet/desktop/winforms/high-dpi-support-in-windows-forms).

Manual checks: at 100%, 125%, and 150% Windows scaling, open the login, dashboard, and each role's workspace; check for clipping, visible footer buttons, scrollable long forms, keyboard focus, and legible read-only inputs. Verify multiple records, sample role sign-in, save/release and the existing workflow tests. No data or authorization code is changed.
