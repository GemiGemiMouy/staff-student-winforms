# ⚡ Staff & Student Management Hub

![Application Screenshot](app_ui_screenshot.png)

A premium, modern desktop directory application built using C# and Windows Forms on .NET 9.0. This application demonstrates clean MVC-like separation, responsive UI design layouts, and local JSON persistence.

---

## ✨ Features

- **Dashboard Statistics**: Instant calculations on startup and updates:
  - Total directory records.
  - Total students.
  - Total staff members.
  - Live average age calculation.
- **Premium Flat UI Theme**: Fully custom dark theme with deep slate colors, modern typography (Segoe UI), borderless grid styling, and custom padding to eliminate the dated default WinForms look.
- **Interactive Button States**: Hover-triggered micro-interactions that change background color tones on interaction.
- **Full CRUD Support**:
  - **Create**: Add a record with field validation (empty check, minimum character length check).
  - **Read**: Display all data dynamically in a customized `DataGridView`.
  - **Update**: Select a row and click *Edit Selected* to populate the form and switch to Edit Mode (updates in-place).
  - **Delete**: Select a row, click *Delete Selected*, and confirm deletion via a warning dialogue box.
- **Dynamic Search**: Live-filters the grid by Name or Role instantly as the user types.
- **Data Persistence**: Saves and loads directory records automatically from a local `records.json` file. Seeds sample data on first launch.

---

## 🎨 Visual Design Palette

The visual elements of the application have been engineered from code to follow modern web design principles:

| Visual Element | Target Style | Hex Code |
| :--- | :--- | :--- |
| **Window Background** | Dark Blue-Slate | `#0f172a` (Slate 900) |
| **Card & Form Panels** | Slate Gray | `#1e293b` (Slate 800) |
| **Inputs & Header Cells** | Charcoal | `#334155` (Slate 700) |
| **Primary Accent / Save** | Emerald Green | `#10b981` (Emerald 500) |
| **Edit Mode Accent** | Indigo | `#6366f1` (Indigo 500) |
| **Delete Accent** | Coral Red | `#ef4444` (Red 500) |
| **Dashboard Highlights** | Amber & Blue | `#f59e0b` & `#3b82f6` |
| **Default Typography** | Segoe UI | Regular (10.5pt), Bold (13pt/16pt) |

---

## 🛠️ Project Structure

```text
d:\staffmanagement\
│
├── StaffManagement.sln        # Visual Studio Solution File
├── staffmanagement.csproj    # Project File targeting .NET 9.0-windows
│
├── Models/
│   └── Record.cs              # Directory Record (Id, Name, Age, Role, CreatedAt)
│
├── Services/
│   └── StorageService.cs      # JSON Read/Write Storage Handler
│
├── MainForm.cs                # Form Controller / CRUD Logic
├── MainForm.Designer.cs       # Form Layout, Styles, Custom Component properties
└── Program.cs                 # App entry point (High-DPI initialization)
```

---

## 🚀 How to Run

### From Command Line / Terminal
Ensure you have the .NET 9 SDK installed. Open your terminal at the project root and run:
```powershell
dotnet run
```

### From Visual Studio
1. Double-click the **`StaffManagement.sln`** file in the root folder.
2. Press **`F5`** or click the green **Play (Start)** button in the upper toolbar to build and run the application.

---

## 💾 Local Persistence
The application stores records in a file called `records.json` inside the executable's output directory:
`bin/Debug/net9.0-windows/records.json`

On first launch, if no file is found, it automatically seeds 5 demo records (Sophia Martinez, Ethan Gallagher, Olivia Chen, Marcus Vance, Amara Okoye) to display the layout's full styling.
