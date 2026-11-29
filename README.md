# Alunos:

  Gabriel de Oliveira Godinho;
  Waber de Medeiros Bernardino.

## Versões utilizadas

O projeto foi desenvolvido e testado com **PostgreSQL 19.0**, **SDK .NET 11.0.100** e **ASP.NET Core 11.0.0**. A alternativa com Docker descrita abaixo usa a imagem `postgres:17` (PostgreSQL 17).

## Como executar o estoque de eletrodomésticos

Este roteiro usa **Windows, PowerShell e o SDK .NET 11**. Para o banco, escolha um dos dois caminhos do passo 2. Em ambos, você pode fazer tudo pelo terminal, inclusive criar o banco. O pgAdmin é opcional.

### 1. Abrir a pasta do projeto e compilar

Baixe ou clone o repositório [TrabalhoDSIA](https://github.com/waberbaggins/TrabalhoDSIA). No Explorador de Arquivos, abra a pasta `TrabalhoDSIA` que contém `Estoque.sln`. Se usou **Code → Download ZIP**, extraia o arquivo primeiro. Nesse caso, a pasta costuma se chamar `TrabalhoDSIA-main`.

Dentro da pasta que contém `Estoque.sln`, clique na **barra de endereços**, digite `powershell` e pressione **Enter**. Execute os comandos abaixo nessa janela.

**Como ler os comandos:** copie uma linha por vez, pressione **Enter** e aguarde o PowerShell voltar a mostrar `PS ...>` antes de executar a próxima. Esse texto indica que o terminal está pronto. Se um comando apresentar erro, resolva-o antes de continuar. Use a **mesma janela** até o site iniciar.

Confira se o SDK 11 aparece na lista. Se faltar, instale o [SDK .NET 11 para Windows](https://dotnet.microsoft.com/download/dotnet/11.0) e abra o PowerShell novamente na pasta do projeto.

```powershell
dotnet --list-sdks
```

Restaure a ferramenta de migrações e compile a solução. A primeira execução precisa de internet para baixar as dependências.

```powershell
dotnet tool restore
dotnet build Estoque.sln
```

### 2. Escolher o PostgreSQL

**Execute apenas A ou B.** Depois, siga para o passo 3.

#### A. PostgreSQL local utilizando a senha

Com o serviço PostgreSQL em execução em `localhost:5432`, copie **a linha inteira abaixo exatamente como está**, incluindo o texto entre aspas, e pressione **Enter**.

```powershell
$env:PGPASSWORD = [System.Net.NetworkCredential]::new('', (Read-Host 'Senha local do PostgreSQL' -AsSecureString)).Password
```

**Agora digite sua senha.** Quando o terminal mostrar `Senha local do PostgreSQL:`, digite a senha do usuário `postgres` da **sua** instalação e pressione **Enter**. A digitação fica oculta. As palavras entre aspas no comando são a pergunta exibida na tela. Quando `PS ...>` reaparecer, vá para o passo 3.

#### B. Executar sem usar o PostgreSQL local ou sem a senha

Se você tem o **Docker Desktop** com suporte a contêineres Linux, abra-o e espere o mecanismo iniciar. Este caminho cria um PostgreSQL exclusivo para o trabalho, inclusive em um PC sem PostgreSQL instalado. Ele usa a porta local `55432` e uma senha de demonstração própria. Se precisar instalar o Docker, consulte o [guia oficial para Windows](https://docs.docker.com/desktop/setup/install/windows-install/).

**Só na primeira vez**, crie o banco de demonstração. O download inicial pode levar alguns minutos.

```powershell
docker run --name estoque-t1-postgres -d -p 127.0.0.1:55432:5432 -e POSTGRES_PASSWORD=estoque_demo_local -v estoque-t1-dados:/var/lib/postgresql/data postgres:17
```

Se já criou esse contêiner em uma execução anterior, use `docker start estoque-t1-postgres` no lugar de repetir o comando de criação. O volume `estoque-t1-dados` guarda seus cadastros entre execuções.

Confira se o banco está pronto. Se ainda estiver iniciando, aguarde alguns segundos e repita até aparecer `accepting connections`.

```powershell
docker exec estoque-t1-postgres pg_isready -h 127.0.0.1 -U postgres
```

**Em cada nova janela do PowerShell**, copie estas duas linhas para a aplicação usar o banco do Docker. A senha de exemplo é exclusiva desse contêiner, acessível pela porta publicada apenas no próprio PC. [Imagem oficial do PostgreSQL](https://hub.docker.com/_/postgres) · [Publicação de portas no Docker](https://docs.docker.com/engine/network/port-publishing/)

```powershell
$env:PGPASSWORD = 'estoque_demo_local'
$env:ConnectionStrings__Estoque = 'Host=127.0.0.1;Port=55432;Database=estoque_eletrodomesticos;Username=postgres'
```

### 3. Preparar o banco e iniciar o site

Na mesma janela do passo 2, execute a migração. Ela cria o banco `estoque_eletrodomesticos` e as tabelas. O usuário precisa ter permissão para criar o banco na primeira execução. Em um banco vazio, a migração também insere os exemplos. Repetir o comando aplica apenas migrações pendentes.

```powershell
dotnet ef database update --project Estoque.Data --startup-project Estoque.Web
```

Depois de concluir a migração, inicie a aplicação:

```powershell
dotnet run --project Estoque.Web --no-build --urls http://localhost:5080
```

**Deixe o PowerShell aberto.** Quando aparecer `Now listening on`, abra o [site](http://localhost:5080) no navegador. Para confirmar que a conexão com o banco funcionou, clique em **Gerenciar eletrodomésticos**. Na primeira execução com banco vazio, você verá uma geladeira e uma lavadora. Abra a [API de eletrodomésticos](http://localhost:5080/api/eletrodomesticos) para ver os mesmos registros em JSON.

### 4. Encerrar e abrir novamente

Para encerrar o site, pressione **Ctrl+C** no PowerShell. Se escolheu o Docker e também quiser parar o banco, execute `docker stop estoque-t1-postgres`. Fechar a janela do PowerShell descarta as configurações de conexão daquela sessão.

Na próxima vez, abra o PowerShell na pasta do projeto, repita o caminho escolhido no passo 2 e execute o comando `dotnet run` do passo 3. Se baixou uma versão nova do trabalho, repita também a compilação e a migração.

## Sobre o trabalho

O projeto da disciplina de Desenvolvimento em C# e .NET Core permite organizar eletrodomésticos por categoria e consultar preços e quantidades em estoque. As telas MVC/Razor e a API REST usam os mesmos serviços e o mesmo banco PostgreSQL.

Em uma instalação nova, **Refrigeração** começa com três unidades da Geladeira duplex 375 L a R$ 2.899,90, **Lavanderia** com a Lavadora 12 kg a R$ 1.799,00 e estoque zero, e **Cozinha** fica vazia. Se já existir alguma categoria ao aplicar a migração de demonstração, os cadastros existentes são preservados.

## Entidades

Cada eletrodoméstico pertence a uma categoria. Uma categoria pode existir vazia ou reunir vários modelos. Por exemplo, a categoria **Refrigeração** pode reunir uma **Geladeira Duplex 375 L** e um **Freezer Horizontal 200 L**, cada um com seu próprio saldo em estoque.

| Entidade | Campos persistidos | Navegação |
| --- | --- | --- |
| Categoria | `Id`, `Nome`, `Descricao`, `DataCadastro` | Coleção de eletrodomésticos |
| Eletrodoméstico | `Id`, `Modelo`, `Preco`, `QuantidadeEmEstoque`, `CategoriaId` | Categoria do modelo |

## Regras de negócio

- Ao cadastrar uma categoria, o sistema registra a data do cadastro. Essa data é preservada nas edições.
- O preço e a quantidade em estoque devem ser maiores ou iguais a zero. Um modelo esgotado pode continuar cadastrado com quantidade zero.
- Uma categoria só pode ser excluída quando estiver vazia. Para excluí-la, é preciso antes transferir seus modelos para outra categoria ou removê-los.

## Usar o cadastro de categorias

Na página inicial, abra **Gerenciar categorias**. Selecione **Nova categoria**, informe o nome e, se desejar, a descrição. Ao salvar, a listagem mostra a data de cadastro. Use **Editar** para alterar os dados ou **Excluir** para abrir a confirmação de exclusão.

## Usar o cadastro de eletrodomésticos

Abra **Gerenciar eletrodomésticos** e selecione **Novo eletrodoméstico**. Informe o modelo, escolha uma categoria e preencha o preço e a quantidade em estoque. Se ainda não houver categorias, o formulário oferece um link para cadastrar a primeira. A listagem mostra o nome da categoria de cada modelo. Em **Editar**, é possível atualizar o estoque ou transferir o modelo para outra categoria. A opção **Excluir** pede confirmação.

## API de eletrodomésticos

Com o site em execução, abra `http://localhost:5080/api/eletrodomesticos` para consultar o estoque em JSON.

| Método | Rota | Sucesso |
| --- | --- | --- |
| GET | `/api/eletrodomesticos` | 200 com a lista |
| GET | `/api/eletrodomesticos/{id}` | 200 com o modelo |
| POST | `/api/eletrodomesticos` | 201 com o registro e seu endereço no cabeçalho `Location` |
| PUT | `/api/eletrodomesticos/{id}` | 204 após a atualização |
| DELETE | `/api/eletrodomesticos/{id}` | 204 após a exclusão |

Para testar no Postman, escolha **Body → raw → JSON**. Os exemplos usam uma categoria de ID 1. Se sua categoria tiver outro ID, use o número que aparece no final do endereço ao editá-la na tela de categorias.

**Criar** — envie um POST para `http://localhost:5080/api/eletrodomesticos`.

```json
{
  "modelo": "Freezer horizontal 200 L",
  "preco": 1499.90,
  "quantidadeEmEstoque": 3,
  "categoriaId": 1
}
```

**Atualizar** — envie um PUT para o endereço retornado em `Location`, incluindo os quatro campos.

```json
{
  "modelo": "Freezer horizontal 200 L",
  "preco": 1399.90,
  "quantidadeEmEstoque": 2,
  "categoriaId": 1
}
```

Dados inválidos, como estoque negativo ou categoria inexistente, retornam 400. Consultar, atualizar ou excluir um eletrodoméstico por um ID inexistente retorna 404 quando a requisição é válida.
