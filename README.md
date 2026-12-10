# DrinkMenu
I am creating this project in order to learn how data is grabbed from APIs and how it is done in code. Additionally, I wanted to learn Razor Pages and their syntax. For a more interesting terminal I used [Spectre Console](https://spectreconsole.net/) to add color and tables.

*The project idea came from [The C# Academy, Drinks Info project](https://www.thecsharpacademy.com/project/15/drinks) and the data is from [TheCocktailDB API](https://www.thecocktaildb.com/api.php).*

## Built with

C# · .NET 10 · ASP.NET Core Razor Pages · Spectre.Console · HttpClient · System.Text.Json · Bootstrap

### How the project functions for now:
1. Run without debugging in Visual Studio or your IDE of your choice, or from the terminal:

   ```
   dotnet run --project Drinks
   ```

2. The user is prompted with a welcome message

   <img width="839" height="48" alt="image" src="https://github.com/user-attachments/assets/4beda330-4719-43fb-9433-5685b748d79e" />

3. The user has to choose to either search the drink by category or drink name

4. After making the choice the user will either be prompted with a category list or be asked to enter a name

   <img width="771" height="68" alt="image" src="https://github.com/user-attachments/assets/56aebd90-9a1e-42b4-85a7-007eed11ec66" />

   *After typing in 'D' for search by drink name*

   <img width="761" height="290" alt="image" src="https://github.com/user-attachments/assets/13a7ca68-e13f-4fd7-8c79-9f6795a5fb79" />

   *After typing in 'C' for category search*

5. The process can be repeated or terminated with a Y/N question:

   <img width="909" height="574" alt="image" src="https://github.com/user-attachments/assets/2f9fa320-8634-49cd-8374-83413154fd1a" />

   *After typing in 'no' for search by drink name*

   <img width="855" height="369" alt="image" src="https://github.com/user-attachments/assets/4580aefd-3c21-41dd-ae26-7461f9e13e44" />

   *After typing in 'yes' for search by drink name*

### Running Razor Pages:

1. Install the [.NET 10 SDK](https://dotnet.microsoft.com/download) and clone the repository:

   ```
   git clone https://github.com/gingyno/DrinkMenu.git
   cd DrinkMenu
   ```

2. Start the website:

   ```
   dotnet run --project DrinkWeb
   ```

3. Open the address shown in the terminal (for example `https://localhost:7123`) in your browser.
4. Use **Categories** to browse drinks by category, or **Search** to find a drink by name. Click a drink to see its recipe table.

<img width="1279" height="614" alt="image" src="https://github.com/user-attachments/assets/4c6e436c-197b-4ca1-a8bb-d78f7a683586" />

*Choice menu where you can choose to search by category or by drink name*

<img width="760" height="367" alt="image" src="https://github.com/user-attachments/assets/8d6008cb-c851-4726-9ce7-8b7c68ef6973" />

*Search by name*

<img width="760" height="469" alt="image" src="https://github.com/user-attachments/assets/a68e8dbf-a10b-40a9-8710-fde0a11da0de" />

*Search by name results*

<img width="790" height="396" alt="image" src="https://github.com/user-attachments/assets/fbe92385-8ce1-48eb-8991-8d78cf0c1e2c" />

*Search by category*

<img width="754" height="409" alt="image" src="https://github.com/user-attachments/assets/450fc838-4058-4269-b20c-d5852a3d0db3" />

*After choosing beer*

<img width="765" height="439" alt="image" src="https://github.com/user-attachments/assets/f620ea81-3dc9-4d43-8403-7102cfc68fb4" />

*After a specific name*

**Using Visual Studio instead:** open `DrinkMenu.slnx`, right-click `DrinkWeb` → **Set as Startup Project**, then press **F5**.

An internet connection is required, because the data comes from [TheCocktailDB API](https://www.thecocktaildb.com/api.php).

**This project is still being updated, so it is not fully finished! :))**

**AI was used as a learning aid for explanations, documentation and debugging.**
