# TESTING.md

> **Status:** radna verzija, ažurira se kako rad napreduje. Trenutno pokriva pripremu repozitorijuma, baseline, strukturu test projekata i ispravke početnog koda.

## 1. Pristup testiranju

Testovi su podeljeni po piramidi, na tri nivoa. Svaki nivo je u zasebnom projektu i ima svoju kategoriju (`TestCategory`), pa može da se pokrene odvojeno (zahtev 3.4).

| Nivo | Projekat | Kategorija | Šta proverava | Paralelno |
|---|---|---|---|---|
| Unit | `Assignment.Tests.Unit` | `Unit` | Jednu klasu ili funkciju: napredak thread-a, Total progress, redosled To-Do stavki, boje, submit. Bez pravih thread-ova, tajmera i `Thread.Sleep`. | Da (`MethodLevel`) |
| Integracioni | `Assignment.Tests.Integration` | `Integration` | Više komponenti zajedno: Loaders sa pravim tajmerima i skraćenim intervalom, tok Submit forma → lista. | Ne |
| UI | `Assignment.Tests.UI` | `UI` | Pokrenuta aplikacija kojom se upravlja kao korisnik (klik, unos, izbor). | Ne |

Paralelizacija je podešena eksplicitno u `Properties/AssemblyInfo.cs` svakog projekta. Unit testovi nemaju deljeno stanje, pa mogu paralelno. Integracioni i UI testovi rade sa pravim vremenom i jednim prozorom aplikacije, pa idu jedan za drugim radi stabilnosti.

## 2. Izabrani alati i zašto

| Alat | Verzija | Zašto |
|---|---|---|
| **MSTest** (metapaket `MSTest`) | 4.5.3 | Već postavljen u zadatku, pa su postojeći skeleton testovi preneti bez prepisivanja. Podržava `TestCategory`, `DataRow` (data-driven testovi) i kontrolu paralelizacije. Metapaket donosi framework, adapter, `Microsoft.NET.Test.Sdk` i analyzere. |
| **Moq** | 4.21.0 | Najrašireniji mocking framework za .NET. Koristi se samo za granice sistema (tajmer, izvor slučajnih brojeva), ne za domenske klase. |
| **FlaUI.UIA3** | 5.0.0 | Upravlja WPF aplikacijom preko UI Automation-a direktno iz testa. Za razliku od WinAppDriver-a ne traži poseban server ni Developer Mode, i aktivno se održava. |
| **SDK-style test projekti** (net48) | – | Kratki `.csproj` fajlovi sa `PackageReference` umesto `packages.config`, i rad sa `dotnet test`. |

Glavni projekat `Assignment` je namerno ostao u starom (legacy) formatu, kakav je dat u zadatku, da se ne menja više od potrebnog.

## 3. Kako se build-uje i pokreću testovi

Preduslovi: Windows, Visual Studio 2022 (ili Build Tools) sa .NET Framework 4.8 i .NET SDK. Komande se pokreću iz korena repoa, u *Developer PowerShell for VS 2022* (tu je `msbuild` na PATH-u).

**Build (restore i build u jednom pozivu):**

```powershell
msbuild Assignment.sln -restore -p:RestorePackagesConfig=true -p:Configuration=Debug
```

**Testovi po kategoriji:**

```powershell
dotnet test Assignment.Tests.Unit\Assignment.Tests.Unit.csproj --no-build --filter TestCategory=Unit
dotnet test Assignment.Tests.Integration\Assignment.Tests.Integration.csproj --no-build --filter TestCategory=Integration
dotnet test Assignment.Tests.UI\Assignment.Tests.UI.csproj --no-build --filter TestCategory=UI
```

U Visual Studio-u: *Test Explorer* → grupisanje po *Traits* prikazuje kategorije `Unit`, `Integration` i `UI`.

### Uočeni problemi pri pokretanju

1. **`dotnet test Assignment.sln` ne radi.** dotnet CLI pokušava da build-uje legacy WPF projekat `Assignment.csproj` i pada na `GenerateResource` (`MSB4216`, pa `MSB4028`). Zato se build radi preko `msbuild`, a `dotnet test` se poziva po projektu sa `--no-build`. Isto važi i za CI.
2. **`msbuild /t:Restore,Build` u istom pozivu** (stari test projekat sa `packages.config`) nije kopirao MSTest adapter, pa je `vstest.console` javio *„No test is available“*. Rešenje je `-restore` umesto `/t:Restore,Build`. Kod starog projekta pomagao je i `/TestAdapterPath:packages\MSTest.TestAdapter.2.2.10\build\_common`. Posle prelaska na SDK-style projekte ovaj problem više ne postoji.

## 4. Trenutno stanje

| Datum | Build | Unit | Integration | UI |
|---|---|---|---|---|
| 2026-12-05 | prolazi, 0 upozorenja | 22 testa: 16 prošlo, 0 palo, 6 preskočeno (`Assert.Inconclusive`); stabilno u 3 uzastopna pokretanja | 0 testova | 0 testova |

Šest skeleton testova (`ThreadWorkerTests`, `LoadersViewModelTests`) su preneti iz početnog projekta i za sada su *Inconclusive*. Implementiraju se zajedno sa klasama `ThreadWorker` i `LoadersViewModel`.

Ostalih 16 testova pokriva ispravke početnog koda (odeljak 7): `RelayCommandTests` (6), `ToDoSubmitViewModelTests` (3), `ToDoListViewModelTests` (1) i `ShellViewModelTests` (6). Brojevi su po pokretanju, pa se svaki `DataRow` broji posebno.

Unit projekat referencira paket `Caliburn.Micro` 4.0.212 (ista verzija kao glavni projekat). Legacy projekat sa `packages.config` ne prenosi svoje pakete tranzitivno, a testovi koriste tipove iz Caliburn-a (`Screen`, `Conductor`, `PropertyChanged`).

## 5. Šta (još) nije pokriveno

Funkcionalnosti iz zadatka (Loaders, sortiranje i boje To-Do liste, Submit) još nisu implementirane, pa ni njihovi testovi ne postoje. Promena binding-a u `ToDoSubmitView.xaml` nema automatski test (XAML se ne testira unit testovima); pokriće je dati UI testovi, a ručno je provereno da uneti tekst ostaje posle prebacivanja ekrana. Ovaj odeljak se na kraju dopunjuje onim što svesno ostaje nepokriveno (npr. XAML izgled i `Bootstrapper`) i razlogom zašto.

## 6. Pretpostavke

Pretpostavke donete do sada, odnosno planirane za korake koji slede. Svaka će biti potvrđena ili ispravljena kad se korak uradi.

- **Završen thread (100%)** je i dalje „ne-cancelovan“, pa ulazi u Total progress.
- **Prebacivanje između ekrana** ne pravi nove ViewModel-e (implementirano): `ShellViewModel` čuva po jednu instancu `LoadersViewModel` i `ToDoListViewModel` i ponovo ih aktivira. Stanje Loaders-a i To-Do liste se čuva, a thread-ovi se ne umnožavaju.
- **Posle Submit-a** polje za ime se prazni.
- **Integracioni i UI testovi** koriste skraćeni interval tajmera, što zadatak eksplicitno dozvoljava, da testovi ne bi trajali desetinama sekundi.
- **Legacy format glavnog projekta** se zadržava. Build ide preko `msbuild`, ne preko `dotnet build`.

## 7. Uočeni problemi u početnom kodu

| # | Problem | Ispravka i obrazloženje | Testovi |
|---|---|---|---|
| 1 | Fajl `Commands/RellayCommand.cs` se ne zove kao klasa `RelayCommand` | Preimenovan u `RelayCommand.cs` (`git mv`, ažuriran `Assignment.csproj`), da bi se klasa lako našla po imenu fajla. | – |
| 2 | `RelayCommand.CanExecute` uvek vraća `true` | Dodat opcioni `Func<object, bool> canExecute`, da dugme (npr. Submit) može da bude onemogućeno dok unos nije ispravan. | `RelayCommandTests` |
| 3 | `ToDoSubmitViewModel` koristi privatne auto-propertije kao polja i imena propertija kao string literale | Obična privatna polja i `nameof(...)`, pa preimenovanje propertija ne može tiho da pokvari obaveštenja. | `ToDoSubmitViewModelTests` |
| 4 | `TextBox` u `ToDoSubmitView.xaml` ima `Mode=OneWayToSource` | `Mode=TwoWay, UpdateSourceTrigger=PropertyChanged`, da bi ViewModel mogao da isprazni polje posle Submit-a i da se uneti tekst prikaže posle prebacivanja ekrana. | ručno; UI testovi |
| 5 | `ToDoListViewModel` ne nasleđuje `ViewModelBase` | Nasleđuje `ViewModelBase` (Caliburn `Screen`), kao ostali ViewModel-i, pa ima obaveštenja o promenama i životni ciklus aktivacije. | `ToDoListViewModelTests` |
| 6 | `ShellViewModel` pri svakom kliku pravi novi child ViewModel (gubi se stanje, a thread-ovi Loaders-a bi se umnožavali) | Čuva po jednu instancu svakog ekrana (constructor injection + podrazumevani konstruktor za Caliburn) i ponovo je aktivira. | `ShellViewModelTests` |
