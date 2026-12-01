using System;

namespace Ruan_Silva_PB_TP1.AgendaVidaPet;

public class Program {
    public static void Main() {
        bool executando = true;

        do {
            ExibirMenu();
            string entradaOpcao = Console.ReadLine();

            if (!int.TryParse(entradaOpcao, out int opcao)) {
                Console.WriteLine("Opção inválida. Digite um número inteiro entre 1 e 6.");
                continue;
            }

            switch (opcao) {
                case 1:
                    ExecutarValidacaoHorarioComercial();
                    break;
                case 2:
                    ExecutarVerificacaoConflitoVeterinario();
                    break;
                case 3:
                    ExecutarVerificacaoDataPassada();
                    break;
                case 4:
                    ExecutarVerificacaoCancelamento();
                    break;
                case 5:
                    ExecutarVerificacaoRegistroRealizacao();
                    break;
                case 6:
                    executando = false;
                    Console.WriteLine("Encerrando o esboço da agenda da VidaPet.");
                    break;
                default:
                    Console.WriteLine("Opção inválida. Escolha entre 1 e 6.");
                    break;
            }
        } while (executando);
    }

    public static void ExibirMenu() {
        Console.WriteLine();
        Console.WriteLine("Esboço da agenda da VidaPet:");
        Console.WriteLine("1 - Validar horário de consulta");
        Console.WriteLine("2 - Verificar conflito de horário do veterinário");
        Console.WriteLine("3 - Verificar se a data já passou");
        Console.WriteLine("4 - Verificar se a consulta pode ser cancelada");
        Console.WriteLine("5 - Verificar se a consulta pode ser registrada como realizada");
        Console.WriteLine("6 - Sair");
        Console.Write("Escolha uma opção: ");
    }

    public static bool LerInteiroEntre(string mensagem, int minimo, int maximo, out int valor) {
        Console.Write(mensagem);
        string entrada = Console.ReadLine();

        if (!int.TryParse(entrada, out valor) || valor < minimo || valor > maximo) {
            Console.WriteLine($"Entrada inválida. Informe um número inteiro entre {minimo} e {maximo}.");
            return false;
        }

        return true;
    }

    public static void ExecutarValidacaoHorarioComercial() {
        if (!LerInteiroEntre("Informe o dia da semana da consulta (1 a 5 = segunda a sexta, 6 = sábado, 7 = domingo): ", 1, 7, out int diaSemana)) {
            return;
        }

        if (!LerInteiroEntre("Informe a hora de início da consulta (0 a 23): ", 0, 23, out int hora)) {
            return;
        }

        if (!LerInteiroEntre("Informe o minuto de início da consulta (0 a 59): ", 0, 59, out int minuto)) {
            return;
        }

        int duracaoConsultaMinutos = 30;
        int minutosAberturaClinica = 8 * 60;
        int minutosFechamentoClinica = 18 * 60;
        int minutosDesdeMeiaNoite = hora * 60 + minuto;

        // RN01: consultas de 30 min só podem começar de segunda a sexta, entre 8h e 18h
        bool diaUtil = diaSemana >= 1 && diaSemana <= 5;
        bool dentroDoHorario = minutosDesdeMeiaNoite >= minutosAberturaClinica
            && minutosDesdeMeiaNoite + duracaoConsultaMinutos <= minutosFechamentoClinica;

        if (diaUtil && dentroDoHorario) {
            Console.WriteLine("Horário válido para agendamento.");
        } else if (!diaUtil) {
            Console.WriteLine("Horário inválido. Consultas só podem ser marcadas de segunda a sexta-feira.");
        } else {
            Console.WriteLine("Horário inválido. Consultas só podem ser marcadas entre 8h e 18h, com 30 minutos de duração.");
        }
    }

    public static void ExecutarVerificacaoConflitoVeterinario() {
        if (!LerInteiroEntre("Informe a hora da consulta já agendada do veterinário (0 a 23): ", 0, 23, out int horaExistente)) {
            return;
        }

        if (!LerInteiroEntre("Informe o minuto da consulta já agendada do veterinário (0 a 59): ", 0, 59, out int minutoExistente)) {
            return;
        }

        if (!LerInteiroEntre("Informe a hora da nova consulta para o mesmo veterinário (0 a 23): ", 0, 23, out int horaNova)) {
            return;
        }

        if (!LerInteiroEntre("Informe o minuto da nova consulta para o mesmo veterinário (0 a 59): ", 0, 59, out int minutoNova)) {
            return;
        }

        // RN02: um veterinário não pode ter duas consultas no mesmo horário
        bool mesmoHorario = horaExistente == horaNova && minutoExistente == minutoNova;

        if (mesmoHorario) {
            Console.WriteLine("Conflito: o veterinário já possui consulta agendada nesse horário.");
        } else {
            Console.WriteLine("Sem conflito: o veterinário está livre nesse horário.");
        }
    }

    public static void ExecutarVerificacaoDataPassada() {
        if (!LerInteiroEntre("Informe o ano da consulta desejada: ", 1, 9999, out int ano)) {
            return;
        }

        if (!LerInteiroEntre("Informe o mês da consulta desejada (1 a 12): ", 1, 12, out int mes)) {
            return;
        }

        if (!LerInteiroEntre("Informe o dia da consulta desejada (1 a 31): ", 1, 31, out int dia)) {
            return;
        }

        int anoAtual = DateTime.Today.Year;
        int mesAtual = DateTime.Today.Month;
        int diaAtual = DateTime.Today.Day;

        int dataInformada = ano * 10000 + mes * 100 + dia;
        int dataAtual = anoAtual * 10000 + mesAtual * 100 + diaAtual;

        // RN03: não é possível agendar consultas em datas que já passaram
        if (dataInformada < dataAtual) {
            Console.WriteLine("Data inválida. Essa data já passou e não pode ser usada para um novo agendamento.");
        } else {
            Console.WriteLine("Data válida. A data informada ainda não passou.");
        }
    }

    public static void ExecutarVerificacaoCancelamento() {
        Console.Write("Informe a situação atual da consulta (agendada, realizada ou cancelada): ");
        string situacaoAtual = Console.ReadLine();

        // RN04: uma consulta só pode ser cancelada enquanto estiver agendada
        if (situacaoAtual == "agendada") {
            Console.WriteLine("Cancelamento permitido. A consulta será marcada como cancelada.");
        } else {
            Console.WriteLine("Cancelamento não permitido. Só é possível cancelar consultas com situação agendada.");
        }
    }

    public static void ExecutarVerificacaoRegistroRealizacao() {
        Console.Write("Informe a situação atual da consulta (agendada, realizada ou cancelada): ");
        string situacaoAtual = Console.ReadLine();

        Console.Write("Informe o nome do veterinário responsável pela consulta: ");
        string veterinarioDaConsulta = Console.ReadLine();

        Console.Write("Informe o nome do veterinário que está tentando registrar o atendimento: ");
        string veterinarioSolicitante = Console.ReadLine();

        bool situacaoPermiteRegistro = situacaoAtual == "agendada";
        bool veterinarioCorreto = veterinarioDaConsulta == veterinarioSolicitante;

        // RN05: só o veterinário responsável pode registrar a consulta agendada como realizada
        if (situacaoPermiteRegistro && veterinarioCorreto) {
            Console.WriteLine("Registro permitido. A consulta será marcada como realizada.");
        } else if (!situacaoPermiteRegistro) {
            Console.WriteLine("Registro não permitido. Só é possível registrar como realizada uma consulta com situação agendada.");
        } else {
            Console.WriteLine("Registro não permitido. Apenas o veterinário responsável pela consulta pode registrá-la como realizada.");
        }
    }
}
