# DotNET 10 Goal

Small product API on .NET 10 with EF Core and SQL Server LocalDB.

```
dotnet run
```

Then open http://localhost:5080/swagger

The app creates the database on startup and fills in a few categories the first time. Sample calls are in `DotNET10Goal.http`. If LocalDB is not what you use, change the connection string in `appsettings.json`.
