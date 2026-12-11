###### ASP.NET-MVC-CORE-MVC

# docker
docker compose up -d

dotnet ef migrations add CriarTabelaEmployees
dotnet ef database update

# correr app
(entrar no diretorio primeiro) cd EmployeesManagement/
(para correr uma vez) dotnet run
(para correr e reiniciar se houver alteracoes) dotnet watch run