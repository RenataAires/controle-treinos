# Funcionalidades, Histórias de Usuário e Critérios de Aceitação

## 1. Funcionalidades do sistema

O sistema será uma API REST para controle de treinos de academia. As funcionalidades foram definidas com base no enunciado do projeto e nas necessidades identificadas durante a entrevista.

### 1.1. Cadastro e login

Permitir que a usuária crie uma conta e realize login para acessar as funcionalidades da API.

**Necessidade relacionada:** manter os dados dos treinos organizados em uma conta própria.

### 1.2. Gerenciamento de exercícios

Permitir que a usuária cadastre exercícios informando nome e grupo muscular, além de listar, alterar e excluir seus próprios exercícios.

**Necessidade relacionada:** ter um local organizado para cadastrar e consultar os exercícios utilizados nos treinos.

### 1.3. Gerenciamento de treinos

Permitir que a usuária crie treinos com nome, observações e séries. Cada série deverá estar associada a um exercício e possuir ordem, repetições alvo e carga sugerida. Também será possível listar, consultar, alterar e excluir treinos.

**Necessidade relacionada:** organizar os exercícios por treino e conseguir consultar quais exercícios devem ser realizados em cada dia.

### 1.4. Registro de sessões realizadas

Permitir que a usuária escolha um treino e registre a carga e as repetições que realmente realizou em cada série. O preenchimento poderá acontecer de uma vez ou gradualmente, série por série.

**Necessidade relacionada:** registrar o desempenho durante os treinos e consultar posteriormente as cargas utilizadas.

### 1.5. Consulta da maior carga por exercício

Permitir que a usuária consulte a maior carga já registrada para determinado exercício, juntamente com a data em que foi realizada.

**Necessidade relacionada:** identificar a maior carga utilizada e acompanhar se está conseguindo aumentar os pesos.

### 1.6. Consulta do histórico por período

Permitir que a usuária consulte os registros entre uma data inicial e uma data final, agrupando os resultados por semana ou mês. Cada período deverá apresentar a quantidade de sessões realizadas e a maior carga registrada.

**Necessidade relacionada:** visualizar os registros e acompanhar melhor a evolução ao longo do tempo.

---

## 2. Relação entre funcionalidades e necessidades da entrevista

| Necessidade identificada | Funcionalidade relacionada |
|---|---|
| Esquecer quais exercícios realizar em determinado dia | Gerenciamento de treinos |
| Precisar procurar anotações antigas para lembrar as cargas utilizadas | Registro de sessões realizadas |
| Ter dificuldade para visualizar os registros de maneira centralizada | Gerenciamento de treinos e registro de sessões |
| Já ter repetido uma carga por esquecer que havia utilizado uma maior | Consulta da maior carga por exercício |
| Desejar acompanhar o aumento das cargas | Consulta da maior carga e histórico por período |
| Querer cadastrar e personalizar os exercícios utilizados | Gerenciamento de exercícios |

---

## 3. Histórias de usuário

### HU01 — Cadastro

Como usuária, quero criar uma conta informando meu nome, e-mail e senha, para acessar minhas próprias informações.

### HU02 — Login

Como usuária cadastrada, quero realizar login com meu e-mail e senha, para receber um token e acessar as funcionalidades protegidas da API.

### HU03 — Cadastro de exercícios

Como usuária, quero cadastrar exercícios informando nome e grupo muscular, para utilizar esses exercícios na montagem dos meus treinos.

### HU04 — Consulta de exercícios

Como usuária, quero listar e consultar meus exercícios cadastrados, para visualizar os exercícios disponíveis.

### HU05 — Edição de exercícios

Como usuária, quero alterar os dados dos meus exercícios, para manter minhas informações atualizadas.

### HU06 — Exclusão de exercícios

Como usuária, quero excluir meus exercícios que não estão sendo utilizados em treinos, para remover aqueles que não preciso mais.

### HU07 — Criação de treinos

Como usuária, quero criar treinos com exercícios e suas respectivas séries, para organizar quais exercícios devo realizar em cada treino.

### HU08 — Consulta de treinos

Como usuária, quero listar e consultar meus treinos e suas séries, para visualizar os exercícios e as informações planejadas.

### HU09 — Edição de treinos

Como usuária, quero alterar meus treinos e suas séries, para atualizar meu planejamento quando necessário.

### HU10 — Exclusão de treinos

Como usuária, quero excluir treinos que não utilizo mais, para manter meu planejamento organizado.

### HU11 — Registro de sessões

Como usuária, quero registrar as cargas e repetições que realmente realizei em cada série de um treino, para manter um histórico do meu desempenho.

### HU12 — Consulta da maior carga

Como usuária, quero consultar a maior carga que já utilizei em determinado exercício, para identificar meu melhor resultado e acompanhar minha evolução.

### HU13 — Consulta do histórico

Como usuária, quero consultar minhas sessões realizadas em determinado período, agrupadas por semana ou mês, para visualizar a quantidade de treinos realizados e as maiores cargas registradas.

---

## 4. Critérios de aceitação

Os critérios abaixo definem as condições necessárias para considerar cada funcionalidade funcionando corretamente.

### HU01 — Cadastro

- Dado que a usuária informe nome, e-mail e senha válidos, quando solicitar o cadastro, então a conta deverá ser criada.
- Dado que o e-mail já esteja cadastrado, quando a usuária tentar utilizá-lo novamente, então o cadastro deverá ser recusado.
- Dado que a senha tenha menos de 8 caracteres, quando a usuária tentar se cadastrar, então o cadastro deverá ser recusado.
- A senha deverá ser armazenada somente como hash.

### HU02 — Login

- Dado que a usuária informe credenciais corretas, quando solicitar o login, então a API deverá devolver um token.
- Dado que as credenciais estejam incorretas, quando solicitar o login, então o acesso deverá ser negado sem informar qual dado está errado.

### HU03 — Cadastro de exercícios

- Dado que a usuária informe um nome entre 2 e 60 caracteres e um grupo muscular permitido, quando cadastrar o exercício, então ele deverá ser salvo.
- O grupo muscular deverá ser um dos seguintes: Peito, Costas, Pernas, Ombros, Braços, Abdômen ou Outro.
- Dados inválidos deverão impedir o cadastro.

### HU04 — Consulta de exercícios

- Dado que a usuária esteja autenticada, quando solicitar seus exercícios, então a API deverá retornar somente os exercícios pertencentes a ela.

### HU05 — Edição de exercícios

- Dado que o exercício pertença à usuária, quando ela solicitar uma alteração com dados válidos, então os dados deverão ser atualizados.
- A usuária não poderá alterar exercícios pertencentes a outra pessoa.

### HU06 — Exclusão de exercícios

- Dado que o exercício não esteja sendo utilizado em nenhum treino, quando a usuária solicitar sua exclusão, então ele deverá ser excluído.
- Dado que o exercício esteja sendo utilizado em algum treino, quando a usuária solicitar sua exclusão, então a operação deverá ser recusada.

### HU07 — Criação de treinos

- Dado que a usuária informe o nome do treino e pelo menos uma série válida, quando solicitar o cadastro, então o treino deverá ser criado.
- Cada série deverá possuir exercício, ordem, repetições alvo e carga sugerida.
- A ordem das séries deverá ser única dentro do mesmo treino.
- As repetições deverão estar entre 1 e 100.
- A carga sugerida não poderá ser negativa, mas poderá ser zero.

### HU08 — Consulta de treinos

- Dado que a usuária esteja autenticada, quando solicitar seus treinos, então a API deverá retornar somente os treinos pertencentes a ela.
- Ao consultar um treino específico, a API deverá apresentar suas respectivas séries.

### HU09 — Edição de treinos

- Dado que o treino pertença à usuária, quando ela solicitar uma alteração válida, então as informações do planejamento deverão ser atualizadas.
- Alterações no treino não poderão modificar os registros de sessões realizados anteriormente.

### HU10 — Exclusão de treinos

- Dado que o treino pertença à usuária, quando ela solicitar sua exclusão, então o planejamento deverá ser removido.
- Os registros de sessões realizados a partir desse treino deverão ser preservados.

### HU11 — Registro de sessões

- Dado que a usuária selecione um treino, quando registrar uma sessão, então deverá informar a carga e as repetições realmente realizadas em cada série.
- A sessão poderá ser preenchida de uma vez ou gradualmente, série por série.
- Deverá ser possível deixar séries sem preenchimento quando não forem realizadas.
- Somente séries pertencentes ao treino selecionado poderão ser registradas.
- A carga deverá ser maior ou igual a zero.
- As repetições deverão estar entre 1 e 100.
- Séries não preenchidas não deverão ser consideradas no cálculo da maior carga.

### HU12 — Consulta da maior carga

- Dado que existam registros de sessões para o exercício, quando a usuária consultar sua maior carga, então a API deverá retornar a maior carga real registrada e a data correspondente.
- Cargas sugeridas nos treinos não deverão ser consideradas.
- Séries não preenchidas deverão ser ignoradas.
- Caso não exista registro para o exercício, a API deverá informar que ainda não há registros, em vez de retornar 0 kg.

### HU13 — Consulta do histórico

- Dado que a usuária informe uma data inicial e uma data final, quando consultar o histórico, então a API deverá retornar os registros daquele período.
- A usuária deverá poder escolher o agrupamento por semana ou mês.
- A semana deverá começar na segunda-feira.
- O mês deverá considerar o primeiro e o último dia.
- Cada agrupamento deverá apresentar a quantidade de sessões realizadas e a maior carga registrada naquele período.
- Séries não preenchidas não deverão ser consideradas nos cálculos.

---

## 5. Ações, dados e regras de negócio

| Funcionalidade | Ações | Dados necessários | Regras de negócio |
|---|---|---|---|
| Cadastro | Cadastrar conta | Nome, e-mail e senha | E-mail único; senha com pelo menos 8 caracteres e armazenada como hash. |
| Login | Entrar na conta | E-mail e senha | Credenciais corretas geram token; incorretas negam o acesso. |
| Exercícios | Cadastrar, listar, consultar, editar e excluir | Nome e grupo muscular | Nome entre 2 e 60 caracteres; grupo muscular deve pertencer à lista permitida; não excluir exercício utilizado em treino. |
| Treinos | Criar, listar, consultar, editar e excluir | Nome, observações e séries com exercício, ordem, repetições alvo e carga sugerida | Pelo menos uma série; ordem única dentro do treino; repetições entre 1 e 100; carga maior ou igual a zero. |
| Sessões | Registrar e consultar sessões | Treino escolhido, carga real e repetições realizadas por série | Somente séries do treino escolhido; permitir preenchimento gradual e séries não preenchidas. |
| Maior carga | Consultar maior carga de um exercício | Exercício escolhido | Considerar somente cargas reais registradas em sessões e informar a data correspondente. |
| Histórico | Consultar registros por período | Data inicial, data final e agrupamento semanal ou mensal | Semana começa na segunda-feira; mês vai do primeiro ao último dia; apresentar quantidade de sessões e maior carga. |

## 6. Regras gerais

Além das regras específicas de cada funcionalidade:

- Cada usuária poderá acessar somente seus próprios dados.
- As cargas registradas nunca poderão ser negativas.
- Carga zero será permitida.
- As repetições deverão estar entre 1 e 100.
- A maior carga deverá ser calculada somente a partir de sessões realizadas.
- Alterações no planejamento não deverão modificar sessões anteriores.
- Séries não preenchidas deverão ser ignoradas nos cálculos.
- Exercícios utilizados em treinos não poderão ser excluídos.

---

**Observação sobre o escopo:** o histórico por período é uma funcionalidade extra, conforme a sugestão de MVP do enunciado. As demais funcionalidades principais compõem o fluxo do MVP. A implementação de histórico de evolução da carga ao longo do tempo e volume semanal por grupo muscular não foi incluída, pois são extras adicionais mencionados no enunciado, mas não fazem parte das funcionalidades escolhidas para esta documentação.