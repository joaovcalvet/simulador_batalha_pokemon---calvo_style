# Overview técnico do projeto

## Visão geral

O simulador é um aplicativo desktop Windows Forms em C# e .NET Framework 4.7.2. Os dados de Pokémon, habilidades e efetividade vêm de SQL Server LocalDB. A batalha usa imagens e sons locais; a música é reproduzida pelo controle COM do Windows Media Player.

## Camadas e tecnologias

- **TrabalhoFinalLp3 (WinForms):** formulários, eventos, navegação, apresentação e composição das dependências concretas.
- **TrabalhoFinalLp3.Application:** casos de uso para listar Pokémon, obter habilidades e descrições e preparar uma partida; define contratos de repositório, aleatoriedade e erros de aplicação.
- **TrabalhoFinalLp3.Domain:** modelos de Pokémon, habilidades e estado da partida, além de regras puras de atributos, dano, efetividade e ordem dos turnos.
- **TrabalhoFinalLp3.Infrastructure:** implementações SQL parametrizadas dos repositórios, fábrica de conexão LocalDB, resolução de caminhos de recursos e gerador aleatório.
- **TrabalhoFinalLp3.Tests:** testes MSTest para regras, casos de uso e repositórios simulados; não precisa conectar ao LocalDB para esses testes.

As dependências apontam para dentro: a interface compõe Application e Infrastructure; Application conhece Domain e contratos; Infrastructure implementa os contratos; Domain não depende de UI ou banco.

## Fluxo técnico

```text
Program.Main
  └─ Form1 (composição e apresentação)
       ├─ Form1_Load → GetPokemonOptionsUseCase → IPokemonRepository
       ├─ seleção → Sender → GetAvailableMovesUseCase / GetMoveDescriptionUseCase
       ├─ confirmação → PrepareBattleUseCase → IPokemonRepository + BattleSession
       └─ ações de batalha → Batalha / Var → BattleSession + BattleRules
            └─ efetividade → ITypeChartRepository → SqlTypeChartRepository → LocalDB
```

`Form1` cria `LocalDbConnectionFactory`, `SqlPokemonRepository`, `SqlTypeChartRepository` e o gerador aleatório. Os casos de uso consultam contratos, não controles nem SQL. As consultas de Pokémon, habilidades e tabela de tipos ficam em `TrabalhoFinalLp3.Infrastructure.Persistence.Repositories`. Os erros técnicos de persistência são encapsulados em `DataAccessException`; a interface registra detalhes via `Trace` e apresenta uma mensagem ao usuário.

## Arquivos e responsabilidades

- [`TrabalhoFinalLp3/Projeto/Forms/Form1.cs`](TrabalhoFinalLp3/Projeto/Forms/Form1.cs): registra eventos e compõe as dependências. Encaminha erros para apresentação centralizada.
- [`TrabalhoFinalLp3/Projeto/Classes/Sender.cs`](TrabalhoFinalLp3/Projeto/Classes/Sender.cs): adapta seleções e resultados dos casos de uso aos controles da batalha.
- [`TrabalhoFinalLp3/Projeto/Classes/Batalha.cs`](TrabalhoFinalLp3/Projeto/Classes/Batalha.cs): coordena a sequência visual dos turnos e atualiza a interface durante o combate.
- [`TrabalhoFinalLp3/Projeto/Classes/Var.cs`](TrabalhoFinalLp3/Projeto/Classes/Var.cs): ainda contém auxiliares de apresentação e parte da coordenação/regras legadas; mantém compatibilidade com os controles durante a migração.
- `TrabalhoFinalLp3.Domain/`: estado explícito da partida, modelos e regras independentes da UI.
- `TrabalhoFinalLp3.Application/UseCases/`: operações de aplicação; `PrepareBattleUseCase` prepara os dois participantes antes de aplicar o estado à sessão.
- `TrabalhoFinalLp3.Application/Contracts/Repositories/`: contratos de consulta de Pokémon e efetividade de tipos.
- `TrabalhoFinalLp3.Infrastructure/Persistence/Repositories/`: SQL parametrizado e mapeamento de registros para modelos de domínio.
- `TrabalhoFinalLp3.Tests/`: testes de regras e casos de uso com dependências simuladas.
- [`PLANO_REFATORACAO_ARQUITETURAL.md`](PLANO_REFATORACAO_ARQUITETURAL.md): fases e critérios que orientaram a migração.

## Considerações importantes

- A aplicação precisa do SQL Server LocalDB e do arquivo `Pokemon.mdf` no caminho esperado pela fábrica de conexão, relativo ao diretório atual de execução.
- O projeto continua dependente do componente COM do Windows Media Player, portanto a compilação e a execução completas requerem Windows com esse componente registrado.
- A execução dos turnos ainda é coordenada por código WinForms legado em `Batalha` e `Var`; a extração de regras já cobre cálculos centrais, mas não representa a migração integral do motor de batalha para um caso de uso independente.
- Os testes automatizados isolados cobrem regras e casos de uso sem banco. A verificação visual dos fluxos completos ainda depende do ambiente Windows, banco e ActiveX.
- A estratégia de caminho de banco e recursos depende do diretório de trabalho; deve ser revisitada se a distribuição do aplicativo mudar.
