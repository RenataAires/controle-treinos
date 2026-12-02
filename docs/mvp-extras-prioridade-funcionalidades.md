# Definição do MVP, extras e prioridade das funcionalidades

## 1. Objetivo

Definir o conjunto mínimo de funcionalidades necessário para entregar valor à usuária, permitindo que ela organize seus treinos, registre as sessões realizadas e acompanhe seu desempenho por meio da consulta da maior carga utilizada em cada exercício.

O MVP deve oferecer um fluxo completo, desde o cadastro da usuária até a consulta da maior carga registrada.

## 2. Funcionalidades do MVP

As seguintes funcionalidades farão parte da primeira versão do sistema:

| ID | Funcionalidade | Descrição |
|---|---|---|
| MVP01 | Cadastro de usuária | Permitir que a usuária crie uma conta informando nome, e-mail e senha. |
| MVP02 | Login | Permitir que a usuária acesse sua conta utilizando e-mail e senha, recebendo um token de autenticação. |
| MVP03 | Gerenciamento de exercícios | Permitir cadastrar, listar, editar e excluir exercícios próprios, informando nome e grupo muscular. |
| MVP04 | Gerenciamento de treinos | Permitir criar, listar, editar e excluir treinos, adicionando exercícios e suas respectivas séries, repetições e cargas sugeridas. |
| MVP05 | Registro de sessões realizadas | Permitir registrar a execução de um treino, informando a carga utilizada e a quantidade de repetições realizadas em cada série. |
| MVP06 | Consulta da maior carga | Permitir consultar a maior carga que a usuária já utilizou em determinado exercício, considerando os registros das sessões realizadas. |

### 2.1. Justificativa do MVP

Essas funcionalidades foram escolhidas porque atendem às principais necessidades identificadas durante a entrevista e permitem que a usuária utilize o sistema para organizar e acompanhar seus treinos.

- **Cadastro e login:** permitem identificar a usuária e garantir que cada pessoa tenha acesso somente aos próprios dados.
- **Gerenciamento de exercícios:** permite cadastrar e manter os exercícios que serão utilizados na composição dos treinos.
- **Gerenciamento de treinos:** possibilita organizar os exercícios e suas séries, evitando que a usuária precise lembrar sozinha quais exercícios deve realizar em cada treino.
- **Registro de sessões realizadas:** permite armazenar as cargas e repetições realmente executadas, evitando depender de anotações espalhadas para consultar informações anteriores.
- **Consulta da maior carga:** permite identificar a maior carga já utilizada em cada exercício, facilitando a percepção da evolução e evitando repetir cargas menores por esquecimento.

O conjunto dessas funcionalidades entrega o fluxo principal do sistema: a usuária cria sua conta, cadastra exercícios, organiza seus treinos, registra o que realizou e consulta seu desempenho.

## 3. Funcionalidades extras

As seguintes funcionalidades não serão prioridade para a primeira versão, mas poderão ser implementadas posteriormente.

| ID | Funcionalidade | Descrição |
|---|---|---|
| EXT01 | Histórico agrupado por semana ou mês | Permitir consultar as sessões realizadas em determinado período, agrupando os resultados por semana ou mês. Cada período apresentará a quantidade de sessões e a maior carga registrada. |
| EXT02 | Histórico de evolução da carga | Permitir acompanhar as alterações das cargas utilizadas em um exercício ao longo do tempo. |
| EXT03 | Volume semanal por grupo muscular | Permitir consultar o volume de treino realizado semanalmente, organizado por grupo muscular. |

### 3.1. Justificativa dos extras

Essas funcionalidades ampliam as possibilidades de acompanhamento do desempenho, mas não são indispensáveis para o funcionamento do fluxo principal.

- **Histórico agrupado por semana ou mês:** facilita a visualização da frequência dos treinos e das maiores cargas registradas em cada período.
- **Histórico de evolução da carga:** permite observar como as cargas utilizadas em um exercício mudaram ao longo do tempo.
- **Volume semanal por grupo muscular:** oferece uma visão mais detalhada da distribuição dos treinos entre os grupos musculares.

A consulta da maior carga já estará disponível no MVP. O histórico de evolução será um recurso adicional, pois permitirá visualizar diferentes registros ao longo do tempo, e não apenas o maior valor alcançado.

## 4. Priorização das funcionalidades

A prioridade foi definida considerando a importância de cada funcionalidade para o funcionamento do sistema e suas dependências.

| Ordem | Funcionalidade | Prioridade | Dependência |
|---|---|---|---|
| 1 | Cadastro de usuária | Alta | Nenhuma |
| 2 | Login | Alta | Cadastro de usuária |
| 3 | Gerenciamento de exercícios | Alta | Cadastro e autenticação |
| 4 | Gerenciamento de treinos | Alta | Gerenciamento de exercícios |
| 5 | Registro de sessões realizadas | Alta | Gerenciamento de treinos |
| 6 | Consulta da maior carga | Alta | Registro de sessões realizadas |
| 7 | Histórico agrupado por semana ou mês | Baixa | Registro de sessões realizadas |
| 8 | Histórico de evolução da carga | Baixa | Registro de sessões realizadas |
| 9 | Volume semanal por grupo muscular | Baixa | Registro de sessões realizadas e associação dos exercícios aos grupos musculares |

### 4.1. Ordem de implementação

A implementação seguirá uma sequência que respeita as dependências entre as funcionalidades:

1. Implementar o cadastro e o login, estabelecendo a identificação e a autenticação das usuárias.
2. Implementar o gerenciamento de exercícios, permitindo cadastrar os exercícios que serão utilizados nos treinos.
3. Implementar o gerenciamento de treinos, utilizando os exercícios cadastrados para organizar suas séries.
4. Implementar o registro de sessões realizadas, permitindo armazenar os dados da execução de cada série.
5. Implementar a consulta da maior carga, utilizando os registros das sessões para identificar o maior valor alcançado.
6. Após concluir o MVP, avaliar e implementar as funcionalidades extras.

## 5. Escopo definido

### Incluído no MVP

- Cadastro e autenticação de usuárias.
- Gerenciamento dos próprios exercícios.
- Criação, consulta, edição e exclusão de treinos.
- Organização dos exercícios em séries, com repetições alvo e carga sugerida.
- Registro das sessões realizadas, incluindo carga e repetições efetivamente executadas.
- Consulta da maior carga registrada por exercício.

### Fora do MVP

- Histórico de sessões agrupado por semana ou mês.
- Histórico detalhado de evolução da carga ao longo do tempo.
- Consulta do volume semanal por grupo muscular.

Essas funcionalidades poderão ser desenvolvidas em versões futuras, após a conclusão e validação do fluxo principal.

## 6. Considerações

O MVP foi definido priorizando as necessidades mais importantes identificadas na entrevista e o fluxo principal estabelecido pelo enunciado.

A primeira versão deverá permitir que a usuária organize seus treinos e registre suas execuções, oferecendo uma forma simples de consultar a maior carga já utilizada em cada exercício.

As funcionalidades extras ampliarão a capacidade de análise e acompanhamento, mas não serão necessárias para entregar o valor inicial do sistema.