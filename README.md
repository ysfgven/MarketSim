# MarketSim

**MarketSim** is a console-based market simulation application written in **C#**, demonstrating object-oriented programming (OOP) concepts, inheritance, and basic simulation techniques.  
This project is designed to showcase programming skills, code organization, and simulation logic. 

---

## Features

- **Product Management**  
  - Add and remove products manually  
  - Supports `Food` and `Electronics` product types  
  - Stock management  

- **Automatic Market Simulation**  
  - 30-day simulation period  
  - Daily sales with random quantities (0–20 per product)  
  - Daily stock replenishment  
  - Tracks total sales and profit for food and electronics separately  
  - Simulation runs independently of manual product management  

- **OOP and C# Concepts Demonstrated**  
  - Classes and inheritance (`Product`, `Food`, `Electronics`)  
  - Encapsulation (private fields, public getters/setters)  
  - Services and Controllers (`MarketService`, `MarketController`)  
  - Input handling and validation (`InputHandler`)  
  - Simulation logic and random events
 
---

## Installation

1. Clone the repository:

```bash
git clone https://github.com/ysfgven/MarketSim.git
```
2. Open the solution file **MarketSim.sln** in **Visual Studio** or **Rider**.  

3. Build the project to restore dependencies.  

4. Run the application — the main entry point is in the `Program.cs` file, which starts the `MarketController`.  

5. Use the console menu to add products, manage inventory, or start the 30-day market simulation.

---

## How to Run

1. Run the program via the `MarketController.Start()` method.  
2. Use the console menu to:
   - Add **Food** or **Electronics** products  
   - Remove products  
   - List all products  
   - Search for a product by **ID**  
   - Start the **30-day automatic market simulation**  

3. During the simulation, the program will show:
   - Daily sales per product  
   - Remaining stock  
   - Total profit  

4. At the end of the simulation, a **monthly report** is displayed:
   - Total **food products** sold  
   - Total **electronics products** sold  
   - Total **profit**

---
## 📁 Project Structure  

- `MarketSim/`  
  - `Models/` → Contains product-related classes (`Product`, `Food`, `Electronics`)  
  - `Services/` → Contains core business logic and simulation services (`MarketService`, `MarketSimulation`)  
  - `Controller/` → Handles the main application flow (`MarketController`)  
  - `View/` → Responsible for displaying output to the user (`Display`)  
  - `Input/` → Manages user input handling (`InputHandler`)  
  - `Program.cs` → Entry point of the application (`Main` method)  
  - `.gitignore` → Specifies files ignored by Git  
  - `MarketSim.sln` → Visual Studio solution file  
  - `MarketSim.csproj` → Project configuration file

  
---

## Notes

- This project uses **pure C# console application** techniques — no external libraries are required.  
- All simulation calculations are **independent of manual product input**.  
- Designed to demonstrate **clean code**, **object-oriented programming (OOP)** principles, and **basic simulation logic** for technical evaluations.

