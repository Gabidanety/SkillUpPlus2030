using SkillUpPlus2030.Models;

namespace SkillUpPlus2030.Services;

public static class CourseCatalog
{
    public static List<string> Categories { get; } = new()
    {
        "Todas",
        "Inteligência Artificial",
        "Tecnologia",
        "Sustentabilidade",
        "Gestão e Soft Skills"
    };

    public static List<Course> All { get; } = new()
    {
        new Course
        {
            Id = 1,
            Title = "Fundamentos de Inteligência Artificial",
            Category = "Inteligência Artificial",
            Description = "Entenda conceitos de IA, prompts eficazes, modelos generativos e aplicações éticas no trabalho.",
            Level = "Iniciante",
            DurationHours = 4,
            Icon = "🤖",
            Accent = "#6558D3",
            OdsTag = "ODS 4, 8 e 9",
            Lessons = "O que é Inteligência Artificial|Engenharia de Prompts na prática|IA Generativa no dia a dia|Uso ético e responsável"
        },
        new Course
        {
            Id = 2,
            Title = "Automação Inteligente no Trabalho",
            Category = "Inteligência Artificial",
            Description = "Automatize tarefas repetitivas com ferramentas digitais inteligentes e ganhe produtividade.",
            Level = "Intermediário",
            DurationHours = 5,
            Icon = "⚡",
            Accent = "#5548C8",
            OdsTag = "ODS 8 e 9",
            Lessons = "Mapeamento de processos|Fluxos automatizados|Assistentes virtuais|Projeto prático"
        },
        new Course
        {
            Id = 3,
            Title = "Introdução à Lógica e Programação",
            Category = "Tecnologia",
            Description = "Aprenda lógica, algoritmos e os primeiros passos para construir aplicativos e soluções digitais.",
            Level = "Iniciante",
            DurationHours = 6,
            Icon = "💻",
            Accent = "#3485E5",
            OdsTag = "ODS 4 e 10",
            Lessons = "Pensamento computacional|Variáveis e tipos de dados|Estruturas de decisão|Laços de repetição"
        },
        new Course
        {
            Id = 4,
            Title = "Inclusão Digital e Segurança Online",
            Category = "Tecnologia",
            Description = "Domine ferramentas digitais essenciais e proteja suas contas, senhas e dados pessoais.",
            Level = "Iniciante",
            DurationHours = 3,
            Icon = "🔐",
            Accent = "#2B7A78",
            OdsTag = "ODS 4 e 10",
            Lessons = "Cidadania e inclusão digital|Senhas fortes e 2FA|Identificação de golpes|Privacidade de dados"
        },
        new Course
        {
            Id = 5,
            Title = "Sustentabilidade e Empregos Verdes",
            Category = "Sustentabilidade",
            Description = "Práticas ESG, economia circular e responsabilidade socioambiental nas organizações.",
            Level = "Iniciante",
            DurationHours = 3,
            Icon = "🌱",
            Accent = "#3C9B66",
            OdsTag = "ODS 8, 9 e 10",
            Lessons = "Agenda 2030 e ODS da ONU|Economia circular|Consumo consciente no trabalho|Plano de impacto"
        },
        new Course
        {
            Id = 6,
            Title = "Comunicação Assertiva e Colaboração",
            Category = "Gestão e Soft Skills",
            Description = "Desenvolva escuta ativa, trabalho em equipe híbrida e comunicação profissional clara.",
            Level = "Iniciante",
            DurationHours = 3,
            Icon = "🤝",
            Accent = "#E58B42",
            OdsTag = "ODS 8 e 10",
            Lessons = "Escuta ativa e empatia|Comunicação não violenta|Feedback construtivo|Trabalho em equipe"
        },
        new Course
        {
            Id = 7,
            Title = "Gestão do Tempo e Produtividade Ágil",
            Category = "Gestão e Soft Skills",
            Description = "Organize prioridades, metas semanais e ferramentas ágeis para equilibrar estudos e carreira.",
            Level = "Intermediário",
            DurationHours = 4,
            Icon = "⏰",
            Accent = "#D65A87",
            OdsTag = "ODS 4 e 8",
            Lessons = "Matriz de prioridades|Método Kanban pessoal|Foco sem distrações|Revisão e melhoria contínua"
        }
    };

    public static Course? GetById(int id) => All.FirstOrDefault(c => c.Id == id);
}
