# Clinic Appointment and Patient Records System (UI Only)

C# | .NET Framework 4.8 | Windows Forms | Visual Studio 2022

UI/UX prototype based on the project documentation. No database, authentication or business logic.
All data shown is fictional sample data (`SampleData/DemoData.cs`).

Open `ClinicSystem.sln` and press F5. On the Login form, type any username/password and pick a role
("Sign in as" is a demo helper only) to see that role's menus.

## Screens (from the documentation)
| Role | Menus |
|------|-------|
| Administrator | Dashboard, User Management, Providers, Reports, Settings |
| Receptionist  | Dashboard, Patients, Appointments, Today's Schedule, Billing |
| Provider      | Dashboard, My Schedule, Visit Records, My Patients |

Dialogs: Register Patient, Patient Profile, New/Reschedule Appointment, Cancel Appointment,
Provider Profile and Schedule, User Account, Receipt.

## Folders (ClinicSystem.UI)
- `Theme/`      AppTheme (colors, fonts), ThemeHelper, GridHelper, GraphicsHelper
- `Controls/`   RoundedPanel, ModernButton, SidebarButton, ModernTextBox, StatCard, AvatarControl, LogoPlaceholder, HeaderPanel
- `Forms/`      frmLogin, frmMain (shell) and the dialog forms
- `Pages/`      BasePage + one UserControl per screen (ucPatients, ucAppointments, ...)
- `SampleData/` Fictional demo rows

## Naming convention
frmXxx forms | ucXxx pages | lbl, txt, cmb, dtp, chk, btn, dgv, pnl, card controls
