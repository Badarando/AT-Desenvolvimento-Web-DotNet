# Agência de Turismo

Projeto desenvolvido para o Assessment (AT) da disciplina
Desenvolvimento Web com .NET e Bases de Dados, do curso de
Análise e Desenvolvimento de Sistemas do Instituto Infnet.

**Aluno:** Marcos Paulo Valadares Badaró Moreira da Silva

## Sobre o projeto

Aplicação web para gerenciamento de uma agência de turismo,
permitindo o cadastro de clientes, pacotes turísticos,
reservas e cidades de destino.

## Tecnologias utilizadas

- C#
- .NET 10
- ASP.NET Core Razor Pages
- Entity Framework Core
- SQLite
- Bootstrap
- Visual Studio

## Funcionalidades

- Simulação de reservas com desconto de 10%.
- Registro de logs em memória, arquivo e console.
- Controle de capacidade dos pacotes turísticos.
- Cadastro e consulta de clientes.
- Cadastro de pacotes turísticos.
- Cadastro e validação de reservas.
- Bloqueio de reservas duplicadas.
- Sistema de anotações com arquivos TXT.
- CRUD de cidades de destino.
- Relacionamentos entre entidades com Entity Framework Core.
- Exclusão lógica de cidades.
- Autenticação e autorização utilizando cookies.

## Como executar o projeto

### 1. Pré-requisitos

- .NET 10 SDK
- Visual Studio com suporte ao .NET 10
- DB Browser for SQLite para inserção dos países de destino

### 2. Abrir o projeto

Clone ou baixe o repositório e abra o arquivo
`AgenciaTurismo.slnx` no Visual Studio.

Restaure os pacotes NuGet, caso necessário.

### 3. Criar o banco de dados

No Visual Studio, acesse:

Tools > NuGet Package Manager > Package Manager Console

Selecione AgenciaTurismo como projeto padrão e execute:

```powershell
Update-Database
```

O comando aplicará as migrations existentes e criará o banco
de dados SQLite.

### 4. Inserir os países de destino

Abra o arquivo `agenciaturismo.db` no DB Browser for SQLite.

Na aba Execute SQL, execute o seguinte comando uma única vez
no banco recém-criado:

```sql
INSERT INTO PaisesDestino (Nome)
VALUES
    ('Brasil'),
    ('Argentina'),
    ('Portugal'),
    ('Japão'),
    ('França');
```

Salve as modificações clicando em Write Changes.

### 5. Executar a aplicação

Execute o projeto pelo perfil HTTPS do Visual Studio,
utilizando F5 ou Ctrl + F5.

## Credenciais de acesso

Para fins acadêmicos, a autenticação foi implementada com
credenciais definidas diretamente no código, conforme
solicitado no enunciado.

| Campo | Valor |
|-------|-------|
| Usuário | admin |
| Senha | Turismo@2026 |

## Regras de negócio

- Um pacote turístico pode possuir vários destinos.
- Um cliente não pode realizar reservas duplicadas para
  o mesmo pacote e a mesma data.
- Novas reservas são bloqueadas quando a capacidade
  máxima do pacote é atingida.
- Somente pacotes com datas futuras e vagas disponíveis
  podem ser reservados.
- Cidades vinculadas a pacotes turísticos não podem
  ser excluídas.
- A exclusão de cidades é realizada de forma lógica,
  preservando os registros no banco de dados.

## Observações

O banco de dados local, os logs e as anotações utilizadas
durante os testes foram excluídos do versionamento por meio
do arquivo .gitignore.

As migrations necessárias para a criação do banco de dados
estão disponíveis no repositório.
