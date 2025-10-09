# MultiDatabase

Proyecto para probar una arquitectura con múltiples origenes de datos.

La idea es que el origen sea configurable en el appsettings.json


##  Migraciones de ejemplo

#### Crear una migracion para SqlServer

```http
  Add-Migration AddEntityConfigurations_SqlServer -Project Alvaro.MultiDatabase.SqlServer -StartupProject Alvaro.MultiDatabase.Server -Context SqlServerDatabaseContext -OutputDir Migrations
```

#### Luego ejecutar la migración

```http
  Update-Database -Project Alvaro.MultiDatabase.SqlServer -StartupProject Alvaro.MultiDatabase.Server -Context SqlServerDatabaseContext
```

#### Crear una migracion para MySql

```http
  Add-Migration AddEntityConfigurations_MySql -Project Alvaro.MultiDatabase.MySql -StartupProject Alvaro.MultiDatabase.Server -Context MySqlDatabaseContext -OutputDir Migrations
```

#### Luego ejecutar la migración
```http
  Update-Database -Project Alvaro.MultiDatabase.MySql -StartupProject Alvaro.MultiDatabase.Server -Context MySqlDatabaseContext
```
