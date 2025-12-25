# BIP39 Seed Converter

![modo de uso](content/img/HowThisWorks.png)

Aplicação console em C# (.NET 8) para conversão de seeds BIP39 entre números e palavras.

## Sobre BIP39

BIP39 (Bitcoin Improvement Proposal 39) é um padrão que define uma lista de 2048 palavras para criar frases mnemônicas (seed phrases) de recuperação de carteiras de criptomoedas.

## Funcionalidades

-  Conversão de **números para palavras** BIP39
-  Conversão de **palavras para números** BIP39
-  Suporte para **Inglês** e **Português (PT-BR)**
-  Validação de quantidade de seeds (12, 16 ou 24 palavras)

## Como Usar

###  Executar o Programa

```bash
dotnet run
```

## Exemplos de Uso

### Converter Números para Palavras (Inglês)

```
Números: 1 2 3 4 5 6 7 8 9 10 11 12

Resultado: abandon ability able about above absent absorb abstract absurd abuse access accident
```

### Converter Palavras para Números (Inglês)

```
Palavras: galaxy ocean journey future desert winter diamond castle thunder victory wisdom planet

Resultado: 760 1224 964 757 478 2017 490 285 1805 1950 2019 1328
```

### Converter Números para Palavras (Português)

```
Números: 1 2 3 4 5 6 7 8 9 10 11 12

Resultado: abacate abaixo abalar abater abduzir abelha aberto abismo abotoar abranger abreviar abrigar
```

## Tecnologias

- **.NET 8**
- **C#**
- **System.Text.Json** (serialização/deserialização)

## Observações de Segurança

?? **IMPORTANTE**: Este é um projeto educacional/demonstrativo. 

**Nunca compartilhe suas seed phrases reais!** Seeds BIP39 reais dão acesso completo à sua carteira de criptomoedas.

## Licença

Projeto de estudo sobre BIP39.