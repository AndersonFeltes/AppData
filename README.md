# Manipulação de Datas em C#

Este projeto é um exemplo simples em **C#** para demonstrar como trabalhar com **datas, horas e fusos horários** utilizando a estrutura `DateTime`, `TimeSpan` e funcionalidades de **Globalização**.

---

## 📂 Estrutura do Projeto

- **Program.cs**  
  Arquivo principal que executa os exemplos de manipulação de datas.

- **DataEdit.cs**  
  Demonstra como **adicionar dias, meses e anos** a uma data e como **comparar datas**.

- **Globalization.cs**  
  Mostra como trabalhar com diferentes **culturas/idiomas**, **fuso horário universal (UTC)** e como **converter entre timezones**.

- **FractionOfSeconds.cs**  
  Exemplos de uso da estrutura `TimeSpan`, incluindo criação de intervalos de tempo em diferentes formatos e operações com intervalos.

- **DaysInMonth.cs**  
  Verifica **quantos dias há em um mês específico**, se uma data está em **horário de verão**, e se o dia atual é final de semana.

---

## 🚀 Funcionalidades Demonstradas

- Exibição da data/hora atual em diferentes formatos.  
- Manipulação de datas (adição de dias, meses e anos).  
- Comparação de datas.  
- Formatação de data/hora de acordo com culturas (`pt-BR`, `pt-PT`, `en-US`, `de-DE`).  
- Uso de `DateTime.UtcNow` para cenários globais.  
- Conversão de horários para fusos horários específicos (exemplo: **Auckland/Nova Zelândia**).  
- Listagem de todos os timezones disponíveis no sistema.  
- Criação e manipulação de intervalos de tempo (`TimeSpan`).  
- Verificação de número de dias em um mês específico.  
- Identificação se o dia atual é final de semana.  
- Detecção de horário de verão.  

---

## 🛠️ Como Executar

1. Clone o repositório ou copie os arquivos para seu ambiente local.
2. Compile e execute o projeto com o **.NET SDK** instalado:
   ```bash
   dotnet run

Observe a saída no console com os exemplos de manipulação de datas.

Observações

- O projeto é apenas educacional, com foco em exemplos práticos de manipulação de datas em C#.
- Utiliza recursos comuns e úteis no dia a dia de aplicações que dependem de data, hora e timezone.