# MedicalStore — .NET 10 LTS desktop edition

Windows personal-use medical/chemical inventory app with SQLite by default and an optional SQL Server backend. The root solution builds the modern app without Crystal Reports, Flash, MetroFramework, Access drivers or machine-installed assemblies.

The old .NET Framework 4.6.1 source remains in `MedicalStore/`; its solution is `legacy/MedicalStore.Legacy.sln`. It is a reference implementation and is **not** built by the root solution. This is a replacement desktop UI and shared data layer, not an in-place retarget of the old forms.

## Run on Windows

Install the .NET 10 SDK, then from the repository root:

```powershell
dotnet restore MedicalStore.sln
dotnet build MedicalStore.sln -c Release
dotnet test tests/MedicalStore.Tests -c Release
dotnet run --project src/MedicalStore.Desktop -c Release
```

Or download `MedicalStore-Windows-x64` from a successful **Build and test** GitHub Actions run, unzip it, and run `MedicalStore/MedicalStore.Desktop.exe`. This self-contained Windows x64 build does not require a separate .NET runtime.

Publish locally:

```powershell
dotnet publish src/MedicalStore.Desktop -c Release -r win-x64 --self-contained true -o artifacts/MedicalStore
dotnet publish src/MedicalStore.Migrate -c Release -r win-x64 --self-contained true -o artifacts/Migrate
```

The app is WinForms and requires Windows to run. Core/data projects and SQLite tests also run on Linux.

## SQLite storage and editing

First launch creates `%LOCALAPPDATA%/MedicalStore/medicalstore.db` automatically. No server or connection-string setup is required. Click **Storage location** to see the actual path.

Use **DB Browser for SQLite** or **SQLiteStudio** to inspect/edit this file. **SSMS does not open SQLite databases.** Close the app before manual edits and take a backup first. Money is stored in integer minor units (`500` means `5.00`), quantities in thousandths (`1500` means `1.5`). Dates use `yyyy-MM-dd`; enum `Kind` is `0` for medicine and `1` for chemical.

To change settings, create `appsettings.local.json` next to the executable, or in `src/MedicalStore.Desktop/` before a source build. It replaces the default settings file:

```json
{
  "Provider": "Sqlite",
  "SqlitePath": "%LOCALAPPDATA%/MedicalStore/medicalstore.db"
}
```

Relative paths resolve from the process working directory; use an absolute path for a custom location. Keep the live database on local disk. To move it, close the app, copy the `.db` file and update `SqlitePath`.

## Daily workflow

1. Add suppliers and racks, then add medicine/chemical products. Each product has **one explicit stock unit** (for example tablet, pack, gram or litre). Use separate products for different batch/expiry combinations.
2. New products start at zero stock. Use **New purchase / opening stock** to add stock. Use an explicit `Opening stock` party for a reconciled opening balance.
3. Add one or more sale lines and save once. Rate is per selected product's stock unit; quantities allow three decimals. Discount and tax are **invoice amounts**, not percentages. Invoice posting and stock updates commit together or roll back together.
4. Use **Invoices** to filter by date/customer and open an invoice for printing. **Print / PDF** uses Windows print preview and the configured printer (including Microsoft Print to PDF). CSV export is available on each grid.
5. Use daily/monthly/yearly **Sales / gross profit**, **Low stock** and **Expiry** reports. Gross profit uses the catalog purchase-rate snapshot taken at sale time; it is not FIFO/batch costing or net accounting profit.

Negative stock and expired-product sales are rejected. Saved invoices are immutable; there is no delete/edit/return workflow in this edition. Changing a product's stock unit/type while it has stock is rejected. Editing product metadata does not overwrite its stock.

This is a single-user local desktop app without a login screen. The old user administration, personal profile/image screens, Access storage, automatic pack/loose-unit conversion and Crystal `.rpt` templates are not carried into the new UI. Reports use native tabular printing rather than the old invoice layout/charts. Those original sources and report assets remain in the legacy project for reference.

## Backup and restore

**Backup SQLite** creates a consistent database snapshot using SQLite's online backup API, including the legacy archive. Choose a new filename; existing backup files are not overwritten. Copy backups to another drive as needed.

To restore: close MedicalStore, keep a copy of the current database, and set `SqlitePath` to a selected backup file. Restart the app. You can also replace the closed live database with a backup; remove stale `-wal`/`-shm` sidecars only after all connections are closed.

**Export app data (JSON)** exports new products, suppliers, racks, invoices and lines for inspection/interchange. It excludes the legacy archive and is not an automatic restore format. Use a SQLite backup for full restoration.

## Optional SQL Server + SSMS

Create/select your `MedicalStore` database in SSMS and execute [`database/sqlserver.sql`](database/sqlserver.sql). It creates only new `MS_*` tables and `dbo.MS_*` stored procedures; original tables are untouched. Choose this provider in `appsettings.local.json`:

```json
{
  "Provider": "SqlServer",
  "SqlServerConnectionString": "Server=.\\SQLEXPRESS;Database=MedicalStore;Integrated Security=True;Encrypt=True;TrustServerCertificate=True"
}
```

`TrustServerCertificate=True` is for a local instance with a self-signed certificate; use a trusted certificate and `False` for a properly configured remote server. Do not commit SQL login passwords. The old `App.config` is not used by the new app.

All SQL Server application data operations call named stored procedures with parameters. SQLite has no stored procedures; it executes the equivalent parameterized statements in the data layer. The UI contains no SQL. SQL schema checks and the migration reader use SQL directly for their setup/import duties.

SQLite and SQL Server are independent databases; changing the provider does not synchronize data. Use SSMS to back up SQL Server; the SQLite backup button is specific to SQLite. `MS_*` tables can be inspected in SSMS using the same minor-unit conventions.

## Bring old SQL Server data into SQLite

The application cannot connect to your personal SQL Server from this environment; run the importer on the machine that can reach it. Close the old app during migration. Use a new destination filename, so existing SQLite data cannot be overwritten.

Create a local, untracked settings JSON with `SqlServerConnectionString`, then:

```powershell
dotnet run --project src/MedicalStore.Migrate -c Release -- .\import-settings.json C:\MedicalStoreData\imported.db
# Or: .\Migrate\MedicalStore.Migrate.exe .\import-settings.json C:\MedicalStoreData\imported.db
```

The importer reads the SQL source in a consistent transaction and never writes to it. It copies all original `dbo` base tables except new `MS_*` tables into `Legacy_<table>` SQLite archive tables, retaining original columns, history, images and exact decimal text. It also maps known medicine/chemical product, supplier and rack masters into the new schema. The destination is published only after a successful import.

**Imported masters start with ZERO stock.** The old model keeps pack, item and sub-item balances/rates separately, so choosing a conversion silently would risk inventory errors. Check the **Legacy SQL archive** tab, reconcile the desired stock unit, purchase/sale rates and expiry for every imported product, then post an opening-stock purchase. Historical invoices remain browsable/exportable in that tab and are not reposted into the new invoice/profit reports. Legacy IDs remain in archived rows; new master IDs are assigned independently. Invalid source dates/numbers cause an import failure, leaving the source and destination unchanged.

Point the app at `imported.db` after reconciliation. The archive includes all copied legacy data; protect its database/backup files as you would the original SQL database.

## Validation and CI

```powershell
dotnet test tests/MedicalStore.Tests -c Release
```

SQLite tests cover persistence, exact money/quantity handling, transaction rollback, concurrent stock protection, quoted input, expired stock, immutable stock-unit semantics, report cost snapshots, backup restoration and JSON export.

The real SQL Server integration test is skipped unless `MEDICALSTORE_TEST_SQL` is set to an **isolated test server** connection string. It creates and drops its own uniquely named database (requires `CREATE DATABASE`), applies the actual stored-procedure script, exercises posting/rollback and imports representative legacy data. Do not point it at a production account/server.

GitHub Actions runs SQLite tests, an isolated SQL Server 2022 integration test, and a Windows form startup/data-binding smoke test plus build/publish. It uploads self-contained desktop and migration tool artifacts. A green build does not replace a manual Windows UI/printer check.
