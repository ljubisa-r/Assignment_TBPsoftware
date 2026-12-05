# TESTING.md

## 1. Pristup testiranju

Testovi prate piramidu: najviše brzih unit testova, manje integracionih i nekoliko UI testova za glavne scenarije. Svaki nivo je u svom projektu i ima svoju kategoriju (`TestCategory`), pa se pokreće odvojeno.

| Nivo | Projekat | Kategorija | Šta proverava | Paralelno |
|---|---|---|---|---|
| Unit | `Assignment.Tests.Unit` | `Unit` | Jednu klasu: napredak thread-a i Total progress (sa graničnim slučajevima), opseg trajanja 10–50 s, redosled To-Do stavki, boja po prioritetu, Submit forma, opcija `--tick-ms`. Bez pravih thread-ova, tajmera i `Thread.Sleep`: tajmer i slučajni brojevi su zamenjeni fake-ovima. | Da |
| Integracioni | `Assignment.Tests.Integration` | `Integration` | ViewModel-i sa pravim `ThreadWorker`-ima i `TimerTicker`-om (otkucaj 20 ms): napredak raste, otkazan thread stoji, Total progress se ažurira, thread-ovi rade i dok je prikazana To-Do lista; tok forma → lista kroz komande. | Ne |
| UI | `Assignment.Tests.UI` | `UI` | Pokrenut `Assignment.exe`, kojim FlaUI upravlja kao korisnik: prebacivanje ekrana, napredak i Cancel, Total progress, unos stavki, redosled i boja. | Ne |

Testovi na sporijim nivoima čekaju na stanje (helperi `WaitUntil` i `UiWait`, provera na 10–50 ms), nikad fiksnom pauzom. Svaki test je nezavisan: integracioni test pravi svoje ViewModel-e i gasi tajmere u `TestCleanup`, a UI test pokreće svoju instancu aplikacije. Gde ima smisla, testovi su data-driven (`DataRow`).

## 2. Alati i zašto

- **MSTest 4** – bio je postavljen u zadatku, pa su skeleton testovi preneti bez prepisivanja. Ima `TestCategory`, `DataRow` i kontrolu paralelizacije. Test projekti su prebačeni u SDK-style format (net48), da bi radili sa `dotnet test`.
- **FlaUI (UIA3)** – upravlja WPF aplikacijom preko UI Automation-a, kao biblioteka u samom test procesu. WinAppDriver traži poseban server i Developer Mode, a Microsoft ga više aktivno ne razvija. Appium za Windows se oslanja na isti WinAppDriver. Sliku prozora (za proveru boje i priloge pri padu) daje Windows API `PrintWindow`, pa je tačna i kad drugi prozor prekriva aplikaciju.
- **Ručno pisani fake-ovi** (`FakeTicker`, `FakeRandomProvider`) umesto mocking biblioteke – interfejsi su mali, a test treba da „otkucava“ tajmer na komandu. Ručna klasa je za to čitljivija od podešavanja mock-a. Paket Moq je referenciran u unit projektu, ali ga trenutno nijedan test ne koristi.
- **UI Automation `AutomationId`** u XAML-u – stabilni lokatori, nezavisni od teksta i rasporeda. Page Object-i (`ShellPage`, `LoadersPage`, `ToDoPage`) drže lokatore na jednom mestu.

## 3. Kako se pokreću testovi

Potrebni su Windows, Visual Studio 2022 ili Build Tools (.NET Framework 4.8) i .NET SDK. Komande se pokreću iz korena repoa, u *Developer PowerShell for VS 2022*.

```powershell
msbuild Assignment.sln -restore -p:RestorePackagesConfig=true -p:Configuration=Debug
dotnet test Assignment.Tests.Unit\Assignment.Tests.Unit.csproj --no-build --filter TestCategory=Unit
dotnet test Assignment.Tests.Integration\Assignment.Tests.Integration.csproj --no-build --filter TestCategory=Integration
dotnet test Assignment.Tests.UI\Assignment.Tests.UI.csproj --no-build --filter TestCategory=UI
```

Build ide preko `msbuild`-a, a `dotnet test` se poziva po projektu sa `--no-build` (vidi odeljak 7). U Visual Studio-u Test Explorer, grupisan po *Traits*, prikazuje sve tri kategorije.

**UI testovi** pokreću `Assignment\bin\<Konfiguracija>\Assignment.exe`, pa rešenje mora prvo da se build-uje. Ako exe ne postoji, test pada sa porukom koja navodi putanju i komandu. Preduslovi su:

- interaktivna sesija sa otključanim ekranom (ne servis i ne minimizovana RDP sesija);
- tokom testova ne dirati miš i tastaturu.

Skaliranje ekrana nije bitno, jer je test proces DPI-aware.

**Opcija `--tick-ms=N`** zadaje interval otkucaja Loaders thread-ova u milisekundama. UI testovi pokreću aplikaciju sa `--tick-ms=100`, pa thread traje 1–5 s umesto 10–50 s. Bez opcije, ili sa neispravnom vrednošću, važi 1 s, kako zadatak traži.

**Kad UI test padne**, priloži se snimak prozora (`<test>_<vreme>.png`) i ispis UI stabla (`<test>_<vreme>_uitree.txt`). Prilaže ih `TestContext.AddResultFile`, pa se vide u Test Explorer-u i u TRX izveštaju (`--logger trx`, folder `TestResults`).

## 4. Trenutno stanje (2026-12-05)

| Kategorija | Testova | Rezultat | Trajanje |
|---|---|---|---|
| Unit | 136 | svi prolaze | ~1 s |
| Integration | 16 | svi prolaze, stabilno u 5 uzastopnih pokretanja | ~3–4 s |
| UI | 12 | svi prolaze, stabilno u 3 uzastopna pokretanja | ~45 s |

Build je bez upozorenja. Svih šest originalnih skeleton testova (`ThreadWorkerTests`, `LoadersViewModelTests`) je implementirano. Broje se pokretanja, pa se svaki `DataRow` računa posebno.

## 5. Šta nije pokriveno i zašto

- **Pravo vreme iz zadatka** (otkucaj 1 s, trajanje 10–50 s) se ne čeka ni u jednom testu, jer bi test trajao minutima. Logiku pokrivaju unit testovi, a ponašanje sa pravim tajmerom integracioni testovi sa kraćim otkucajem. Podrazumevani interval od 1 s je proveren unit testom i ručno u aplikaciji.
- **Izgled ekrana** (raspored, fontovi, poravnanje) nema automatsku proveru. UI testovi proveravaju sadržaj, stanje kontrola i boju stavki. Boja se čita sa slike prozora, jer UI Automation ne izlaže pozadinu.
- **Fizički klik i tastatura**: UI testovi rade preko UI Automation pattern-a (Invoke, Value, SelectionItem). To je stabilnije, ali ne proverava redosled fokusa (Tab).
- **`Bootstrapper`** nema unit test, jer ga pravi WPF pri pokretanju. Pokrivaju ga UI testovi, koji svi pokreću aplikaciju.
- **Code coverage i CI pipeline** nisu uključeni.

## 6. Pretpostavke

- **Završen thread (100%)** nije otkazan, pa i dalje ulazi u Total progress.
- **Thread-ovi se prave sa Loaders ekranom**, a pokreću pri njegovom prvom prikazu. Dok je prikazana To-Do lista, nastavljaju da rade. Povratak na Loaders ih ne pokreće ponovo, a gase se tek pri zatvaranju aplikacije.
- **Trajanje** je ceo broj sekundi od 10 do 50, **uključujući obe granice**.
- **Prebacivanje ekrana** čuva stanje: To-Do stavke i uneto ime ostaju.
- **Submit** je onemogućen dok ime (bez razmaka na krajevima) i prioritet nisu zadati. Ime se trim-uje. Posle Submit-a ime se prazni, a izabrani prioritet ostaje, da bi se brže unelo više stavki istog prioriteta.
- **Stavke istog prioriteta** ostaju u redosledu unosa. Nepoznat prioritet bi se prikazao providno; model takvu stavku ionako odbija.
- **Skraćeno vreme u testovima**: integracioni testovi koriste otkucaj od 20 ms (trajanje 10 ili 50 otkucaja), a UI testovi 100 ms. Zadatak to izričito dozvoljava.

## 7. Uočeni problemi i odluke

- **`dotnet test Assignment.sln` ne radi**: dotnet CLI ne ume da build-uje legacy WPF projekat (`GenerateResource`, MSB4216). Glavni projekat je namerno ostao u originalnom formatu, pa se build radi `msbuild`-om, a testovi po projektu sa `--no-build`.
- **Caliburn `Conductor<object>`** pri prebacivanju zatvara prethodni ekran i time bi ugasio thread-ove. `ShellViewModel` je zato `Conductor<object>.Collection.OneActive` i čuva po jednu instancu svakog ekrana.
- **Cancel dugme je ostajalo omogućeno** kad se klik zada kroz UI Automation, jer WPF osvežava `CanExecute` tek na korisnički unos. Dodat je `RelayCommand.RaiseCanExecuteChanged()`.
- **Provera boje u UI testovima**: pri skaliranju > 100% snimak je pokazivao pogrešan deo ekrana dok test proces nije postao DPI-aware. Snimak ekrana je pogrešan i kad drugi prozor prekrije aplikaciju, pa se slika uzima preko `PrintWindow` (prozor iscrtava sam sebe).
- **Ispravke početnog koda**:
  - fajl `RellayCommand.cs` preimenovan je u `RelayCommand.cs`;
  - `RelayCommand` je dobio `CanExecute` predikat;
  - `ToDoSubmitViewModel` koristi polja i `nameof`;
  - `TextBox` za ime ima `TwoWay` binding (bio je `OneWayToSource`, pa forma nije mogla da se isprazni);
  - `ToDoListViewModel` nasleđuje `ViewModelBase`.
