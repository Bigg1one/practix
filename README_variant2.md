# Flower Boutique (Variant 2)

Minimal exam version in style `Form1 -> Form2 -> Form3`.

## Main files

- `sql/FlowerBoutiqueDb.sql` - DB create script (3NF, keys, data import from variant 2).
- `FlowerBoutique/Form1.cs` - authorization by login and password.
- `FlowerBoutique/Form2.cs` - catalog list, search, sort, role rights.
- `FlowerBoutique/Form3.cs` - edit selected product (admin only).
- `FlowerBoutique/Controls/ProductDetailsControl.cs` - user control card for selected product.

## Role rights

- `RoleId = 3` (Client): search + view only.
- `RoleId = 2` (Manager): search + sort + return to auth.
- `RoleId = 1` (Administrator): manager rights + edit + delete products.

## Run sequence

1. Run `sql/FlowerBoutiqueDb.sql` in SSMS.
2. Open `FlowerBoutique/FlowerBoutique.csproj` and start app.
3. Login with test accounts from DB script.

## PDF documents

- `docs/er_diagram_variant2.pdf`
- `docs/algorithm_flowchart_variant2.pdf`
