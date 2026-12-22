# LibraryApp

Kitabxana üçün dörd layihəli C# həlli:

- `LibraryApp.Entities` — `Author`, `Book`, `Member` və `Loan` entity-ləri.
- `LibraryApp.DataAccess` — generic `IBaseRepository<T>` CRUD interfeysi və SQL Server repository-ləri. Dörd repository-nin hər biri öz `IBaseRepository<T>` tipini açıq şəkildə implement edir.
- `LibraryApp.Business` — dörd repository-ni UI üçün birləşdirir.
- `LibraryApp.UI` — kitabları göstərmək, müəllif/kitab/üzv əlavə etmək və kitab verilməsini qeydə almaq üçün konsol UI-si. Bağlantı sətri `App.config`-dədir.

## Bazanın yaradılması

`SQL/LibraryDB.sql` faylını SQL Server Management Studio-da açıb icra edin. Skript `LibraryDB` bazasını, dörd cədvəli, primary key-ləri, tələb olunan foreign key-ləri və `Members.Email` üçün UNIQUE məhdudiyyətini yaradır. Bazada həmin cədvəllər varsa, skripti yenidən icra etmək olar.

SQL Server instansiyanız `.` deyilsə, UI başlamazdan əvvəl `LibraryApp.UI/App.config` faylındakı `Server` dəyərini dəyişin.

Visual Studio-da `LibraryApp.sln`-i açın, NuGet paketlərini bərpa edin və `LibraryApp.UI`-ni startup project seçib işə salın. Hər repository `GetAll`, `GetById`, `Add`, `Update` və `Delete` metodlarını təqdim edir.
