# 🎮 Math Game Console App

A simple C# console-based math game
---

## 📌 Features

- ✅ Play math challenges with the **4 basic operations**:
  - Addition ➕  
  - Subtraction ➖  
  - Multiplication ✖️  
  - Division ➗ (integer-only results)

- ✅ Division problems always result in **integers only** (no decimal answers).  
  Example: The game will **not** ask `7 ÷ 2`, but it may ask `8 ÷ 2`.

- ✅ A **menu system** that allows players to:
  - Choose the operation type
  - View game history
  - Exit the game

- ✅ **Game history** stored in memory during runtime.  
  - Each round is recorded (operation, question, result, correct/incorrect).  
  - History is viewable from the menu.  
  - History is cleared when the program closes (no database storage).

---

## 🚀 Getting Started

### Prerequisites
- [.NET 9 SDK](https://dotnet.microsoft.com/) (or latest version)
- A terminal or IDE (e.g., Visual Studio / VS Code)

### Run the Project
```bash
dotnet run
