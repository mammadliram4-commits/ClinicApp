# ClinicApp — Klinika Həkimləri

**Verilənlərə giriş:** ADO.NET (SqlConnection, SqlCommand, SqlDataReader, parametrlər)
**Platforma:** .NET Framework 4.7.2, Windows Forms + Class Library

## İşə salmaq

1. Proqram ilk açılışda SQL Server-i özü tapır və ClinicDB bazası yoxdursa onu cədvəllər və ilkin məlumatlarla yaradır. İstəsəniz `ClinicDB.sql` faylını SSMS-də əl ilə də icra edə bilərsiniz.
2. `ClinicApp.sln` faylını Visual Studio-da açın.
3. Qoşulmasa, SSMS-də "Server name" sahəsindəki adı `ClinicApp.UI/App.config` faylında `Server` açarına yazın
   (məs. `.\SQLEXPRESS` və ya `(localdb)\MSSQLLocalDB`).
4. F5 basın (ClinicApp.UI startup layihədir).

## Struktur

```
ClinicApp/
├── ClinicDB.sql                 — T-SQL: baza, cədvəllər, INSERT-lər
├── ClinicApp.sln
├── ClinicApp.Data/              — Class Library
│   ├── DatabaseInitializer.cs   — serveri tapır, bazanı yaradır
│   ├── Doctor.cs
│   ├── Specialty.cs
│   ├── IDoctorRepository.cs
│   └── DoctorRepository.cs      — ADO.NET
└── ClinicApp.UI/                — Windows Forms (Data-ya reference verir)
    ├── App.config               — server adı (Server)
    ├── Program.cs
    ├── MainForm.cs              — SQL kodu yoxdur, yalnız repository çağırılır
    └── MainForm.Designer.cs
```
