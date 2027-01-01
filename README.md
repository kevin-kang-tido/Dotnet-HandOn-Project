# Dotnet-HandOn-Project

## BUILD Fullstack APPLICATION WITH RAZOR

 - Razor View Engine and Razor Syntax






## working Enitty and Databse 
```
dotnet add src/KangUMS.Infrastructure package Microsoft.EntityFrameworkCore 

dotnet add src/KangUMS.\Web package Microsoft.EntityFrameworkCore 
```


## Adding connnection :
```
dotnet user-secrets init --project src/KangUMS.Web
dotnet user-secrets set "ConnectionStrings:Default" "Server=127.0.0.1;Port=3306;Database=kang_ums;User=kang;Password=YOUR_PASSWORD" --project src/KangUMS.Web 
```



