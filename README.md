
✅ TO_DO - Estudo de Programação Orientada a Objetos (POO) em C#
📖 Sobre o Projeto
Este projeto foi desenvolvido com o objetivo de praticar e consolidar os conceitos fundamentais da Programação Orientada a Objetos (POO) utilizando C# e .NET.
A aplicação simula um sistema simples de gerenciamento de tarefas (To-Do List), permitindo a criação de diferentes tipos de tarefas e a visualização de suas informações através do terminal.
Mais importante do que a funcionalidade em si, o foco do projeto foi aplicar os principais conceitos da orientação a objetos de forma prática e organizada.


🎯 Objetivo do Projeto
Durante o aprendizado de uma nova linguagem, é comum criar aplicações que apenas funcionam.
Neste projeto, o objetivo foi dar um passo além, aplicando conceitos utilizados no desenvolvimento profissional, como:

- Organização em camadas;
- Separação de responsabilidades;
- Modelagem de objetos;
- Herança;
- Polimorfismo;
- Encapsulamento;
- Abstração.


🏗 Estrutura do Projeto
TO_DO
│
├── Enums
│   └── TodoStatus.cs
│
├── Models
│   ├── TodoTask.cs
│   ├── WorkTask.cs
│   └── PersonalTask.cs
│
├── Presentation
│   └── TaskViewer.cs
│
└── Program.cs
Enums
Responsáveis por representar informações com valores pré-definidos.
Exemplo:
TodoStatus
Representa os possíveis estados de uma tarefa:

- Pending
- InProgress
- Completed


Models
Contém as entidades do sistema.

- TodoTask
- WorkTask
- PersonalTask


Presentation
Responsável pela exibição das informações no console.
A classe TaskViewer recebe uma tarefa e apresenta seus dados ao usuário.


Program
Ponto de entrada da aplicação.
Responsável por criar os objetos e iniciar a execução do programa.


🧠 Aplicação dos 4 Pilares da POO
1️⃣ Encapsulamento
O encapsulamento foi utilizado para proteger os dados internos das tarefas.
Exemplo:
public string Title { get; private set; }
Dessa forma:
✅ O valor pode ser lido.
❌ Não pode ser alterado livremente por qualquer classe.
As alterações acontecem através dos métodos da própria entidade, respeitando as regras de negócio.


2️⃣ Abstração
A abstração foi aplicada através da classe:
public abstract class TodoTask
A classe TodoTask representa o conceito genérico de uma tarefa.
Ela contém atributos e comportamentos em comum para todos os tipos de tarefas.
Por ser abstrata, não permite a criação de instâncias diretamente:
new TodoTask(...)
Em vez disso, apenas suas especializações podem ser criadas:
new WorkTask(...)
new PersonalTask(...)


3️⃣ Herança
A herança foi utilizada para reutilizar comportamentos da classe base.
public class WorkTask : TodoTask
public class PersonalTask : TodoTask
As classes filhas herdam:

- ID
- Title
- Description
- Status
- Start()
- Complete()
Sem necessidade de duplicar código.


4️⃣ Polimorfismo
O polimorfismo foi implementado utilizando:
virtual
e
override
Na classe base:
public virtual void ShowTaskType()
Nas classes filhas:
public override void ShowTaskType()
public override void ShowTaskType()
O mesmo método pode apresentar comportamentos diferentes dependendo do objeto utilizado.
Exemplo:
workTask.ShowTaskType();
Resultado:
Work Task


personalTask.ShowTaskType();
Resultado:
Personal Task


🚀 Conceitos Praticados
Durante o desenvolvimento deste projeto foram praticados:

- Classes
- Objetos
- Construtores
- Métodos
- Propriedades
- Enum
- Encapsulamento
- Abstração
- Herança
- Polimorfismo
- Separação de Responsabilidades
- Organização em Camadas


📚 Tecnologias Utilizadas

- C#
- .NET
- Visual Studio 2022


🎓 Considerações Finais
Este projeto foi desenvolvido como exercício prático de aprendizado em Programação Orientada a Objetos.
Apesar de simples, ele demonstra os principais fundamentos da POO em um cenário real, servindo como base para futuros estudos envolvendo APIs, bancos de dados, interfaces gráficas e arquiteturas mais avançadas.



▶️ Como Executar o Projeto
1. Clonar o Repositório
Abra o terminal e execute:
git clone https://github.com/SEU-USUARIO/todo-list-csharp-oop.git
Entre na pasta do projeto:
cd todo-list-csharp-oop


2. Abrir o Projeto
Existem duas formas:
Opção 1 - Visual Studio (Recomendado)

1. Abra o Visual Studio.
2. Clique em Open a project or solution.
3. Navegue até a pasta clonada.
4. Abra o arquivo:
TO_DO.sln

1. Aguarde o Visual Studio carregar a solução.


Opção 2 - Visual Studio Code

1. Abra o VS Code.
2. Clique em File → Open Folder.
3. Selecione a pasta do projeto.


3. Restaurar Dependências
Caso seja necessário, execute:
dotnet restore
Este comando baixa e prepara as dependências do projeto.


4. Executar a Aplicação
Pelo Visual Studio
Clique no botão verde ▶ Start localizado na barra superior.
Ou utilize o atalho:
Ctrl + F5


Pelo Terminal
Dentro da pasta do projeto execute:
dotnet run


5. Resultado Esperado
Ao executar a aplicação, o sistema criará tarefas de exemplo e exibirá informações semelhantes a:
Work Task

ID: 1
Title: Create Report
Description: Prepare monthly report
Status: Pending

Personal Task

ID: 2
Title: Go Gym
Description: Workout
Status: Pending
A saída pode variar conforme as tarefas cadastradas no código.


📋 Pré-requisitos
Antes de executar o projeto, certifique-se de possuir:

- .NET SDK instalado
- Visual Studio 2022 (opcional, mas recomendado)
Para verificar a instalação do .NET:
dotnet --version
Se uma versão for exibida no terminal, o ambiente está pronto para executar o projeto.

