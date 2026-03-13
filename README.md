# dexwpf

dexwpf is a Windows desktop application for retrieving and displaying glucose data from Dexcom in a simple WPF interface.

<img src="https://raw.githubusercontent.com/Heijdenberg/img/refs/heads/main/dexwpf.png"/>

The application connects to Dexcom, fetches the latest available data, and presents it in a lightweight desktop experience. It also warns the user when too much time has passed since new data was last received by Dexcom, making it easier to notice delayed or missing updates.

## Features

- Connects to Dexcom and retrieves glucose data
- Displays the latest available values in a desktop application
- Warns when no new data has been received for too long
- Simple Windows-based interface built with WPF

## What the application does

The main purpose of the application is to give the user a quick desktop view of Dexcom data without needing to rely only on mobile apps or browser-based tools.

It is designed to:

- fetch glucose-related data from Dexcom
- show recent information in a clear desktop UI
- alert the user if Dexcom has not received fresh data within an expected time frame

This makes the application useful both for monitoring current data and for noticing when data updates may have stopped.

## Tech Stack

- C#
- .NET
- WPF

## Getting Started

### 1. Clone the repository

```bash
git clone https://github.com/Heijdenberg/dexwpf.git
cd dexwpf
```

### 2. Open the solution

Open the project in Visual Studio.

### 3. Set the startup project

Make sure the **UI** project is set as the startup project.

### 4. Configure local secrets

The application needs Dexcom credentials to access data.

For local development, store them with **User Secrets** instead of hardcoding them.

Run these commands in the `UI` project directory:

```bash
dotnet user-secrets init
dotnet user-secrets set "Dexcom:Username" "your-username"
dotnet user-secrets set "Dexcom:Password" "your-password"
```

### 5. Run the application

Start the app from Visual Studio, or run:

```bash
dotnet run --project UI
```

## Notes

- Do not commit real usernames or passwords to the repository
- Use User Secrets for local development
- The application depends on Dexcom data being available and accessible with valid credentials
