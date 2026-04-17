# AutoSalon Exam Minimal

Minimal working exam version in style `Form1 -> Form2 -> Form3`.

## Files to know

- `sql/AutoSalonCatalogDb.sql` - create DB, tables, keys, seed data.
- `AutoSalonCatalog/Forms/Form1.cs` - login form.
- `AutoSalonCatalog/Forms/Form2.cs` - catalog list, search, filter, sort, role rights.
- `AutoSalonCatalog/Forms/Form3.cs` - edit selected car (admin only).
- `AutoSalonCatalog/Controls/CarDetailsControl.cs` - user control for product card.

## Run DB

1. Open `sql/AutoSalonCatalogDb.sql` in SSMS.
2. Run script on `(localdb)\\MSSQLLocalDB` or your SQL Server.
3. Verify DB `AutoSalonCatalogDb` exists.

## Run app

1. Open `AutoSalonCatalog/AutoSalonCatalog.csproj` (or `AutoSalonSolution.slnx`).
2. Start project.

## Test accounts

- admin: `ivan@mail.ru` / `vgrj2345!JJK`
- manager: `petr@mail.ru` / `neuhrn56BG`
- client: `anna@mail.ru` / `eifdfjUN2343`

## 90-minute coding template

1. Build DB first: roles, users, cars, colors, PK/FK, test data.
2. Create `Form1` login and open `Form2(roleId, fio)`.
3. In `Form2`, write one `LoadCars()` query and bind to `DataGridView`.
4. Add role rights:
   - client: search + view
   - manager: + filter/sort + back to login
   - admin: + edit + delete
5. Add simple `Form3` for update and call `LoadCars()` after save.
