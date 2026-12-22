# Specyfikacja Techniczna – Aplikacja obsługi listy kontaktów (.NET 9)

## 1. Architektura rozwiązania i bezpieczeństwo

Aplikacja została zrealizowana w języku **C# (.NET 9.0)** z podziałem na dwie niezależne warstwy komunikujące się za pomocą protokołu HTTP/HTTPS oraz formatu JSON:

* **Backend (`Contacts`)** – aplikacja serwerowa w architekturze **REST API** (`ASP.NET Core Web API`) komunikująca się z relacyjną bazą danych **Microsoft SQL Server** za pośrednictwem **Entity Framework Core** (*Code First*).
* **Frontend (`Contacts.Web`)** – aplikacja kliencka w architekturze **Single Page Application (SPA)** oparta na **Blazor WebAssembly Standalone**, działająca bezpośrednio w przeglądarce bez przeładowywania strony.

### Zastosowane mechanizmy bezpieczeństwa:
* **Hashowanie haseł:** hasła użytkowników nigdy nie są zapisywane ani przesyłane z bazy w postaci jawnej – przed zapisem są hashowane kryptograficznie za pomocą klasy `PasswordHasher<Contact>` (PBKDF2 z losową solą).
* **Uwierzytelnianie i autoryzacja JWT:** dostęp do operacji modyfikujących dane (`POST`, `PUT`, `DELETE`) jest chroniony na poziomie API atrybutem `[Authorize]` oraz podpisem cyfrowym tokenów **JWT (`HMAC-SHA512`)**. Endpointy odczytu listy i szczegółów (`GET`) pozostają dostępne dla niezalogowanych użytkowników zgodnie z wymaganiami.
* **Ochrona przed wyciekiem wrażliwych pól:** komunikacja API opiera się na dedykowanych klasach **DTO**, dzięki czemu pole `PasswordHashed` nigdy nie opuszcza warstwy serwerowej.
* **Walidacja danych:** sprawdzana jest poprawność formatu adresu e-mail, unikalność adresu e-mail (oraz numeru telefonu) na poziomie API i indeksów `UNIQUE` w bazie danych, złożoność hasła (min. 8 znaków, mała i wielka litera, cyfra) oraz spójność wyboru kategorii i podkategorii.

---

## 2. Opis poszczególnych klas i metod

### 2.1. Projekt Backendowy – `Contacts` (ASP.NET Core Web API)

#### Modele bazodanowe (`Contacts.Models`)
* **`Category`** – encja słownikowa przechowująca kategorie kontaktów w bazie danych (`Id`, `Name`: *Sluzbowy*, *Inny*, *Prywatny*).
* **`Subcategory`** – encja słownikowa przechowująca predefiniowane podkategorie dla kontaktów służbowych (`Id`, `Name`: *Szef*, *Klient*, *Wspolpracownik*).
* **`Contact`** – główna encja reprezentująca kontakt (`Id`, `FirstName`, `LastName`, `Email`, `BirthDate`, `Phone`, `PasswordHashed`, klucz obcy `CategoryId`, opcjonalny klucz obcy `SubcategoryId` dla kontaktów służbowych oraz opcjonalne pole `CustomSubcategory` dla kategorii *Inny*).

#### Warstwa dostępu do danych (`Contacts.Data`)
* **`AppDbContext` (dziedziczy po `DbContext`)** – kontekst bazy danych EF Core udostępniający zbiory `Contacts`, `Categories` oraz `Subcategories`.
  * `OnModelCreating(ModelBuilder modelBuilder)` – konfiguruje unikalne indeksy bazodanowe na kolumnach `Email` i `Phone` oraz zasiewa początkowe wartości tabel słownikowych (`HasData`).

#### Obiekty transferu danych (`Contacts.Dtos`)
* **`ContactDTO`** – podstawowe dane kontaktu zwracane na publicznej liście kontaktów (`Id`, `FirstName`, `LastName`, `Email`, `CategoryName`).
* **`ContactFullDTO`** – pełne dane szczegółowe wybranego kontaktu (z wyłączeniem hasha hasła).
* **`SaveContactDTO`** – obiekt wejściowy do tworzenia i edycji kontaktu wraz z atrybutami walidacji (`[Required]`, `[EmailAddress]`, `[RegularExpression]` weryfikujący złożoność hasła).
* **`LoginDTO`** – dane logowania przesyłane przez użytkownika (`Email`, `Password`).
* **`LoginResponseDTO`** – odpowiedź po udanym uwierzytelnieniu zawierająca adres `Email` oraz podpisany `Token` JWT.

#### Kontrolery REST API (`Contacts.Controllers`)
* **`ContactsController` (`api/contacts`)** – obsługa operacji CRUD na kontaktach:
  * `GetContacts()` (`[HttpGet]`) – zwraca listę wszystkich kontaktów w formie podstawowej (`List<ContactDTO>`). Dostępna bez logowania.
  * `GetContactId(int Id)` (`[HttpGet("{Id}")]`) – zwraca pełne szczegóły wybranego kontaktu (`ContactFullDTO`) lub kod `404 NotFound`. Dostępna bez logowania.
  * `SaveContact(SaveContactDTO dto)` (`[Authorize]`, `[HttpPost]`) – waliduje unikalność danych, egzekwuje reguły kategorii/podkategorii, hashuje hasło i zapisuje nowy kontakt w bazie.
  * `EditContact(int Id, SaveContactDTO dto)` (`[Authorize]`, `[HttpPut("{Id}")]`) – aktualizuje istniejący kontakt (z wykluczeniem edytowanego rekordu przy sprawdzaniu unikalności; hash hasła jest aktualizowany tylko wtedy, gdy podano nowe hasło).
  * `DeleteContact(int Id)` (`[Authorize]`, `[HttpDelete("{Id}")]`) – usuwa wskazany kontakt z bazy danych.
* **`DictionariesController` (`api/dictionaries`)** – udostępnianie danych słownikowych z bazy:
  * `GetCategories()` (`[HttpGet("categories")]`) – pobiera listę kategorii z tabeli `Categories`.
  * `GetSubcategories()` (`[HttpGet("subcategories")]`) – pobiera listę podkategorii z tabeli `Subcategories`.
* **`AuthController` (`api/auth`)** – obsługa logowania:
  * `LoginIn(LoginDTO dto)` (`[HttpPost("login")]`) – wyszukuje użytkownika po adresie e-mail, weryfikuje hasło metodą `VerifyHashedPassword` i generuje podpisany token JWT ważny przez 2 dni.

#### Punkt startowy (`Program.cs`)
* Rejestruje kontrolery, `AppDbContext`, uwierzytelnianie JWT Bearer, politykę CORS (`AllowFrontend`) oraz dokumentację OpenAPI/Scalar, a przy starcie aplikacji zapewnia istnienie domyślnego konta administracyjnego w bazie danych.

---

### 2.2. Projekt Frontendowy – `Contacts.Web` (Blazor WebAssembly SPA)

* **Klasy DTO (`Contacts.Web.Dtos`)** – klienckie odpowiedniki kontraktów danych API (`ContactDTO`, `ContactFullDTO`, `SaveContactDTO`, `CategoryDTO`, `SubcategoryDTO`, `LoginDTO`, `LoginResponseDTO`).
* **`MainLayout.razor`** – główny szablon układu strony SPA.
* **`Home.razor` (`@page "/"`)** – główny komponent Single Page Application łączący widoki logowania, listy, szczegółów i formularza edycji bez przeładowywania przeglądarki:
  * `OnInitializedAsync()` – pobiera przy starcie strony listę kontaktów oraz słowniki kategorii i podkategorii z REST API.
  * `LoadContactsAsync()` – odświeża tabelę kontaktów (`GET api/contacts`).
  * `LoadDetailsAsync(int id)` / `CloseDetails()` – pobiera i wyświetla (lub zamyka) kartę pełnych szczegółów wybranego kontaktu (`GET api/contacts/{id}`).
  * `LoginAsync()` / `Logout()` – uwierzytelnia użytkownika (`POST api/auth/login`), zapisuje token JWT w pamięci aplikacji i wpina (lub usuwa) nagłówek `Authorization: Bearer <token>` w `HttpClient`.
  * `StartCreate()` / `StartEditAsync(int id)` / `CancelForm()` – inicjalizuje formularz w trybie dodawania nowego kontaktu lub wczytuje dane istniejącego kontaktu do edycji. Właściwość `SelectedCategoryName` dynamicznie przełącza pole podkategorii (słownik dla *Sluzbowy*, pole tekstowe dla *Inny*, brak pola dla *Prywatny*).
  * `SaveContactAsync()` – wysyła dane formularza metodą `POST` lub `PUT` do API i odświeża stan widoku.
  * `DeleteContactAsync(int id)` – usuwa kontakt (`DELETE api/contacts/{id}`), zamyka jego kartę szczegółów i automatycznie wylogowuje użytkownika w przypadku usunięcia aktualnie zalogowanego konta.

---

## 3. Wykorzystane darmowe biblioteki

Wszystkie wykorzystane pakiety są darmowe (licencje Open Source – MIT / Apache 2.0):

* **`Microsoft.EntityFrameworkCore` / `Microsoft.EntityFrameworkCore.SqlServer` / `Microsoft.EntityFrameworkCore.Tools` (9.0.23)** – mapowanie obiektowo-relacyjne (ORM), komunikacja z MS SQL Server oraz obsługa migracji *Code First*.
* **`Microsoft.AspNetCore.Authentication.JwtBearer` (9.0.23)** – weryfikacja tokenów JWT Bearer w potoku ASP.NET Core.
* **`Microsoft.AspNetCore.Identity` (wbudowane w ASP.NET Core)** – bezpieczne hashowanie i weryfikacja haseł (`PasswordHasher<T>`).
* **`Microsoft.AspNetCore.OpenApi` (9.0.7) + `Scalar.AspNetCore` (2.21.0)** – generowanie specyfikacji OpenAPI oraz interaktywny interfejs do testowania endpointów REST API (`/scalar/v1`).
* **`Microsoft.AspNetCore.Components.WebAssembly` (9.0.x) + Bootstrap 5** – framework SPA działający po stronie przeglądarki w WebAssembly oraz podstawowe style CSS.

---

## 4. Sposób kompilacji i uruchomienia aplikacji

### Wymagania wstępne
* Zainstalowany pakiet **.NET 9.0 SDK** (oraz opcjonalnie **Visual Studio 2022** z obciążeniem *ASP.NET and web development*).
* Uruchomiona instancja **Microsoft SQL Server** (np. SQL Server Express / LocalDB).

### Krok 1: Konfiguracja połączenia z bazą danych
1. W pliku `ContactsApp/Contacts/appsettings.json` w sekcji `ConnectionStrings:DefaultConnection` należy dostosować parametr `Server=...` do lokalnej instancji SQL Server (np. `Server=localhost\\SQLEXPRESS;...`).
2. Utworzenie bazy danych `ContactsDb` wraz ze słownikami (migracja EF Core):
   * w **Visual Studio** (*Package Manager Console*, projekt domyślny `Contacts`):
     ```powershell
     Update-Database
     ```
   * lub z poziomu terminala CLI (w katalogu `ContactsApp/Contacts`) / poprzez odtworzenie załączonego skryptu zrzutu SQL w SSMS.

### Krok 2: Kompilacja i uruchomienie
* **W Visual Studio 2022:**
  1. Otworzyć plik rozwiązania `ContactsApp/ContactsApp.sln`.
  2. Kliknąć prawym przyciskiem na rozwiązanie `ContactsApp` → *Configure Startup Projects...* → wybrać **Multiple startup projects** i ustawić akcję **Start** dla obu projektów: `Contacts` (profil `https`) oraz `Contacts.Web`.
  3. Uruchomić aplikację klawiszem **F5** (lub `dotnet build ContactsApp.sln` w celu samej kompilacji).
* **Z wiersza poleceń (.NET CLI):**
  1. W pierwszym oknie terminala uruchomić backend (nasłuchuje pod `https://localhost:7060`):
     ```powershell
     dotnet run --project ContactsApp/Contacts/Contacts.csproj --launch-profile https
     ```
  2. W drugim oknie terminala uruchomić frontend SPA:
     ```powershell
     dotnet run --project ContactsApp/Contacts.Web/Contacts.Web.csproj --launch-profile https
     ```

### Dane domyślnego konta do logowania
Przy pierwszym uruchomieniu backend automatycznie tworzy konto startowe umożliwiające zalogowanie się i testowanie operacji dodawania, edycji oraz usuwania:
* **Email:** `admin@admin.com`
* **Hasło:** `Admin123!`
