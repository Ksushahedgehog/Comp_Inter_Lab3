using System;
using System.Collections.ObjectModel;
using System.IO;
using System.Linq;
using System.Text.Json;
using System.Windows;
using Comp_Inter_Lab3.Lexer;
using Comp_Inter_Lab3.Logic;
using Comp_Inter_Lab3.Models;
using Microsoft.Win32;

namespace Comp_Inter_Lab3;

public partial class MainWindow : Window
{
    // ----------- ДКА (ЛР1) -----------
    private readonly ObservableCollection<TransitionRow> _transitionRows = new();
    private readonly ObservableCollection<Configuration> _configs = new();
    private DfaSimulator? _sim;

    // ----------- Лексер (ЛР2) -----------
    private readonly LexerEngine _lexer = new();
    private readonly ObservableCollection<Token> _tokens = new();

    // ----------- Арифметические выражения / дерево (ЛР3) -----------
    private readonly ExpressionParser _expressionParser = new();
    private readonly ExpressionTreeConverter _treeConverter = new();
    private readonly PolishTreeBuilder _polishTreeBuilder = new();

    public MainWindow()
    {
        InitializeComponent();

        // ЛР1
        TransitionsGrid.ItemsSource = _transitionRows;
        ConfigGrid.ItemsSource = _configs;

        // ЛР2
        TokensGrid.ItemsSource = _tokens;

        UpdateStatusUI("Не запущено");
    }

    // =======================
    // КНОПКИ ДКА (ЛР1)
    // =======================

    private void GenerateTable_Click(object sender, RoutedEventArgs e)
    {
        _transitionRows.Clear();

        var states = ParseCsv(StatesBox.Text);
        var alphabet = (AlphabetBox.Text ?? "").Distinct().ToArray();

        if (states.Length == 0)
        {
            MessageBox.Show("Введите состояния в поле (например: q0,q1,q2).");
            return;
        }

        if (alphabet.Length == 0)
        {
            MessageBox.Show("Введите алфавит (например: ab01).");
            return;
        }

        foreach (var st in states)
        {
            foreach (var c in alphabet)
            {
                _transitionRows.Add(new TransitionRow
                {
                    State = st,
                    Symbol = c.ToString(),
                    Next = ""
                });
            }
        }
    }

    private void Validate_Click(object sender, RoutedEventArgs e)
    {
        try
        {
            var cfg = BuildConfigFromUI();
            var errors = ValidateConfig(cfg);

            if (errors.Length == 0)
                MessageBox.Show("ДКА выглядит корректно ✅");
            else
                MessageBox.Show("Найдены проблемы:\n\n- " + string.Join("\n- ", errors));
        }
        catch (Exception ex)
        {
            MessageBox.Show("Ошибка: " + ex.Message);
        }
    }

    private void LoadJson_Click(object sender, RoutedEventArgs e)
    {
        var dlg = new OpenFileDialog
        {
            Filter = "JSON files (*.json)|*.json|All files (*.*)|*.*"
        };

        if (dlg.ShowDialog() != true) return;

        try
        {
            var json = File.ReadAllText(dlg.FileName);
            var cfg = JsonSerializer.Deserialize<DfaConfig>(json, new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            });

            if (cfg == null)
                throw new Exception("Не удалось прочитать файл.");

            AlphabetBox.Text = cfg.Alphabet;
            StartStateBox.Text = cfg.StartState;
            AcceptBox.Text = string.Join(",", cfg.AcceptStates);
            StatesBox.Text = string.Join(",", cfg.States);

            _transitionRows.Clear();
            foreach (var t in cfg.Transitions)
            {
                _transitionRows.Add(new TransitionRow
                {
                    State = t.From,
                    Symbol = t.Symbol,
                    Next = t.To
                });
            }

            MessageBox.Show("Загружено ✅");
        }
        catch (Exception ex)
        {
            MessageBox.Show("Ошибка загрузки: " + ex.Message);
        }
    }

    private void SaveJson_Click(object sender, RoutedEventArgs e)
    {
        var dlg = new SaveFileDialog
        {
            Filter = "JSON files (*.json)|*.json|All files (*.*)|*.*",
            FileName = "dfa.json"
        };

        if (dlg.ShowDialog() != true) return;

        try
        {
            var cfg = BuildConfigFromUI();

            var json = JsonSerializer.Serialize(cfg, new JsonSerializerOptions
            {
                WriteIndented = true
            });

            File.WriteAllText(dlg.FileName, json);
            MessageBox.Show("Сохранено ✅");
        }
        catch (Exception ex)
        {
            MessageBox.Show("Ошибка сохранения: " + ex.Message);
        }
    }

    private void Reset_Click(object sender, RoutedEventArgs e)
    {
        try
        {
            var cfg = BuildConfigFromUI();
            var errors = ValidateConfig(cfg);

            if (errors.Length > 0)
            {
                MessageBox.Show("Нельзя запускать: исправьте ДКА:\n\n- " + string.Join("\n- ", errors));
                return;
            }

            _sim = new DfaSimulator(cfg);
            _sim.Reset(InputBox.Text ?? "");

            _configs.Clear();
            UpdateStatusUI("Готово к запуску");
        }
        catch (Exception ex)
        {
            MessageBox.Show("Ошибка: " + ex.Message);
        }
    }

    private void Step_Click(object sender, RoutedEventArgs e)
    {
        if (_sim == null)
        {
            MessageBox.Show("Сначала нажмите Сброс (создаст симулятор).");
            return;
        }

        var cfg = _sim.Step();
        _configs.Add(cfg);

        if (_sim.IsFinished)
            UpdateStatusUI(_sim.IsAccepted == true ? "ACCEPT" : "REJECT");
        else
            UpdateStatusUI("Выполняется");
    }

    private void RunAll_Click(object sender, RoutedEventArgs e)
    {
        if (_sim == null)
        {
            MessageBox.Show("Сначала нажмите Сброс (создаст симулятор).");
            return;
        }

        while (!_sim.IsFinished)
        {
            var cfg = _sim.Step();
            _configs.Add(cfg);
        }

        UpdateStatusUI(_sim.IsAccepted == true ? "ACCEPT" : "REJECT");
    }

    // =======================
    // ЛЕКСИЧЕСКИЙ АНАЛИЗ (ЛР2)
    // =======================

    private void OpenFile_Click(object sender, RoutedEventArgs e)
    {
        var dlg = new OpenFileDialog
        {
            Filter = "Text files (*.txt)|*.txt|All files (*.*)|*.*"
        };

        if (dlg.ShowDialog() != true) return;

        try
        {
            ProgramTextBox.Text = File.ReadAllText(dlg.FileName);
        }
        catch (Exception ex)
        {
            MessageBox.Show("Ошибка чтения файла: " + ex.Message);
        }
    }

    private void Analyze_Click(object sender, RoutedEventArgs e)
    {
        _tokens.Clear();
        ErrorsText.Text = "(нет)";

        var text = ProgramTextBox.Text ?? "";
        var (tokens, errors) = _lexer.Analyze(text);

        foreach (var t in tokens)
            _tokens.Add(t);

        if (errors.Count > 0)
            ErrorsText.Text = string.Join("\n", errors.Select(er => er.ToString()));
    }

    // =======================
    // ЛАБОРАТОРНАЯ РАБОТА 3
    // =======================

    private void OpenExpressionFile_Click(object sender, RoutedEventArgs e)
    {
        var dlg = new OpenFileDialog
        {
            Filter = "Text files (*.txt)|*.txt|All files (*.*)|*.*"
        };

        if (dlg.ShowDialog() != true) return;

        try
        {
            ExpressionInputBox.Text = File.ReadAllText(dlg.FileName);
        }
        catch (Exception ex)
        {
            MessageBox.Show("Ошибка чтения файла: " + ex.Message);
        }
    }

    private void BuildTree_Click(object sender, RoutedEventArgs e)
    {
        try
        {
            var input = (ExpressionInputBox.Text ?? "").Trim();

            if (string.IsNullOrWhiteSpace(input))
            {
                MessageBox.Show("Введите арифметическое выражение.");
                return;
            }

            var root = _expressionParser.Parse(input);

            var prefix = _treeConverter.ToPrefix(root);
            var postfix = _treeConverter.ToPostfix(root);
            var tree = _treeConverter.ToTreeString(root);

            PrefixBox.Text = prefix;
            PostfixBox.Text = postfix;
            TreeOutputBox.Text = tree;

            // сразу подставим в нижние поля, чтобы можно было строить обратно
            PrefixInputBox.Text = prefix;
            PostfixInputBox.Text = postfix;
        }
        catch (Exception ex)
        {
            PrefixBox.Text = "";
            PostfixBox.Text = "";
            TreeOutputBox.Text = "";
            MessageBox.Show("Ошибка построения дерева: " + ex.Message);
        }
    }

    private void BuildFromPrefix_Click(object sender, RoutedEventArgs e)
    {
        try
        {
            var input = (PrefixInputBox.Text ?? "").Trim();

            if (string.IsNullOrWhiteSpace(input))
            {
                MessageBox.Show("Введите префиксную запись.");
                return;
            }

            var root = _polishTreeBuilder.BuildFromPrefix(input);

            PolishTreeOutputBox.Text =
                "Построение из префиксной записи:\n\n" +
                _treeConverter.ToTreeString(root) +
                "\nПрефиксная форма: " + _treeConverter.ToPrefix(root) +
                "\nПостфиксная форма: " + _treeConverter.ToPostfix(root);
        }
        catch (Exception ex)
        {
            PolishTreeOutputBox.Text = "";
            MessageBox.Show("Ошибка построения из prefix: " + ex.Message);
        }
    }

    private void BuildFromPostfix_Click(object sender, RoutedEventArgs e)
    {
        try
        {
            var input = (PostfixInputBox.Text ?? "").Trim();

            if (string.IsNullOrWhiteSpace(input))
            {
                MessageBox.Show("Введите постфиксную запись.");
                return;
            }

            var root = _polishTreeBuilder.BuildFromPostfix(input);

            PolishTreeOutputBox.Text =
                "Построение из постфиксной записи:\n\n" +
                _treeConverter.ToTreeString(root) +
                "\nПрефиксная форма: " + _treeConverter.ToPrefix(root) +
                "\nПостфиксная форма: " + _treeConverter.ToPostfix(root);
        }
        catch (Exception ex)
        {
            PolishTreeOutputBox.Text = "";
            MessageBox.Show("Ошибка построения из postfix: " + ex.Message);
        }
    }

    // =======================
    // СБОРКА / ПРОВЕРКА ДКА
    // =======================

    private DfaConfig BuildConfigFromUI()
    {
        var states = ParseCsv(StatesBox.Text);
        var alphabet = AlphabetBox.Text ?? "";
        var accept = ParseCsv(AcceptBox.Text);
        var start = (StartStateBox.Text ?? "").Trim();

        if (string.IsNullOrWhiteSpace(start))
            throw new Exception("Стартовое состояние пустое.");

        var transitions = _transitionRows
            .Where(r =>
                !string.IsNullOrWhiteSpace(r.State) &&
                !string.IsNullOrWhiteSpace(r.Symbol) &&
                !string.IsNullOrWhiteSpace(r.Next))
            .Select(r => new TransitionRecord
            {
                From = r.State.Trim(),
                Symbol = r.Symbol.Trim(),
                To = r.Next.Trim()
            })
            .ToList();

        return new DfaConfig
        {
            States = states.ToList(),
            Alphabet = alphabet,
            StartState = start,
            AcceptStates = accept.ToList(),
            Transitions = transitions
        };
    }

    private string[] ValidateConfig(DfaConfig cfg)
    {
        var errors = new ObservableCollection<string>();

        if (cfg.States.Count == 0)
            errors.Add("Список состояний пуст.");

        if (string.IsNullOrWhiteSpace(cfg.Alphabet))
            errors.Add("Алфавит пуст.");
        if (!cfg.States.Contains(cfg.StartState))
            errors.Add($"Стартовое состояние '{cfg.StartState}' не в списке состояний.");

        foreach (var a in cfg.AcceptStates)
        {
            if (!cfg.States.Contains(a))
                errors.Add($"Принимающее состояние '{a}' не в списке состояний.");
        }

        var alphabetSet = (cfg.Alphabet ?? "").Distinct().ToHashSet();

        foreach (var t in cfg.Transitions)
        {
            var sym = t.Symbol?.Trim() ?? "";

            if (sym.Length != 1)
                errors.Add($"Переход {t.From} --{t.Symbol}--> {t.To}: символ должен быть 1 символом.");
            else if (!alphabetSet.Contains(sym[0]))
                errors.Add($"Переход {t.From} --{sym}--> {t.To}: символ не в алфавите.");

            if (!cfg.States.Contains(t.From))
                errors.Add($"Переход: состояние From='{t.From}' не в списке состояний.");

            if (!cfg.States.Contains(t.To))
                errors.Add($"Переход: состояние To='{t.To}' не в списке состояний.");
        }

        return errors.ToArray();
    }

    private static string[] ParseCsv(string? text)
    {
        return (text ?? "")
            .Split(new[] { ',', ';', ' ' }, StringSplitOptions.RemoveEmptyEntries)
            .Select(s => s.Trim())
            .Where(s => s.Length > 0)
            .Distinct()
            .ToArray();
    }

    private void UpdateStatusUI(string status)
    {
        if (_sim == null)
        {
            CurrentStateText.Text = "-";
            PositionText.Text = "-";
            StatusText.Text = status;
            return;
        }

        CurrentStateText.Text = _sim.CurrentState;
        PositionText.Text = _sim.Position.ToString();
        StatusText.Text = status;
    }
}
