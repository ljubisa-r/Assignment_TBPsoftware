# TESTING.md

> **Status:** radna verzija, ažurira se kako rad napreduje. Trenutno pokriva pripremu repozitorijuma, baseline, strukturu test projekata, ispravke početnog koda, Loaders ekran, To-Do listu (redosled, boje, Submit forma i prikaz), integracione i UI testove.

## 1. Pristup testiranju

Testovi su podeljeni po piramidi, na tri nivoa. Svaki nivo je u zasebnom projektu i ima svoju kategoriju (`TestCategory`), pa može da se pokrene odvojeno (zahtev 3.4).

| Nivo | Projekat | Kategorija | Šta proverava | Paralelno |
|---|---|---|---|---|
| Unit | `Assignment.Tests.Unit` | `Unit` | Jednu klasu ili funkciju: napredak thread-a, Total progress, redosled To-Do stavki, boje, submit. Bez pravih thread-ova, tajmera i `Thread.Sleep`. | Da (`MethodLevel`) |
| Integracioni | `Assignment.Tests.Integration` | `Integration` | Više komponenti zajedno, bez UI-a: pravi `TimerTicker` (interval 20 ms) sa pravim `ThreadWorker`-ima i `LoadersViewModel`-om, prebacivanje ekrana kroz `ShellViewModel`, tok Submit forma → lista. Na promene se čeka helperom `WaitUntil`, ne fiksnom pauzom. | Ne |
| UI | `Assignment.Tests.UI` | `UI` | Pokrenut `Assignment.exe` kojim FlaUI upravlja kao korisnik: dugmad, unos imena, izbor prioriteta, Cancel; čita trake napretka, listu i boju stavki. Page Object-i (`ShellPage`, `LoadersPage`, `ToDoPage`) skrivaju AutomationId-jeve, a na stanje se čeka (`UiWait`), nikad fiksnom pauzom. Nova instanca aplikacije za svaki test. | Ne |

Paralelizacija je podešena eksplicitno u `Properties/AssemblyInfo.cs` svakog projekta. Unit testovi nemaju deljeno stanje, pa mogu paralelno. Integracioni i UI testovi rade sa pravim vremenom i jednim prozorom aplikacije, pa idu jedan za drugim radi stabilnosti.

## 2. Izabrani alati i zašto

| Alat | Verzija | Zašto |
|---|---|---|
| **MSTest** (metapaket `MSTest`) | 4.5.3 | Već postavljen u zadatku, pa su postojeći skeleton testovi preneti bez prepisivanja. Podržava `TestCategory`, `DataRow` (data-driven testovi) i kontrolu paralelizacije. Metapaket donosi framework, adapter, `Microsoft.NET.Test.Sdk` i analyzere. |
| **Moq** | 4.21.0 | Najrašireniji mocking framework za .NET, predviđen za granice sistema. Za tajmer i izvor slučajnih brojeva su ipak dovoljni jednostavni ručno pisani fake-ovi (`FakeTicker`, `FakeRandomProvider` u `Fakes/`): čitljiviji su u testu i omogućavaju ručno okidanje otkucaja. |
| **FlaUI.UIA3** | 5.0.0 | Upravlja WPF aplikacijom preko UI Automation-a (UIA3) direktno iz testa, kao biblioteka u test procesu. WinAppDriver traži poseban server koji se pokreće pre testova i Developer Mode, a Microsoft ga više aktivno ne razvija; Appium Windows driver se oslanja na isti WinAppDriver. FlaUI ima i snimanje ekrana (`Capture`), koje se koristi za priloge pri padu i za proveru boje. |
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

Integracioni testovi traju oko 4 s (sa pokretanjem `dotnet test` oko 9 s).

**UI testovi** pokreću aplikaciju iz `Assignment\bin\<Konfiguracija>\Assignment.exe` (ista konfiguracija kao test projekat), pa rešenje mora prvo da se build-uje. Ako `Assignment.exe` ne postoji, test pada sa porukom koja navodi putanju i komandu za build. Preduslovi:

- interaktivna Windows sesija sa otključanim ekranom (ne servis, ne zaključan ekran ni minimizovana RDP sesija);
- tokom testova ne dirati miš i tastaturu: aplikacija otvara prozore u prvom planu;
- skaliranje ekrana može biti bilo koje (testirano na skaliranju većem od 100%): test proces je DPI-aware, pa se koordinate i snimci poklapaju.

UI testovi traju oko 45 s (12 testova, svaki pokreće i gasi aplikaciju).

**Opcija `--tick-ms=N`:** aplikacija prima interval otkucaja Loaders thread-ova u milisekundama (`Assignment.exe --tick-ms=100`). UI testovi je koriste sa 100 ms, pa thread od 10–50 otkucaja traje 1–5 s umesto 10–50 s. Bez opcije, ili sa neispravnom vrednošću (0, negativan broj, tekst), važi 1 s, kako zadatak traži. Opciju čita `AppOptions.Parse` (pokriven unit testovima), a `Bootstrapper` njome pravi `ShellViewModel` (composition root u `GetInstance`).

**Prilozi pri padu UI testa:** `TestCleanup` snima prozor aplikacije (`<test>_<vreme>.png`) i tekstualni ispis UI stabla (`<test>_<vreme>_uitree.txt`: tip kontrole, AutomationId, ime, enabled, pozicija). Oba fajla se prilažu rezultatu testa preko `TestContext.AddResultFile`, pa ih prikazuju Test Explorer i TRX izveštaj (`--logger trx`).

U Visual Studio-u: *Test Explorer* → grupisanje po *Traits* prikazuje kategorije `Unit`, `Integration` i `UI`.

### Uočeni problemi pri pokretanju

1. **`dotnet test Assignment.sln` ne radi.** dotnet CLI pokušava da build-uje legacy WPF projekat `Assignment.csproj` i pada na `GenerateResource` (`MSB4216`, pa `MSB4028`). Zato se build radi preko `msbuild`, a `dotnet test` se poziva po projektu sa `--no-build`. Isto važi i za CI.
2. **`msbuild /t:Restore,Build` u istom pozivu** (stari test projekat sa `packages.config`) nije kopirao MSTest adapter, pa je `vstest.console` javio *„No test is available“*. Rešenje je `-restore` umesto `/t:Restore,Build`. Kod starog projekta pomagao je i `/TestAdapterPath:packages\MSTest.TestAdapter.2.2.10\build\_common`. Posle prelaska na SDK-style projekte ovaj problem više ne postoji.

## 4. Trenutno stanje

| Datum | Build | Unit | Integration | UI |
|---|---|---|---|---|
| 2026-12-05 | prolazi, 0 upozorenja | 136 testova: 136 prošlo, 0 palo, 0 preskočeno; stabilno u 3 uzastopna pokretanja | 16 testova: 16 prošlo; stabilno u 5 uzastopnih pokretanja, ~4 s svako | 12 testova: 12 prošlo; stabilno u 3 uzastopna pokretanja, ~45 s svako |

Brojevi su po pokretanju, pa se svaki `DataRow` broji posebno:

| Klasa testova | Broj | Šta pokriva |
|---|---|---|
| `ThreadWorkerTests` | 15 | Napredak thread-a (uključujući 0%, 100%, Elapsed > Duration, Duration = 0), `Tick`, `Cancel`, obaveštenja o promeni. Sadrži 3 originalna skeleton testa. |
| `ThreadWorkerTickerTests` | 9 | Thread sa tickerom: otkucaj povećava napredak, posle Cancel-a i po završetku se ignoriše, ticker se zaustavlja i oslobađa. |
| `ThreadWorkerFactoryTests` | 3 | Trajanje iz izvora slučajnih brojeva, opseg `Next(10, 51)`, Id-jevi 1–3. |
| `SystemRandomProviderTests` | 1 | 1000 poziva sa fiksnim seed-om ostaje u 10–50 i pogađa obe granice. |
| `LoadersViewModelTests` | 25 | Tačno 3 thread-a, Total progress za sve kombinacije cancel-a, `CancelCommand`, pokretanje pri prvoj aktivaciji, gašenje pri zatvaranju. Sadrži 3 originalna skeleton testa. |
| `ShellViewModelTests` | 9 | Ponovno korišćenje ekrana, prethodni ekran se deaktivira a ne zatvara, thread-ovi rade i dok je prikazana To-Do lista, gase se sa aplikacijom. |
| `ToDoOrderingTests` | 19 | Pravilo redosleda: sva tri prioriteta, prazna lista, isti prioritet čuva redosled dodavanja, nedostajući prioriteti, tabela nad [1,1,2,3], scenario 3,1,2,1,3,2 → B,D,C,F,A,E, provere argumenata. |
| `ToDoItemTests` | 8 | Stavka čuva ime i prioritet; prazno ime i prioritet van 1–3 se odbijaju. |
| `PriorityToBrushConverterTests` | 8 | 1 → crvena, 2 → žuta, 3 → zelena; 0, 4, null i string → providna; `ConvertBack` nije podržan. |
| `ToDoSubmitViewModelTests` | 15 | Submit predaje stavku sa istim vrednostima, ime se trim-uje i prazni, prioritet ostaje; Submit je onemogućen bez imena (null, prazno, razmaci) ili bez prioriteta; promena imena diže `CanExecuteChanged`; obaveštenja o promeni; provera callback-a. |
| `ToDoListViewModelTests` | 5 | Lista je na početku prazna, `Add` ubacuje na mesto po pravilu redosleda, niz unosa ostaje uređen, null se odbija, Submit iz forme dodaje stavku u listu. |
| `RelayCommandTests` | 7 | `CanExecute` predikat i `RaiseCanExecuteChanged` (odeljak 7). |
| `AppOptionsTests` | 12 | Opcija `--tick-ms`: ispravna vrednost (i među drugim argumentima, bez obzira na velika slova); bez opcije, 0, negativan broj, tekst, prazno, decimalni i prevelik broj → podrazumevanih 1 s. |

Integracioni testovi:

| Klasa testova | Broj | Šta pokriva |
|---|---|---|
| `WaitHelperTests` | 2 | Pomoćnik za čekanje vraća čim je uslov ispunjen, a po isteku vremena pada sa porukom. |
| `TimerTickerIntegrationTests` | 2 | Pravi ticker otkucava više puta; posle `Stop`-a više ne otkucava (dok drugi ticker nastavlja). |
| `LoadersIntegrationTests` | 6 | Napredak raste sa pravim tajmerima; otkazan thread stoji dok drugi napreduje; `TotalProgress` javlja promene i posle cancel-a je prosek preostalih; svi thread-ovi stižu do 100% i ticker-i staju; svi otkazani → 0%; thread-ovi rade i dok je prikazana To-Do lista. |
| `ToDoFlowIntegrationTests` | 6 | Unos A3, B1, C2, D1, E3, F2 kroz formu daje B, D, C, F, A, E; neispravan unos (prazno ime, razmaci, bez prioriteta) ne dodaje stavku; forma je posle Submit-a spremna za sledeću stavku; stavke ostaju posle prebacivanja ekrana. |

Svaki test pokreće ekran kroz Caliburn aktivaciju i zatvara ga u `TestCleanup`, koji proverava i da nijedan ticker ne radi posle testa.

UI testovi:

| Klasa testova | Broj | Šta pokriva |
|---|---|---|
| `StartupAndNavigationTests` | 4 | Po pokretanju se vide oba dugmeta i nijedan ekran; klik na Loaders, odnosno To-Do List prikazuje taj ekran; prebacivanje tamo-amo. |
| `LoadersUiTests` | 4 | Tri thread-a sa labelom, procentom i Cancel dugmetom; napredak raste do 100%; Cancel zaustavlja samo taj thread i onemogućava njegovo dugme; Total progress je prosek aktivnih (posle cancel-a jednog i završetka ostalih tačno 100%), a kad su svi otkazani 0%. |
| `ToDoUiTests` | 4 | Unos A3, B1, C2, D1, E3, F2 kroz formu daje B, D, C, F, A, E; pozadina stavke je crvena, žuta, zelena (piksel sa snimka); Submit je onemogućen bez imena ili prioriteta, posle Submit-a ime se prazni a prioritet ostaje; stavke i neposlato ime ostaju posle prebacivanja ekrana. |

Svih šest originalnih skeleton testova je implementirano; nijedan više ne koristi `Assert.Inconclusive`.

Unit projekat referencira paket `Caliburn.Micro` 4.0.212 (ista verzija kao glavni projekat). Legacy projekat sa `packages.config` ne prenosi svoje pakete tranzitivno, a testovi koriste tipove iz Caliburn-a (`Screen`, `Conductor`, `PropertyChanged`). WPF sklopovi (`PresentationCore`, `PresentationFramework`, `WindowsBase`) su referencirani eksplicitno, jer ih koriste testovi konvertera boja i `RelayCommand`-a.

## 5. Šta (još) nije pokriveno

Integracioni testovi rade nad ViewModel-ima, bez prozora; binding-e, XAML, boje na ekranu i rad kroz kontrole pokrivaju UI testovi.

To-Do lista je povezana sa ekranom. Pravila (redosled, boje, kada je Submit dozvoljen, šta se dešava posle Submit-a) pokrivaju unit testovi. XAML (`ToDoListView.xaml`: boja pozadine stavke, raspored, `AutomationId`-jevi) pokrivaju UI testovi.

Pravi `TimerTicker` (pozadinska nit, interval od 1 s) unit testovi ne pokreću: proveravaju samo podrazumevani interval i odbijanje neispravnog intervala. Ponašanje sa pravim vremenom (napredak raste, cancelovan thread stoji, Total se ažurira) pokrivaju integracioni testovi sa skraćenim intervalom (odeljak 4). Da se Cancel dugme zaista onemogući na ekranu posle klika, proveravaju UI testovi.

UI testovi pritiskaju dugmad i biraju stavke preko UI Automation pattern-a (Invoke, Value, SelectionItem), a ne pomeranjem miša i kucanjem. Tako su stabilniji (ne zavise od položaja prozora i fokusa), ali ne proveravaju sam fizički klik ni redosled fokusa (Tab). Raspored kontrola i izgled van boje stavki proverava se samo okom.

Boja stavke se čita sa snimka ekrana, jer UI Automation ne izlaže pozadinu. Ta provera zavisi od toga da je prozor vidljiv i nije prekriven, što je deo preduslova za UI testove.

Promenu binding-a u `ToDoSubmitView.xaml` (TwoWay) pokriva UI test `ToDo_ItemsKeptAfterSwitchingViews`: uneto ime ostaje posle prebacivanja ekrana, a posle Submit-a se polje prazni. `Bootstrapper` nema unit test (pravi ga WPF pri pokretanju); pokrivaju ga UI testovi, koji svi pokreću aplikaciju sa `--tick-ms`.

## 6. Pretpostavke

Pretpostavke donete do sada, odnosno planirane za korake koji slede. Svaka će biti potvrđena ili ispravljena kad se korak uradi.

- **Završen thread (100%)** je i dalje „ne-cancelovan“, pa ulazi u Total progress sa 100% (test `TotalProgress_WhenThreadCompleted_StillCountsAsActive`). Cancel dugme ostaje dostupno i za završen thread; ako ga korisnik klikne, thread izlazi iz proseka.
- **Nasumično trajanje** je ceo broj sekundi od 10 do 50, **uključujući obe granice** (`Random.Next(10, 51)`, jer je gornja granica ekskluzivna).
- **„Inicijalizacija forme“**: thread-ovi se prave zajedno sa `LoadersViewModel`-om, a pokreću pri prvom prikazu Loaders ekrana (`OnInitializeAsync`, izvršava se jednom). Dok je prikazana To-Do lista, thread-ovi rade dalje; povratak na Loaders ih ne pokreće ponovo. Gase se tek kad se zatvori aplikacija.
- **Prebacivanje između ekrana** ne pravi nove ViewModel-e: `ShellViewModel` čuva po jednu instancu `LoadersViewModel` i `ToDoListViewModel` i ponovo ih aktivira. `ShellViewModel` je `Conductor<object>.Collection.OneActive`, koji prethodni ekran samo deaktivira; obični `Conductor<object>` bi ga zatvorio i time ugasio thread-ove.
- **Napredak se ažurira sa pozadinske niti.** Svaki thread ima svoj `TimerTicker` (posebna nit, čeka na `CancellationToken` između otkucaja). `ThreadWorker` čuva stanje pod `lock`-om, a `LoadersViewModel` javlja promenu `TotalProgress`-a preko Caliburn-a, koji je prebacuje na UI nit.
- **Neispravna To-Do stavka se odbija** već u modelu: prazno ime ili prioritet van 1–3 bacaju izuzetak, pa lista nikad ne sadrži takvu stavku.
- **Submit je onemogućen** dok ime nije uneto (prazno ili samo razmaci se ne računaju) i dok prioritet nije izabran. Na početku prioritet nije izabran.
- **Ime se trim-uje** pre nego što se stavka napravi (`"  Kupi hleb "` → `"Kupi hleb"`).
- **Posle Submit-a** polje za ime se prazni, a **izabrani prioritet ostaje**, da bi se brže unelo više stavki istog prioriteta.
- **Stavke istog prioriteta** ostaju u redosledu unosa (nova ide iza poslednje stavke istog prioriteta).
- **Nepoznat prioritet** (van 1–3) bi se prikazao providnom pozadinom; model takvu stavku ne dozvoljava, pa je to samo zaštita u konverteru.
- **Integracioni i UI testovi** koriste skraćeni interval tajmera, što zadatak eksplicitno dozvoljava, da testovi ne bi trajali desetinama sekundi. Integracioni testovi koriste otkucaj od 20 ms i kratka trajanja (10 otkucaja kad se čeka kraj, 50 kad thread mora da radi dok se proverava), pa ceo thread traje 0,2–1 s. Trajanje daje fiksni izvor „slučajnih“ brojeva, u dozvoljenom opsegu 10–50.
- **UI testovi** koriste otkucaj od 100 ms (`--tick-ms=100`), pa thread traje 1–5 s. Trajanje je pravo slučajno (10–50 otkucaja), pa testovi ne pretpostavljaju koji thread se prvi završava: čekaju stanje (npr. `Advanced` prihvata i thread koji je već na 100%).
- **Legacy format glavnog projekta** se zadržava. Build ide preko `msbuild`, ne preko `dotnet build`.

## 7. Uočeni problemi u početnom kodu

| # | Problem | Ispravka i obrazloženje | Testovi |
|---|---|---|---|
| 1 | Fajl `Commands/RellayCommand.cs` se ne zove kao klasa `RelayCommand` | Preimenovan u `RelayCommand.cs` (`git mv`, ažuriran `Assignment.csproj`), da bi se klasa lako našla po imenu fajla. | – |
| 2 | `RelayCommand.CanExecute` uvek vraća `true` | Dodat opcioni `Func<object, bool> canExecute`, da dugme (npr. Submit) može da bude onemogućeno dok unos nije ispravan. | `RelayCommandTests` |
| 3 | `ToDoSubmitViewModel` koristi privatne auto-propertije kao polja i imena propertija kao string literale | Obična privatna polja i `nameof(...)`, pa preimenovanje propertija ne može tiho da pokvari obaveštenja. | `ToDoSubmitViewModelTests` |
| 4 | `TextBox` u `ToDoSubmitView.xaml` ima `Mode=OneWayToSource` | `Mode=TwoWay, UpdateSourceTrigger=PropertyChanged`, da bi ViewModel mogao da isprazni polje posle Submit-a i da se uneti tekst prikaže posle prebacivanja ekrana. | ručno; UI testovi |
| 5 | `ToDoListViewModel` ne nasleđuje `ViewModelBase` | Nasleđuje `ViewModelBase` (Caliburn `Screen`), kao ostali ViewModel-i, pa ima obaveštenja o promenama i životni ciklus aktivacije. | `ToDoListViewModelTests` |
| 6 | `ShellViewModel` pri svakom kliku pravi novi child ViewModel (gubi se stanje, a thread-ovi Loaders-a bi se umnožavali) | Čuva po jednu instancu svakog ekrana (constructor injection + podrazumevani konstruktor za Caliburn) i ponovo je aktivira. Uz Loaders ekran je prešao na `Conductor<object>.Collection.OneActive`, da prebacivanje ne zatvara ekran sa thread-ovima. | `ShellViewModelTests` |
| 7 | `RelayCommand` nije imao način da javi da se `CanExecute` promenio bez korisničkog unosa (Cancel dugme je ostajalo omogućeno kad se klik simulira kroz UI Automation) | Dodat `RaiseCanExecuteChanged()`, koji `LoadersViewModel` poziva posle Cancel-a. | `RelayCommandTests` (sinhrono obrađuje red Dispatcher-a); UI testovi |
