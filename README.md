# SkillUpPlus 2030+ | A3 PDM I (Fatec Zona Leste)

Aplicativo móvel Sobre o tema **O Futuro do Trabalho e a Requalificação Digital**, alinhado aos **ODS 4, 8, 9 e 10 da ONU**.

## Requisitos Atendidos
- **Navegação Híbrida (`AppShell`)**:
  - **Bottom Tabs (Abas Inferiores)**: Início, Cursos e Progresso.
  - **Drawer (Menu Lateral)**: Acesso rápido a Início, Cursos, Progresso, Autoavaliação, Meu Perfil e Sair.
  - **Stack (Pilha)**: Cadastro de usuário e tela de detalhes/inscrição/etapas dos cursos.
- **Dashboard (`HomePage`)**: Boas-vindas personalizadas, cursos em andamento, progresso geral e recomendações por interesse.
- **Cursos e Trilhas (`CoursesPage` e `CourseDetailPage`)**: Trilhas de *Inteligência Artificial*, *Tecnologia*, *Sustentabilidade* e *Gestão e Soft Skills*, com busca, filtro, inscrição e avanço/conclusão.
- **Avaliação e Progresso (`AssessmentPage` e `ProgressPage`)**: Formulário validado de autoavaliação profissional, linha do tempo visual de aprendizado, percentual geral e histórico.
- **Persistência Local (`AppDataService`)**: Cadastro, login com validação de campos e armazenamento local em JSON (`FileSystem.AppDataDirectory`) sem necessidade de banco de dados externo.
- **Arquitetura POO**: Separação em pastas `Models`, `Services` e `Views`.

## Como Executar no Visual Studio 2026
1. Extraia o arquivo `SkillUpPlus2030_Corrigido.zip`.
2. Abra `SkillUpPlus2030.sln` no Visual Studio 2026.
3. Aguarde a restauração automática dos pacotes NuGet.
4. Selecione o emulador Android ou `Windows Machine` e pressione **F5**.
