
<div align="center">
 <h1 align="center">  Persian Fact 💡</h1>
</div>

A lightweight, offline, and cross-platform package for displaying random Persian fun facts across **Web**, **Android**, and **Windows** applications.

This project is designed to provide engaging content for loading screens, daily notifications, or widgets without requiring any server connection or internet access.

---

## ✨ Features

- **100% Offline:** No API or backend server required; all data is read directly from a local file.
- **Cross-Platform:** Includes ready-to-use modules and classes for JavaScript, Kotlin, and C#.
- **Lightweight & Fast:** Optimized for low-end devices and mobile platforms with minimal memory footprint.
- **Standardized Database:** Stores all facts in a simple, extensible `JSON` format.

---

## 📂 Project Structure

```text
Persian-Fact/
├── data/
│   └── facts.json          # Main database of Persian facts
├── web/
│   └── persianFact.js      # JavaScript module for Web
├── android/
│   └── PersianFact.kt      # Kotlin class for Android
└── windows/
    └── PersianFact.cs      # C# class for Windows
```

<div align="center">
  <img src="https://github.com/White-Wolf-dv/White-Wolf-dv/blob/main/Gif/63.gif" width="500" />
</div>


## 🚀 Usage

### 1. Database (`facts.json`)
The database file contains an array of fact objects structured as follows:

```json
[
  {
    "id": 1,
    "category": "علمی",
    "fact": "مغز انسان روزانه حدود ۷۰ هزار فکر مختلف را پردازش می‌کند."
  },
  {
    "id": 2,
    "category": "طبیعت",
    "fact": "اختاپوس‌ها دارای سه قلب، نه مغز و خون آبی‌رنگ هستند."
  }
]
```

### 2. Web (JavaScript)
Include `facts.json` and the script in your project:

```javascript
import { getRandomFact } from './web/persianFact.js';

// Fetch a random fact
const fact = await getRandomFact('./data/facts.json');
console.log(fact.fact);
```

### 3. Android (Kotlin)
Place `facts.json` inside your project's `assets` folder and use the `PersianFact` class:

```kotlin
val factManager = PersianFact(context)
val randomFact = factManager.getRandomFact()

// Display in a TextView or notification
textView.text = randomFact.fact
```

### 4. Windows (C#)
Copy `facts.json` to your application's output directory and call the provider:

```csharp
var factProvider = new PersianFact("data/facts.json");
var randomFact = factProvider.GetRandomFact();

Console.WriteLine(randomFact.Fact);
```

---

<div align="center">
  <img src="https://github.com/White-Wolf-dv/White-Wolf-dv/blob/main/Gif/130.gif" width="500" />
</div>

## 🤝 Contributing

Contributions are welcome! If you have interesting and verified Persian facts, feel free to submit a Pull Request or open an Issue to add them to `facts.json`. Please ensure that new entries are not duplicates before submitting.

---

## 📄 License

This project is licensed under the **PolyForm Noncommercial License 1.0.0**, with additional attribution requirements.

- Free for personal and non-commercial use.
- Modification and redistribution are permitted for non-commercial purposes.
- Commercial use, sale, or monetization is prohibited without prior written permission from the original author.
- Proper credit to the original author must be preserved in any project using this software or any part of it.

**Original Author:** White-Wolf-dv

**Original Repository:** https://github.com/White-Wolf-dv/Persian-Fact

See the [LICENSE](./LICENSE) file for the complete license terms and additional attribution requirements.

© 2026 White-Wolf-dv. All rights reserved.
