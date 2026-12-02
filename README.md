# Guitools12

Aplicativo desktop para Windows feito com WPF e .NET 8. Este commit publica uma estrutura inicial funcional baseada no código enviado.

## Requisitos

- Windows
- .NET 8 SDK

## Executar

Na pasta do projeto, rode:

```powershell
dotnet run
```

Para publicar um executável para Windows x64:

```powershell
dotnet publish -c Release -r win-x64 --self-contained true
```

O executável publicado ficará em `bin/Release/net8.0-windows/win-x64/publish/`.

## Segurança

Tokens do GitHub não devem ser incluídos no código-fonte. Se uma funcionalidade futura precisar de autenticação, configure a variável de ambiente `GITHUB_TOKEN` na máquina de execução. O projeto ainda é apenas o esqueleto da interface; não implementa clonagem de repositórios nem execução do `JogoAditivo.exe`.
