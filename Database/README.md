# Database - ClinicDB (SQL Server)

Scripts and documents for the Clinic Appointment and Patient Records System database.

| File | What it is |
|---|---|
| `00_create_database.sql` | Creates the empty database `ClinicDB` |
| `01_schema.sql` | Tables, constraints, indexes, triggers, views (re-runnable) |
| `02_seed.sql` | Lookup data and fictional demo data |
| `03_integrity_tests.sql` | 20 tests that try to break the rules + 6 tests of valid work |
| `DataDictionary.md` | Every table and column, normalization notes, rules, changes from the first ERD |
| `ERD.png` / `ERD.svg` / `ERD.dot` | The updated ERD (picture, vector, Graphviz source) |
| `ERD.mmd` | The same ERD as a Mermaid diagram (GitHub shows it when you open the file) |

## Requirements
SQL Server 2016 or later: Express, LocalDB (installed with Visual Studio) or a full edition.

## How to run

**Option A - SQL Server Management Studio (easiest)**
1. Connect to your server (for LocalDB: `(localdb)\MSSQLLocalDB`).
2. Open and run the files in order: `00`, `01`, `02`, `03`.
3. After `03`, the Messages tab must show only `PASS` lines and `Summary: 26 passed, 0 failed.`

**Option B - command line (`sqlcmd`)**
```
sqlcmd -S "(localdb)\MSSQLLocalDB" -I -b -i 00_create_database.sql
sqlcmd -S "(localdb)\MSSQLLocalDB" -I -b -i 01_schema.sql
sqlcmd -S "(localdb)\MSSQLLocalDB" -I -b -i 02_seed.sql
sqlcmd -S "(localdb)\MSSQLLocalDB" -I -b -i 03_integrity_tests.sql
```
The `-I` switch is required (it turns on QUOTED_IDENTIFIER, which filtered indexes need).

To start over, run `01_schema.sql` again (it drops and re-creates everything), then `02` and `03`.

## Connection string for the C# application
```
Server=(localdb)\MSSQLLocalDB;Database=ClinicDB;Integrated Security=true;
```
Use `System.Data.SqlClient` (included in .NET Framework 4.8) with **parameterized queries only**.

## Demo logins (fictional data, demo only)
| Username | Password | Role |
|---|---|---|
| admin | admin123 | Administrator |
| frontdesk1 | front123 | Receptionist |
| dr.sample1 | provider123 | Provider |
| dr.sample2 | provider123 | Provider |

Passwords are stored as `PBKDF2-SHA256$100000$<salt>$<hash>`. To verify a password in C# (.NET Framework 4.7.2 or later):
```csharp
var parts = stored.Split('$');                       // [0] algorithm, [1] iterations, [2] salt, [3] hash
byte[] salt = Convert.FromBase64String(parts[2]);
using (var kdf = new Rfc2898DeriveBytes(password, salt, int.Parse(parts[1]), HashAlgorithmName.SHA256))
{
    byte[] hash = kdf.GetBytes(32);
    bool ok = Convert.ToBase64String(hash) == parts[3];   // use a constant-time comparison in the real code
}
```

## Error numbers raised by the database
| Number | Meaning |
|---|---|
| 51000 | Provider profile linked to a user who is not a Provider |
| 51001 | Provider already has an overlapping appointment |
| 51002 | Provider has blocked time in that slot |
| 51003 | Inactive patient or provider cannot get a new appointment |
| 51004 | Completed visit note cannot be changed |
| 51005 / 51006 | Diagnoses / prescriptions of a completed visit are locked |
| 51007 | Payments would exceed the invoice total |
| 51008 | Invoice total cannot drop below the amount already paid |

The C# data layer should catch `SqlException`, look at `Number`, and show a friendly message.

## Git
```
git checkout -b feature/database-schema
git add Database
git commit -m "feat(db): add ClinicDB schema, seed data and integrity tests"
git push -u origin feature/database-schema
```
Then open a Pull Request so a teammate can review and run the scripts.
