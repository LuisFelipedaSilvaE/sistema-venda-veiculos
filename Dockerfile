# ETAPA 1: O Construtor (Usa a imagem do SDK)
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /appt

# Copia os arquivos do seu projeto C# do seu PC para dentro do container
COPY . ./

# Compila o seu projeto gerando os arquivos finais otimizados (Release)
RUN dotnet publish -c Release -o out

# ---------------------------------------------------

# ETAPA 2: O Servidor (Usa a imagem leve do ASP.NET)
FROM mcr.microsoft.com/dotnet/aspnet:10.0
WORKDIR /app

# Copia apenas os arquivos que foram compilados na ETAPA 1 (ignorando o código fonte)
COPY --from=build /app/out .

# Diz ao container o que ele deve fazer quando for ligado
ENTRYPOINT ["dotnet", "NomeDoSeuProjeto.dll"]