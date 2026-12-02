# Planejamento Técnico da API

## 1. Objetivo

Este documento apresenta o planejamento técnico da API REST do sistema Controle de Treinos de Academia, definindo as regras de negócio, os DTOs, os endpoints, os métodos HTTP, os parâmetros de entrada, os formatos das respostas, os códigos HTTP e as responsabilidades das camadas da aplicação.

A API será desenvolvida utilizando .NET 10, C#, Entity Framework Core e SQLite, seguindo a arquitetura em camadas Controller, Service e Repository.

---

# 2. Regras de negócio

As regras de negócio definem as condições que o sistema deve respeitar durante suas operações.

## 2.1. Cadastro e autenticação

**RN01.** O cadastro da usuária deve exigir nome, e-mail e senha.

**RN02.** O e-mail deve ser único. Não será permitido cadastrar duas contas com o mesmo e-mail.

**RN03.** A senha deve possuir no mínimo 8 caracteres.

**RN04.** A senha deve ser armazenada somente em formato de hash, nunca em texto puro.

**RN05.** No login, a usuária deve informar e-mail e senha.

**RN06.** Caso as credenciais estejam corretas, a API deve retornar um token de autenticação.

**RN07.** Caso as credenciais estejam incorretas, o acesso deve ser negado sem informar se o erro ocorreu no e-mail ou na senha.

**RN08.** Todas as rotas, exceto cadastro e login, devem exigir autenticação por token.

## 2.2. Exercícios

**RN09.** Cada exercício deve pertencer a uma única usuária.

**RN10.** O exercício deve possuir nome e grupo muscular.

**RN11.** O nome do exercício deve possuir entre 2 e 60 caracteres.

**RN12.** O grupo muscular deve corresponder a um dos seguintes valores:

- Peito;
- Costas;
- Pernas;
- Ombros;
- Braços;
- Abdômen;
- Outro.

**RN13.** A usuária somente pode listar, alterar e excluir seus próprios exercícios.

**RN14.** Um exercício utilizado em algum treino não pode ser excluído.

**RN15.** Para excluir um exercício utilizado em um treino, a usuária deverá primeiro removê-lo dos treinos.

## 2.3. Treinos e séries

**RN16.** Cada treino deve pertencer a uma única usuária.

**RN17.** Um treino deve possuir nome, observações opcionais e pelo menos uma série.

**RN18.** Cada série do treino deve estar associada a um exercício cadastrado pela própria usuária.

**RN19.** Cada série deve possuir exercício, ordem, repetições alvo e carga sugerida.

**RN20.** A ordem das séries deve ser única dentro de cada treino.

**RN21.** As repetições alvo devem ser um número inteiro entre 1 e 100.

**RN22.** A carga sugerida não pode ser negativa. O valor zero é permitido.

**RN23.** A usuária somente pode consultar e alterar seus próprios treinos.

**RN24.** Um treino pode ser alterado ou excluído.

**RN25.** A exclusão de um treino não deve apagar as sessões realizadas anteriormente a partir dele.

## 2.4. Registro de sessões

**RN26.** Para registrar uma sessão, a usuária deve selecionar um treino existente.

**RN27.** Cada sessão deve estar associada a um único treino.

**RN28.** Para cada série executada, devem ser informadas a carga real utilizada e a quantidade de repetições realizadas.

**RN29.** A sessão pode ser registrada de uma vez ou preenchida gradualmente, série por série.

**RN30.** Uma série não realizada pode permanecer sem preenchimento.

**RN31.** Uma série não preenchida não deve ser considerada nos cálculos de maior carga.

**RN32.** A carga real não pode ser negativa. O valor zero é permitido.

**RN33.** A quantidade de repetições realizadas deve ser um número inteiro entre 1 e 100.

**RN34.** Uma sessão somente pode receber registros de séries pertencentes ao treino selecionado.

**RN35.** Os valores registrados em uma sessão representam a execução real do exercício, não os valores planejados no treino.

**RN36.** Alterações realizadas posteriormente no treino não devem modificar os registros das sessões anteriores.

## 2.5. Consulta da maior carga

**RN37.** A maior carga deve ser calculada utilizando somente os registros de sessões efetivamente realizadas.

**RN38.** A carga sugerida no planejamento do treino não deve participar do cálculo.

**RN39.** A resposta deve apresentar a maior carga registrada e a data em que foi utilizada.

**RN40.** Caso não exista registro para o exercício, a API deve informar que ainda não há registros, em vez de retornar zero.

**RN41.** A usuária somente pode consultar informações dos próprios exercícios e registros.

## 2.6. Histórico (funcionalidade extra)

**RN42.** A consulta deve permitir informar uma data inicial e uma data final.

**RN43.** A usuária poderá escolher o agrupamento por semana ou mês.

**RN44.** Cada período deve apresentar a quantidade de sessões realizadas e a maior carga registrada.

**RN45.** A semana deve começar na segunda-feira.

**RN46.** O mês deve considerar o primeiro e o último dia do mês.

**RN47.** Séries não preenchidas não devem participar dos cálculos.

---

# 3. DTOs (Data Transfer Objects)

DTOs são objetos utilizados para definir quais dados a API recebe e quais dados devolve nas requisições.

Eles permitem separar os dados enviados pelo cliente das entidades utilizadas internamente pela aplicação.

## 3.1. Autenticação

### CadastroUsuarioDTO

Dados recebidos para criar uma conta.

| Atributo | Tipo | Obrigatório |
|---|---|---|
| nome | string | Sim |
| email | string | Sim |
| senha | string | Sim |

Validações:
- E-mail único.
- Senha com pelo menos 8 caracteres.

### LoginDTO

Dados recebidos para autenticação.

| Atributo | Tipo | Obrigatório |
|---|---|---|
| email | string | Sim |
| senha | string | Sim |

### UsuarioRespostaDTO

Dados devolvidos após o cadastro.

| Atributo | Tipo |
|---|---|
| id | int |
| nome | string |
| email | string |

A senha e o hash da senha nunca devem ser retornados.

### LoginRespostaDTO

Dados devolvidos após o login.

| Atributo | Tipo |
|---|---|
| token | string |
| usuario | UsuarioRespostaDTO |

## 3.2. Exercícios

### CriarExercicioDTO

| Atributo | Tipo | Obrigatório |
|---|---|---|
| nome | string | Sim |
| grupoMuscular | string | Sim |

### AtualizarExercicioDTO

| Atributo | Tipo | Obrigatório |
|---|---|---|
| nome | string | Sim |
| grupoMuscular | string | Sim |

### ExercicioRespostaDTO

| Atributo | Tipo |
|---|---|
| id | int |
| nome | string |
| grupoMuscular | string |

O identificador da usuária será obtido pelo token de autenticação, não pelo corpo da requisição.

## 3.3. Treinos

### CriarTreinoDTO

| Atributo | Tipo | Obrigatório |
|---|---|---|
| nome | string | Sim |
| observacoes | string? | Não |
| series | List<SerieTreinoDTO> | Sim |

### SerieTreinoDTO

Representa cada série adicionada ao treino.

| Atributo | Tipo | Obrigatório |
|---|---|---|
| exercicioId | int | Sim |
| ordem | int | Sim |
| repeticoesAlvo | int | Sim |
| cargaSugerida | decimal | Sim |

Validações:
- O treino deve possuir pelo menos uma série.
- A ordem não pode se repetir dentro do mesmo treino.
- O exercício deve pertencer à usuária.
- As repetições devem estar entre 1 e 100.
- A carga sugerida não pode ser negativa.

### AtualizarTreinoDTO

Possui os mesmos campos de `CriarTreinoDTO`, permitindo atualizar o nome, as observações e a composição das séries do treino.

### TreinoRespostaDTO

| Atributo | Tipo |
|---|---|
| id | int |
| nome | string |
| observacoes | string? |
| series | List<SerieTreinoRespostaDTO> |

### SerieTreinoRespostaDTO

| Atributo | Tipo |
|---|---|
| id | int |
| exercicioId | int |
| nomeExercicio | string |
| ordem | int |
| repeticoesAlvo | int |
| cargaSugerida | decimal |

## 3.4. Sessões

### CriarSessaoDTO

| Atributo | Tipo | Obrigatório |
|---|---|---|
| treinoId | int | Sim |
| registros | List<RegistroSerieDTO> | Sim |

### RegistroSerieDTO

Representa os dados reais de cada série executada.

| Atributo | Tipo | Obrigatório |
|---|---|---|
| serieTreinoId | int | Sim |
| cargaReal | decimal? | Não |
| repeticoesReal | int? | Não |

Os dois campos de execução devem ser preenchidos juntos ou permanecer ambos nulos quando a série não tiver sido realizada.

### AtualizarRegistroSerieDTO

Utilizado para preencher ou corrigir os dados de uma série de uma sessão já registrada.

| Atributo | Tipo | Obrigatório |
|---|---|---|
| cargaReal | decimal? | Não |
| repeticoesReal | int? | Não |

Quando preenchidos, os valores devem respeitar as regras de carga e repetições.

### SessaoRespostaDTO

| Atributo | Tipo |
|---|---|
| id | int |
| treinoId | int |
| nomeTreino | string |
| dataRealizacao | DateTime |
| registros | List<RegistroSerieRespostaDTO> |

### RegistroSerieRespostaDTO

| Atributo | Tipo |
|---|---|
| id | int |
| serieTreinoId | int |
| ordem | int |
| nomeExercicio | string |
| cargaReal | decimal? |
| repeticoesReal | int? |

A data da sessão será registrada automaticamente pelo sistema no momento do cadastro.

## 3.5. Consulta da maior carga

### MaiorCargaRespostaDTO

| Atributo | Tipo |
|---|---|
| exercicioId | int |
| nomeExercicio | string |
| maiorCarga | decimal |
| dataRegistro | DateTime |

Caso não existam registros, a API deverá informar que ainda não há dados para aquele exercício. Nesse caso, não deverá retornar uma maior carga igual a zero.

---

# 4. Endpoints da API

Os endpoints representam os caminhos utilizados pelo cliente para acessar as funcionalidades da API.

O prefixo utilizado será `/api`.

## 4.1. Autenticação

| Método HTTP | Endpoint | Descrição | Autenticação |
|---|---|---|---|
| POST | /api/auth/cadastro | Cadastrar uma usuária | Não |
| POST | /api/auth/login | Realizar login e obter token | Não |

### POST /api/auth/cadastro

**Entrada:** CadastroUsuarioDTO.

**Sucesso:** 201 Created.

**Resposta:** UsuarioRespostaDTO.

### POST /api/auth/login

**Entrada:** LoginDTO.

**Sucesso:** 200 OK.

**Resposta:** LoginRespostaDTO.

## 4.2. Exercícios

| Método HTTP | Endpoint | Descrição |
|---|---|---|
| POST | /api/exercicios | Cadastrar exercício |
| GET | /api/exercicios | Listar exercícios da usuária |
| GET | /api/exercicios/{id} | Consultar um exercício |
| PUT | /api/exercicios/{id} | Atualizar exercício |
| DELETE | /api/exercicios/{id} | Excluir exercício |

Todas as rotas exigem autenticação.

### POST /api/exercicios

**Entrada:** CriarExercicioDTO.

**Sucesso:** 201 Created.

**Resposta:** ExercicioRespostaDTO.

### GET /api/exercicios

**Entrada:** Nenhuma.

**Sucesso:** 200 OK.

**Resposta:** Lista de ExercicioRespostaDTO.

### GET /api/exercicios/{id}

**Parâmetro:** ID do exercício.

**Sucesso:** 200 OK.

**Resposta:** ExercicioRespostaDTO.

### PUT /api/exercicios/{id}

**Parâmetro:** ID do exercício.

**Entrada:** AtualizarExercicioDTO.

**Sucesso:** 200 OK.

**Resposta:** ExercicioRespostaDTO atualizado.

### DELETE /api/exercicios/{id}

**Parâmetro:** ID do exercício.

**Sucesso:** 204 No Content.

**Regra:** A exclusão será recusada caso o exercício esteja associado a algum treino.

## 4.3. Treinos

| Método HTTP | Endpoint | Descrição |
|---|---|---|
| POST | /api/treinos | Criar treino |
| GET | /api/treinos | Listar treinos da usuária |
| GET | /api/treinos/{id} | Consultar um treino |
| PUT | /api/treinos/{id} | Atualizar treino |
| DELETE | /api/treinos/{id} | Excluir treino |

Todas as rotas exigem autenticação.

### POST /api/treinos

**Entrada:** CriarTreinoDTO.

**Sucesso:** 201 Created.

**Resposta:** TreinoRespostaDTO.

### GET /api/treinos

**Entrada:** Nenhuma.

**Sucesso:** 200 OK.

**Resposta:** Lista de TreinoRespostaDTO.

### GET /api/treinos/{id}

**Parâmetro:** ID do treino.

**Sucesso:** 200 OK.

**Resposta:** TreinoRespostaDTO.

### PUT /api/treinos/{id}

**Parâmetro:** ID do treino.

**Entrada:** AtualizarTreinoDTO.

**Sucesso:** 200 OK.

**Resposta:** TreinoRespostaDTO atualizado.

### DELETE /api/treinos/{id}

**Parâmetro:** ID do treino.

**Sucesso:** 204 No Content.

**Regra:** A exclusão não poderá apagar as sessões realizadas anteriormente.

## 4.4. Sessões

| Método HTTP | Endpoint | Descrição |
|---|---|---|
| POST | /api/sessoes | Registrar sessão realizada |
| GET | /api/sessoes/{id} | Consultar uma sessão |
| PUT | /api/sessoes/{sessaoId}/registros/{registroId} | Preencher ou corrigir uma série da sessão |

Todas as rotas exigem autenticação.

### POST /api/sessoes

**Entrada:** CriarSessaoDTO.

**Sucesso:** 201 Created.

**Resposta:** SessaoRespostaDTO.

### GET /api/sessoes/{id}

**Parâmetro:** ID da sessão.

**Sucesso:** 200 OK.

**Resposta:** SessaoRespostaDTO.

### PUT /api/sessoes/{sessaoId}/registros/{registroId}

**Parâmetros:** ID da sessão e ID do registro da série.

**Entrada:** AtualizarRegistroSerieDTO.

**Sucesso:** 200 OK.

**Resposta:** RegistroSerieRespostaDTO atualizado.

A atualização permite preencher gradualmente uma sessão ou corrigir os valores registrados.

Não será necessário implementar exclusão de sessões no MVP, pois essa operação não é exigida pelo enunciado.

## 4.5. Consulta da maior carga

| Método HTTP | Endpoint | Descrição |
|---|---|---|
| GET | /api/exercicios/{id}/maior-carga | Consultar a maior carga registrada em um exercício |

### GET /api/exercicios/{id}/maior-carga

**Parâmetro:** ID do exercício.

**Sucesso:** 200 OK.

**Resposta:** MaiorCargaRespostaDTO.

Caso não existam registros, a API deverá retornar uma resposta informando que ainda não há dados para aquele exercício.

## 4.6. Histórico (extra)

| Método HTTP | Endpoint | Descrição |
|---|---|---|
| GET | /api/historico | Consultar histórico por período |

### GET /api/historico

**Parâmetros de consulta:**

| Parâmetro | Tipo | Descrição |
|---|---|---|
| dataInicio | DateTime | Data inicial do período |
| dataFim | DateTime | Data final do período |
| agrupamento | string | Semana ou mês |

**Sucesso:** 200 OK.

**Resposta:** Lista contendo os períodos, a quantidade de sessões e a maior carga registrada em cada período.

Essa rota pertence às funcionalidades extras e não é necessária para a primeira entrega do MVP.

---

# 5. Códigos HTTP

Os códigos HTTP indicam o resultado de cada requisição.

| Código | Significado | Quando utilizar |
|---|---|---|
| 200 OK | Requisição realizada com sucesso | Consultas, login e atualizações |
| 201 Created | Recurso criado com sucesso | Cadastro de usuária, exercício, treino e sessão |
| 204 No Content | Operação realizada sem conteúdo de resposta | Exclusões |
| 400 Bad Request | Dados inválidos | Campos obrigatórios ausentes, valores fora dos limites ou regras de entrada inválidas |
| 401 Unauthorized | Não autenticado | Token ausente, inválido ou credenciais incorretas |
| 404 Not Found | Recurso não encontrado | ID inexistente ou recurso que não pertence à usuária |
| 409 Conflict | Conflito com o estado atual | E-mail já cadastrado ou tentativa de excluir exercício utilizado em treino |
| 500 Internal Server Error | Erro interno inesperado | Falhas não previstas no processamento |

As respostas de erro devem apresentar mensagens claras, sem expor informações internas da aplicação.

---

# 6. Organização das camadas

A aplicação será organizada em três camadas principais: Controller, Service e Repository.

Cada camada terá uma responsabilidade específica.

## 6.1. Controllers

Os Controllers serão responsáveis por receber as requisições HTTP e devolver as respostas ao cliente.

Responsabilidades:

- Receber os dados enviados pelo cliente.
- Identificar o endpoint e o método HTTP utilizado.
- Validar os dados de entrada por meio dos DTOs e das validações definidas.
- Obter a identificação da usuária autenticada por meio do token.
- Chamar os métodos correspondentes da camada Service.
- Retornar os códigos HTTP e os dados da resposta.

Os Controllers não devem concentrar regras de negócio nem realizar diretamente operações no banco de dados.

Controllers previstos:

- AuthController;
- ExerciciosController;
- TreinosController;
- SessoesController;
- HistoricoController (extra).

## 6.2. Services

Os Services serão responsáveis por executar as regras de negócio da aplicação.

Responsabilidades:

- Verificar se o e-mail já está cadastrado.
- Realizar o processamento do cadastro e do login.
- Gerar e validar as condições necessárias para autenticação.
- Verificar se os exercícios pertencem à usuária.
- Impedir a exclusão de exercícios utilizados em treinos.
- Validar a composição dos treinos e suas séries.
- Verificar se as séries pertencem ao treino selecionado na sessão.
- Registrar e atualizar os dados das sessões.
- Calcular a maior carga registrada em cada exercício.
- Aplicar as regras de consulta do histórico, caso a funcionalidade extra seja implementada.

Services previstos:

- AuthService;
- ExercicioService;
- TreinoService;
- SessaoService;
- HistoricoService (extra).

## 6.3. Repositories

Os Repositories serão responsáveis pelo acesso e pela comunicação com o banco de dados.

Responsabilidades:

- Consultar registros armazenados.
- Inserir novos registros.
- Atualizar registros existentes.
- Excluir ou realizar a exclusão lógica de registros.
- Buscar informações relacionadas entre entidades.
- Executar consultas necessárias para obter os dados utilizados pelos Services.

Repositories previstos:

- UsuarioRepository;
- ExercicioRepository;
- TreinoRepository;
- SessaoRepository.

O Entity Framework Core será utilizado para realizar a comunicação com o SQLite.

---

# 7. Segurança e isolamento dos dados

Todas as rotas, exceto cadastro e login, deverão exigir um token de autenticação válido.

A identificação da usuária será obtida a partir das informações presentes no token.

O sistema deverá garantir que:

- Cada usuária acesse somente seus próprios exercícios.
- Cada usuária acesse somente seus próprios treinos.
- Cada usuária registre sessões apenas em seus próprios treinos.
- Uma usuária não consiga consultar ou alterar sessões pertencentes a outra.
- Nenhum endpoint permita definir livremente a identificação da usuária pelo corpo da requisição.

As senhas, chaves de assinatura do token e strings de conexão deverão ser armazenadas em configurações seguras ou variáveis de ambiente, sem serem expostas no repositório.

---

# 8. Decisões de implementação

Algumas decisões complementares foram definidas para orientar a implementação:

1. A data da sessão será registrada automaticamente pelo sistema no momento do cadastro.
2. O identificador da usuária será obtido pelo token, evitando que o cliente informe ou altere essa informação.
3. A ordem das séries será recebida no DTO e deverá ser única dentro do treino.
4. Uma sessão poderá ser registrada com séries ainda não preenchidas, permitindo completar os registros posteriormente.
5. A atualização de uma sessão será realizada por meio da atualização individual dos registros de suas séries.
6. A exclusão de um treino será lógica, preservando os dados das sessões anteriores. Para isso, a implementação deverá prever um campo de controle de exclusão, como `ativo`, na entidade Treino.
7. A exclusão de exercícios utilizados em treinos será bloqueada.
8. O histórico agrupado por semana ou mês será implementado somente após a conclusão do MVP.

---

# 9. Considerações finais

Este planejamento define a estrutura técnica inicial da API, servindo como referência para a implementação das entidades, DTOs, Controllers, Services, Repositories e endpoints.

As funcionalidades do MVP serão implementadas primeiro, respeitando as dependências entre cadastro, autenticação, exercícios, treinos, sessões e consulta da maior carga.

As funcionalidades extras poderão ser adicionadas posteriormente, sem comprometer o funcionamento do fluxo principal.