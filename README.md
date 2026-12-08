# Mini Banco de Dados em C# (JSON & LINQ)

Este é um projeto de console desenvolvido em **C#** que simula o funcionamento de um mini banco de dados local. O programa faz o cadastro de duas identidades, realiza a persistência desses dados salvando-os em um arquivo físico no formato **JSON**, e permite fazer buscas personalizadas na memória.

## 🚀 Funcionalidades do Código

*   **Cadastro de Identidades:** Captura de forma sequencial o Nome, Idade e Gênero de duas pessoas distintas através do terminal (`Console.ReadLine()`).
*   **Persistência em Arquivo:** Transforma a lista de identidades em texto formatado através de **Serialização** e gera o arquivo físico chamado `jason.Json` utilizando `File.WriteAllText`.
*   **Leitura de Dados:** Realiza a **Desserialização** do arquivo lido da memória técnica (`File.ReadAllText`), convertendo o texto de volta em objetos manipuláveis pelo C#.
*   **Filtragem de Nome com LINQ:** Permite pesquisar uma pessoa cadastrada utilizando o método `.Where()`, trazendo o resultado mesmo se o usuário digitar o nome em maiúsculo ou minúsculo (`StringComparison.OrdinalIgnoreCase`).

## 🛠️ Tecnologias e Recursos Utilizados

*   **Linguagem:** C#
*   **System.Text.Json:** Usado para estruturar a serialização com a opção de organização visual `WriteIndented = true`.
*   **System.IO:** Usado para criar, salvar e ler o arquivo `jason.Json` no disco rígido.
*   **System.Linq:** Usado para buscar registros na lista de forma rápida com as expressões lambda `i => i.nome.Equals(...)`.

## 📋 Como Executar o Projeto

1. Certifique-se de ter o **.NET SDK** instalado no computador.
2. Crie um arquivo com o nome **`Program.cs`** e cole o código deste repositório.
3. No terminal da pasta do projeto, execute o comando:
   ```bash
   dotnet run
   ```

## 📁 Modelo do Arquivo Gerado (`jason.Json`)

Após a execução, o programa cria automaticamente um arquivo na mesma pasta estruturado exatamente assim:

```json
[
  {
    "nome": "Nome Informado",
    "idade": 0,
    "genero": "Gênero Informado"
  }
]
```
